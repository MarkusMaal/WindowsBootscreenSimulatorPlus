using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using System.Diagnostics;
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
            Enums.Add("Stretch mode", StretchMode.Uniform);
            Enums.Add("Theme preference", value ? Theme.Light : Theme.Dark);
            Enums.Add("Scale filtering", ScaleFilter.Auto);
        }

        public static string? GetTooltip(string key)
        {
            return key switch
            {
                "Fullscreen" => "Makes simulators utilize the entire screen instead of just a window",
                "Show cursor" => "If disabled, the cursor is automatically hidden inside the simulator window",
                "Enable easter eggs" => "Allow hidden functionality inside the program (has a slight performance impact)",
                "Blank secondary monitors" => "If you're using multiple monitors, when fullscreen mode is enabled, this option makes the other monitors blank like they would be during boot",
                "Automatically check for updates" => "This allows you to get notified when a newer version is available",
                "Display tooltips" => "Shows tips like this when hovering over certain UI elements",
                "Uniform" => "Scales up the boot screen without stretching it",
                "Fill" => "Stretches the boot screen to fill the screen",
                "No stretch" => "Uses 1:1 scale for the boot screen",
                "Auto" => "Automatically decide the best option depending on the situation",
                "Nearest neighbor" => "Uses pixelated scaling",
                "High quality" => "Uses Fant scaling, which is less pixelated, but blurrier",
                "Hide betas" => "Hides beta boot screens from the \"Simulator\" tab",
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
            if (!File.Exists(settingsFile.FullName)) return;
            try
            {
                using var tr = File.OpenText(settingsFile.FullName);
                Deserialize(tr.ReadToEnd());
                tr.Close();
            }
            catch (UnauthorizedAccessException)
            {
                Debug.WriteLine("Cannot open preferences file for reading! Default settings will be used.");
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
            }
            catch (UnauthorizedAccessException)
            {
                Debug.WriteLine("Cannot open preferences file for writing! Changes to any preference have not been saved.");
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
        }
    }
}
