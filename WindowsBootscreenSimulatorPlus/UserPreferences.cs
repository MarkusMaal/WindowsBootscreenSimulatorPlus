using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace WindowsBootscreenSimulatorPlus
{
    public partial class UserPreferences
    {
        [JsonInclude]
        public Dictionary<string, bool> Bools = [];
        [JsonIgnore]
        public Dictionary<string, Enum> Enums = [];

        [JsonInclude]
        public Theme SelectedTheme
        {
            get => (Theme)Enums["Theme preference"];
            set => Enums["Theme preference"] = value;
        }

        [JsonInclude]
        public ScaleFilter SelectedScaleMode
        {
            get => (ScaleFilter)Enums["Scale filtering"];
            set => Enums["Scale filtering"] = value;
        }

        [JsonInclude]
        public StretchMode SelectedStretchMode
        {
            get => (StretchMode)Enums["Stretch mode"];
            set => Enums["Stretch mode"] = value;
        }

        public enum StretchMode
        {
            Uniform,
            Fill,
            NoStretch
        };

        public enum Theme
        {
            Dark,
            Light
        };

        public enum ScaleFilter
        {
            Auto,
            NearestNeighbor,
            HighQuality
        };


        private static Dictionary<string, Dictionary<string, string>> Translations { get; } = new()
        {
            {"et-EE", new()
                {
                    {"Fullscreen", "Täisekraan" },
                    {"Show cursor", "Näita kursorit" },
                    {"Enable easter eggs", "Luba easter egg-id" },
                    {"Blank secondary monitors", "Tühjenda teised monitorid" },
                    {"Automatically check for updates", "Otsi automaatselt värskendusi" },
                    {"Display tooltips", "Näita kohtspikreid" },
                    {"Hide betas", "Peida beetaversioonid" },
                    {"Save logs", "Salvesta logid" },
                    {"Stretch mode", "Venitamise režiim" },
                    {"Theme preference", "Teema eelistus" },
                    {"Scale filtering", "Skaala filtreerimine" },
                    {"Uniform", "Ühtlane" },
                    {"Fill", "Täida" },
                    {"No stretch", "Ära venita" },
                    {"Dark", "Tume" },
                    {"Light", "Hele" },
                    {"Auto", "Automaatne" },
                    {"Nearest neighbor", "Lähim naaber" },
                    {"High quality", "Kõrge kvaliteet" },
                }
            }
        };

        public static string TranslateString(string input)
        {
            var output = input;
            if (!Translations.TryGetValue(CultureInfo.CurrentUICulture.Name, out var value1))
                return input;
            foreach (var str in value1)
                output = output.Replace(str.Key, str.Value);
            return output;
        }

        public UserPreferences()
        {
            using var key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");
            var value = key == null || key?.GetValue("AppsUseLightTheme") is int i && i > 0;
            Bools.Add("Fullscreen", false);
            Bools.Add("Show cursor", true);
            Bools.Add("Enable easter eggs", true);
            Bools.Add("Blank secondary monitors", false);
            Bools.Add("Automatically check for updates", true);
            Bools.Add("Display tooltips", true);
            Bools.Add("Hide betas", false);
            Bools.Add("Save logs", false);
            Enums.Add("Stretch mode", StretchMode.Uniform);
            Enums.Add("Theme preference", value ? Theme.Light : Theme.Dark);
            Enums.Add("Scale filtering", ScaleFilter.Auto);
        }

        public static string? GetTooltip(string key)
        {
            return key switch
            {
                "Fullscreen" => Localization.Strings.TooltipFullscreen,
                "Show cursor" => Localization.Strings.TooltipCursor,
                "Enable easter eggs" => Localization.Strings.TooltipEgue,
                "Blank secondary monitors" => Localization.Strings.TooltipBlank,
                "Automatically check for updates" => Localization.Strings.TooltipUpdates,
                "Display tooltips" => Localization.Strings.TooltipTooltips,
                "Uniform" => Localization.Strings.TooltipUniform,
                "Fill" => Localization.Strings.TooltipFill,
                "No stretch" => Localization.Strings.TooltipNoStretch,
                "Auto" => Localization.Strings.TooltipAuto,
                "Nearest neighbor" => Localization.Strings.TooltipNearest,
                "High quality" => Localization.Strings.TooltipHighQuality,
                "Hide betas" => Localization.Strings.TooltipBeta,
                "Save logs" => Localization.Strings.TooltipLogs,
                _ => null
            };
        }

        public void SetEnumValue(string key, int value)
        {
            var c = Enums[key];
            if (c is Theme)
            {
                c = (Theme)value;

                PaletteHelper paletteHelper = new();
                var theme = paletteHelper.GetTheme();
                switch ((Theme)value)
                {
                    case Theme.Dark:
                        theme.SetDarkTheme();
                        break;
                    case Theme.Light:
                        theme.SetLightTheme();
                        break;
                }
                paletteHelper.SetTheme(theme);
            }
            if (c is ScaleFilter) c = (ScaleFilter)value;
            if (c is StretchMode) c = (StretchMode)value;
            Enums[key] = c;
        }

        public static string[] GetEnumValues(Type en)
        {
            var values = new List<string>();
            foreach (var v in Enum.GetValues(en))
            {
                if (v == null) continue;
                values.Add(v.ToString()!);
            }
            return [.. values];
        }

        public static string[] HumanizeEnumValues(Type en) => [.. (GetEnumValues(en).Select(p => Letters().Replace(p, m => $"{m.Value[0]} {char.ToLower(m.Value[1])}")))];

        [GeneratedRegex("[a-z][A-Z]")]
        private static partial Regex Letters();


        public void Load()
        {
            var settingsFile = new FileInfo(Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WBSSP", "Preferences.json"));
            if (!Directory.Exists(settingsFile.Directory!.FullName))
            {
                Directory.CreateDirectory(settingsFile.Directory!.FullName);
            }
            if (!File.Exists(settingsFile.FullName))
            {
                Program.LogLine("Preferences file not found, using default settings");
                return;
            }
            try
            {
                using var tr = File.OpenText(settingsFile.FullName);
                Deserialize(tr.ReadToEnd());
                tr.Close();
                Program.LogLine("Loaded user preferences");
            }
            catch (UnauthorizedAccessException)
            {
                Program.LogLine("Cannot open preferences file for reading! Default settings will be used.");
            }
        }

        public void Save()
        {
            var saveData = Serialize();
            var settingsFile = new FileInfo(Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "WBSSP", "Preferences.json"));
            if (!Directory.Exists(settingsFile.Directory!.FullName))
            {
                Directory.CreateDirectory(settingsFile.Directory!.FullName);
            }
            try
            { 
                using var tw = File.CreateText(settingsFile.FullName);
                tw.Write(saveData);
                tw.Close();
                Program.LogLine("Saved user preferences");
            }
            catch (UnauthorizedAccessException)
            {
                Program.LogLine("Cannot open preferences file for writing! Changes to any preference have not been saved.");
            }
        }

        private string Serialize() => JsonSerializer.Serialize(this, JsonSerializerOptions.Default);

        private void Deserialize(string jsonData)
        {
            UserPreferences? data = JsonSerializer.Deserialize<UserPreferences>(jsonData) ?? null;
            if (data == null) return;
            Bools = data.Bools;
            Enums = data.Enums;
            Bools.Remove("Stretch");
            Bools.TryAdd("Automatically check for updates", true);
            Bools.TryAdd("Enable easter eggs", true);
            Bools.TryAdd("Blank secondary monitors", false);
            Bools.TryAdd("Display tooltips", true);
            Bools.TryAdd("Hide betas", false);
            Bools.TryAdd("Save logs", false);
            var preLog = Program.Log;
            Program.Log = Bools["Save logs"];
            if (Program.Log && !preLog)
            {
                Program.DumpLog();
            }
        }
    }
}
