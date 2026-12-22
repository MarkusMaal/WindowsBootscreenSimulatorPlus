
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TaskDialogInterop;
using WindowsBootscreenSimulatorPlus.Fragments;
using WindowsBootscreenSimulatorPlus.Simulators;
using Application = System.Windows.Application;
using Color = System.Windows.Media.Color;
using Cursors = System.Windows.Input.Cursors;
using FontFamily = System.Windows.Media.FontFamily;
using Image = System.Windows.Controls.Image;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;

namespace WindowsBootscreenSimulatorPlus
{
    public class BootscreenTemplate
    {
        public enum Simulator
        {
            WindowsMetro,
            Windows2000,
            Windows7,
            Windows9x,
            WindowsNT,
            WindowsXPVista,
            Windows1to2,
            Windows3,
            WindowsVistaOrb,
            WindowsVistaNative,
            PaletteCycleSimulator,
            WindowsWhistler,
            Windows7BetaM2,
            Windows7BetaM3
        }

        private static Dictionary<string, Dictionary<string, string>> Translations { get; } = new()
        {
            {"et-EE", new()
                {
                    {"Startup text margin", "Käivitumise teksti veeris" },
                    {"Copyright text margin", "Autoriõiguse teksti veeris" },
                    {"Animation margin", "Animatsiooni veeris" },
                    {"Frame delay (ms)", "Kaadri viivis (ms)" },
                    {"Background", "Tagaplaan" },
                    {"Foreground", "Esiplaan" },
                    {"Operating system", "Operatsioonisüsteem" },
                    {"Version", "Versioon" },
                    {"Version (Premiere)", "Versioon (esiväljaanne)" },
                    {"Copyright", "Autoriõigus" },
                    {"Trademark", "Kaubamärk" },
                    {"386 version", "386 versioon" },
                    {"Operating system (386)", "Operatsioonisüsteem (386)" },
                    {"Graphic", "Graafika" },
                    {"Final beta frame delay (ms)", "Viimase beeta kaadri viivis (ms)" },
                    {"Frame step (pixels)", "Kaadri samm (pikslites)" },
                    {"OS information", "Info OS kohta" },
                    {"Computer information", "Info arvuti kohta" },
                    {"Slit (", "Pilu (" },
                    {"Slit animation duration (ms)", "Pilu animatsiooni kestus (ms)" },
                    {"Progress bar offset", "Laadimisriba nihe" },
                    {"Progress", "Edenemine" },
                    {"fast boot", "kiirkäivitus" },
                    {"Fast boot", "Kiirkäivitus" },
                    {"Throbber frame delay (ms)", "Laadimisriba kaadri viivis (ms)" },
                    {"Throbber", "Laadimisriba" },
                    {"Fade frame delay (ms)", "Hajumise kaadri viivis (ms)" },
                    {"Fade-in frame delay (ms)", "Sisse hajumise kaadri viivis (ms)" },
                    {"Fade-out frame delay (ms)", "Välja hajumise kaadri viivis (ms)" },
                    {"Segment frame delay (ms)", "Segmendi kaadri viivis (ms)" },
                    {"Segment fade offset (ms)", "Segmendi hajumise nihe (ms)" },
                    {"Segment (red)", "Segment (punane)" },
                    {"Segment (green)", "Segment (roheline)" },
                    {"Segment (blue)", "Segment (sinine)" },
                    {"Segment (yellow)", "Segment (kollane)" },
                    {"Simulate fade-in", "Sisse hajumise simuleerimine" },
                    {"Simulate fade-out", "Välja hajumise simuleerimine" },
                    {"Vertical throbber margin", "Vertikaalne laadimisriba veeris" },
                    {"Horizontal throbber margin", "Horisontaalne laadimisriba veeris" },
                    {"Segment count", "Segmentide arv" },
                    {"olive", "oliivroheline" },
                    {"silver", "hõbe" },
                    {"frame:", "kaader:" },
                    {"full:", "täis:" },
                    {"Frame count", "Kaadrite arv" },
                    {"Frame width", "Kaadri laius" },
                    {"Frame height", "Kaadri kõrgus" },
                    {"Autoclose", "Automaatne sulgemine" },
                    {"Play startup sound", "Esita käivitusheli" },
                    {"Resume from hibernation", "Talveunest ärkamine" },
                    {"Startup text", "Käivitumise tekst" },
                    {"Resuming text", "Taastumise tekst" },
                    {"Bottom text font", "Alumise teksti font" },
                    {"Center text font", "Keskmise teksti font" },
                    {"Copyright font", "Autoriõiguse font" },
                    {"Progress bar", "Edenemisriba" },
                    {"glow", "kuma" },
                    {"Secondary", "Teisejärguline" },
                    {"Loop start frame", "Tsükli esimene kaader" },
                    {"Loop end frame", "Tsükli viimane kaader" },
                    {"Initial delay (ms)", "Algviivis (ms)" },
                    {"Loading bar size", "Laadimisriba suurus" },
                    {"Logo offset", "Logo nihe" },
                    {"Logo size", "Logo suurus" },
                    {"Line thickness", "Joone paksus" },
                    {"Enable BGRT", "Kasuta BGRT-d" },
                    {"Logo gradient A", "Logo üleminek A" },
                    {"Logo gradient B", "Logo üleminek B" },
                    {"Modern loading bar", "Kasuta moodsat laadimisriba" },
                    {"Shading", "Varjud" },
                    {"Simulate Bootskin throbber", "Bootskin'i laadimisriba simuleerimine" },
                    {"Variant", "Variatsioon" },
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

        [JsonInclude]
        private Simulator SimulatorType { get; set; }

        [JsonInclude]
        public Dictionary<string, string> Strings { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, byte[]> Data { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, byte[]> ImageData { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, int> Integers { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, int[]> Progressors { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, TemplateChoice> Choices { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, bool> Bools { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, Color> Colors { get; set; } = [];

        [JsonInclude]
        public Dictionary<string, TemplateFont> Fonts { get; set; } = [];

        [JsonInclude]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0044:Add readonly modifier", Justification = "Cannot be included due to JSON de-serialization process relying on the fact that this value is writable")]
        private List<string> HiddenValues = [];

        [JsonIgnore]
        public string Name { get => GetStringValue("FriendlyName"); set => SetValue("FriendlyName", value); }

        [JsonIgnore]
        public Simulator Type { get => SimulatorType; set => SimulatorType = value; }

        public BootscreenTemplate() {}

        /// <summary>
        /// Create bootscreen template object
        /// </summary>
        /// <param name="simulator">Simulator</param>
        /// <param name="friendlyName">Friendly name, displayed to the user</param>
        public BootscreenTemplate(Simulator simulator, string friendlyName)
        {
            SimulatorType = simulator;
            Strings["FriendlyName"] = friendlyName;
            InitializeSimulator();
        }

        private BootscreenTemplate(BootscreenTemplate original)
        {
            Strings = original.Strings.ToDictionary(entry => entry.Key, entry => entry.Value);
            Data = original.Data.ToDictionary(entry => entry.Key, entry => entry.Value);
            ImageData = original.ImageData.ToDictionary(entry => entry.Key, entry => entry.Value);
            Integers = original.Integers.ToDictionary(entry => entry.Key, entry => entry.Value);
            Progressors = original.Progressors.ToDictionary(entry => entry.Key, entry => entry.Value);
            var dict = new Dictionary<string, TemplateChoice>();
            foreach (var choice in original.Choices)
            {
                dict.Add(choice.Key, choice.Value.Clone());
            }
            Choices = dict;
            Bools = original.Bools.ToDictionary(entry => entry.Key, entry => entry.Value);
            Colors = original.Colors.ToDictionary(entry => entry.Key, entry => entry.Value);
            Fonts = original.Fonts.ToDictionary(entry => entry.Key, entry => entry.Value);
            HiddenValues = original.HiddenValues;
            Type = original.Type;
        }

        public BootscreenTemplate Clone()
        {
            Program.LogLine($"Cloning template: {Name} ({Type})");
            return new BootscreenTemplate(this);
        }

        public void SetValue(string key, string value) => Strings[key] = value;
        public void SetValue(string key, byte[] value, bool isImage)
        {
            if (isImage)
            {
                ImageData[key] = value;
                return;
            }
            Data[key] = value;
        }
        public void SetValue(string key, int value) => Integers[key] = value;
        public void SetValue(string key, int[] value) => Progressors[key] = value;
        public void SetValue(string key, bool value) => Bools[key] = value;
        public void SetValue(string key, Color value) => Colors[key] = value;
        public void SetValue(string key, TemplateChoice value) => Choices[key] = value;
        public void SetValue(string key, TemplateFont value) => Fonts[key] = value;

        public string GetStringValue(string key, string defaultValue = "") => Strings.TryGetValue(key, out var value) ? value : defaultValue;
        public byte[] GetDataValue(string key) => Data.TryGetValue(key, out var value) ? value : [];
        public byte[] GetImageValue(string key) => ImageData.TryGetValue(key, out var value) ? value : [];
        public int GetIntValue(string key, int defaultValue = -1) => Integers.TryGetValue(key, out var value) ? value : defaultValue;
        public int[] GetProgressorValue(string key) => Progressors.TryGetValue(key, out var value) ? value : [];
        public void DelProgressorValue(string key, int idx)
        {
            var newList = new List<int>();
            Progressors.TryGetValue(key, out var prgList);
            if (prgList == null) return;
            var i = 0;
            foreach (var prg in Progressors[key]) {
                if (i++ == idx) continue;
                newList.Add(prg);
            }
            Progressors[key] = [.. newList];
        }
        public void PushProgressorValue(string key, int value)
        {
            Progressors.TryGetValue(key, out var prgList);
            if (prgList == null) return;
            Progressors[key] = [.. prgList.Append(value)];
        }

        public void SetProgressorValue(string key, int idx, int value) => Progressors[key][idx] = value;
        public bool GetBoolValue(string key, bool defaultValue = false) => Bools.TryGetValue(key, out var val) ? val : defaultValue;
        public Color GetColorValue(string key, Color? defaultValue = null) => Colors.TryGetValue(key, out var val) ? val : (defaultValue ?? Color.FromArgb(255, 0, 0, 0));
        public TemplateChoice? GetChoice(string key) => Choices.TryGetValue(key, out var val) ? val : null;
        public TemplateFont? GetFontValue(string key) => Fonts.TryGetValue(key, out var value) ? value : null;

        public string[] GetAllStringKeys() => [.. Strings.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllDataKeys() => [.. Data.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllImageKeys() => [.. ImageData.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllIntKeys() => [.. Integers.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllProgressorKeys() => [.. Progressors.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllBoolKeys() => [.. Bools.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllColorKeys() => [.. Colors.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllChoiceKeys() => [.. Choices.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];
        public string[] GetAllFontKeys() => [.. Fonts.Where(p => !HiddenValues.Contains(p.Key)).Select(p => p.Key)];

        public static string? GetTooltip(string key)
        {
            return key switch
            {
                "Enable BGRT" => Localization.Strings.TooltipBgrt,
                "Simulate fade-in" => Localization.Strings.TooltipFadeIn,
                "Simulate fade-out" => Localization.Strings.TooltipFadeOut,
                "Fast boot" => Localization.Strings.TooltipFastBoot,
                "Autoclose" => Localization.Strings.TooltipAutoclose,
                "Play startup sound" => Localization.Strings.TooltipSound,
                "Resume from hibernation" => Localization.Strings.TooltipResume,
                "Modern loading bar" => Localization.Strings.TooltipModern,
                _ => null
            };
        }

        public Simulator GetSimulatorType() => SimulatorType;
        public void SetSimulatorType(Simulator type) => SimulatorType = type;

        public void HideValue(string key) => HiddenValues.Add(key);

        public struct TemplateChoice
        {
            [JsonInclude]
            public int SelectedIndex { get; set; }

            [JsonInclude]
            public List<string> Values { get; set; }

            [JsonIgnore]
            public readonly string SelectedValue => Values[SelectedIndex];

            public override readonly string ToString()
            {
                return $"[TemplateChoice Values=[{string.Join(',', Values)}], SelectedIndex={SelectedIndex}]";
            }

            private TemplateChoice(TemplateChoice original)
            {
                SelectedIndex = original.SelectedIndex;
                Values = original.Values;
            }

            public readonly TemplateChoice Clone()
            {
                return new TemplateChoice(this);
            }
        }

        public struct TemplateFont
        {
            [JsonInclude]
            public string FontFamily { get; set; }

            [JsonInclude]
            public double FontSize { get; set; }

            public override readonly string ToString()
            {
                return $"[TemplateFont FontFamily={FontFamily}, FontSize={FontSize}]";
            }
        }

        /// <summary>
        /// Allows you to directly convert data value to BitmapImage
        /// </summary>
        /// <param name="key">Key of Data dictionary</param>
        /// <returns>Two part tuple, first the BitmapImage and then the unclosed memory stream, which the receiver should close when applicable</returns>
        public (BitmapImage?, MemoryStream?) GetImage(string key)
        {
            var bmp = new BitmapImage
            {
                CreateOptions = BitmapCreateOptions.IgnoreColorProfile
            };
            bmp.BeginInit();
            var ms = new MemoryStream();
            try
            {
                ms.Write(ImageData[key]);
                bmp.StreamSource = ms;
                bmp.EndInit();
            } catch (Exception ex)
            {
                Program.LogLine($"Error decoding image: {ex.Message} (preset: {Name})");
                Debug.WriteLine("[DEBUG] ERROR: " + ex.Message);
                return (null, null);
            }
            return (bmp, ms);
        }

        /// <summary>
        /// Runs the simulator
        /// </summary>
        public void Show(Window? parent)
        {
            try
            {
                var w = CreateWindow(parent);
                w?.Show();
            }
            catch (System.NotSupportedException)
            {
                Program.LogLine($"Tried to run unsupported simulator (preset: {Name})");
            }
        }

        public Window? CreateWindow(Window? parent)
        {
            try { 
                var up = ((App?)Application.Current)?.UserPreferences ?? new UserPreferences();
                var formCursor = up.Bools["Show cursor"] ? Cursors.Arrow : Cursors.None;
                Window w = new();
                switch (SimulatorType)
                {
                    case Simulator.WindowsMetro:
                        var (bgrtLogo, bgrtStream) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                        w = new Win10()
                        {
                            Grad1 = GetColorValue("Logo gradient A", Color.FromArgb(255, 255, 0, 255)),
                            Grad2 = GetColorValue("Logo gradient B", Color.FromArgb(255, 255, 0, 255)),
                            LogoColor = GetColorValue("Logo", Color.FromArgb(255, 255, 0, 255)),
                            Background = new SolidColorBrush(GetColorValue("Background")),
                            Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 255, 255, 255))),
                            ModernLoader = GetBoolValue("Modern loading bar"),
                            LogoSize = GetIntValue("Loading bar size", 15),
                            DotSize = GetIntValue("Dot size", 2),
                            WinLogoSize = GetIntValue("Logo size", 150),
                            LineThickness = GetIntValue("Line thickness", 3),
                            CustGraphic = GetBoolValue("Enable BGRT"),
                            SpinnerOffset = GetIntValue("Progress bar offset", 140),
                            LogoOffset = GetIntValue("Logo offset", 180),
                            DeveloperPreview = GetBoolValue("DeveloperPreview"),
                            FadeOut = GetBoolValue("Simulate fade-out", true),
                            FrameDelay = GetIntValue("Frame delay (ms)")
                        };
                        w.SetValue(Win10.DurationProperty, GetBoolValue("DeveloperPreview") ? new TimeSpan(0, 0, 0, 5, 200) : new TimeSpan(0, 0, 0, 4, 900));
                        if (w is not Win10 w10) break;
                        if (GetBoolValue("DeveloperPreview"))
                        {
                            w10.WpLoader.Visibility = Visibility.Visible;
                        } else
                        {
                            w10.MeiryoLoader.Visibility = Visibility.Visible;
                        }
                        w10.Win11Mode = GetBoolValue("FlatLogo");
                        w10.InitialDelay = GetIntValue("Initial delay (ms)");
                        w10.BottomText.Visibility = GetBoolValue("BottomText") ? Visibility.Visible : Visibility.Collapsed;
                        w10.SmallBottomText.Visibility = GetBoolValue("SmallBottomText") ? Visibility.Visible : Visibility.Collapsed;
                        if (bgrtLogo == null)
                        {
                            TemplatesView.ShowError(parent, new FormatException(Localization.Strings.ErrorsImageFormat), TaskDialogIcon.Warning);
                            w10.CustGraphic = false;
                            break;
                        }
                        w10.BootGraphicData.Source = bgrtLogo;
                        w.Closed += (_, _) =>
                        {
                            bgrtStream?.Close();
                        };
                        break;
                    case Simulator.WindowsVistaOrb:
                        var soundData = GetDataValue("Startup sound");
                        if (soundData == null)
                        {
                            soundData = new byte[Properties.Resources.vistart.Length];
                            Properties.Resources.vistart.ReadExactly(soundData);
                        }
                        w = new VistaOrb()
                        {
                            AutoClose = GetBoolValue("Autoclose", true),
                            PlaySound = GetBoolValue("Play startup sound", true),
                            Orb1Source = new MemoryStream(GetImageValue("Logo 1")),
                            Orb2Source = new MemoryStream(GetImageValue("Logo 2")),
                            Orb3Source = new MemoryStream(GetImageValue("Logo 3")),
                            Orb4Source = new MemoryStream(GetImageValue("Logo 4")),
                            Sound = soundData
                        };
                        break;
                    case Simulator.WindowsXPVista:
                        var xpGraphic = ImageData.ContainsKey("Graphic") ?  GetImageValue("Graphic") : null;
                        var throbber = ImageData.ContainsKey("Throbber") ? GetImageValue("Throbber") : null;
                        var variant = GetChoice("Variant");
                        if (variant != null)
                        {
                            switch (variant?.SelectedValue)
                            {
                                case "Generic (SP2+)":
                                case "Release To Manufacturing":
                                    break;
                                case "Home Edition":
                                case "Home Edition (RTM/SP1)":
                                    xpGraphic = GetImageValue("Graphic (Home Edition)");
                                    throbber = GetImageValue("Throbber (olive)");
                                    break;
                                case "Professional":
                                case "Professional (RTM/SP1)":
                                    xpGraphic = GetImageValue("Graphic (Professional)");
                                    break;
                                case "Setup/Hidden":
                                    xpGraphic = GetImageValue("Graphic (Setup)");
                                    throbber = GetImageValue("Throbber (silver)");
                                    break;
                                case "Build 5308.6":
                                    xpGraphic = GetImageValue("Graphic (Beta)");
                                    throbber = GetImageValue("Throbber (Beta)");
                                    break;
                                case "Release Candidate":
                                    xpGraphic = GetImageValue("Graphic (RC)");
                                    break;
                                case "x64 Edition":
                                    xpGraphic = GetImageValue("Graphic (x64)");
                                    break;
                                case "64-Bit Edition":
                                    xpGraphic = GetImageValue("Graphic (64-bit)");
                                    break;
                                case "Tablet PC Edition":
                                    xpGraphic = GetImageValue("Graphic (Tablet PC)");
                                    break;
                                case "Media Center Edition":
                                    xpGraphic = GetImageValue("Graphic (Media Center)");
                                    break;
                            }
                        }
                        w = new WinXP()
                        {
                            Throbber = throbber,
                            Graphic = xpGraphic,
                            FadeIn = GetBoolValue("Simulate fade-in", true),
                            FadeInFrameDelay = GetIntValue("Fade-in frame delay (ms)", 100),
                            ThrobberFrameDelay = GetIntValue("Throbber frame delay (ms)", 100),
                            Segments = GetIntValue("Segment count", 15),
                            BootskinMode = GetBoolValue("Simulate Bootskin throbber"),
                            PosX = GetIntValue("Horizontal throbber margin", 259),
                            PosY = GetIntValue("Vertical throbber margin", 259)
                        };
                        break;
                    case Simulator.Windows9x:
                        w = new Win98()
                        {
                            Win95Mode = GetBoolValue("Invert"),
                            FrameDelay = GetIntValue("Frame delay (ms)", 100),
                            FrameStep = GetIntValue("Frame step (pixels)", 32),
                        };
                        var (graphic, ms) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                        var (slit, mss) = ImageData.ContainsKey("Slit") ? GetImage("Slit") : (null, null);
                        var variant95 = GetChoice("Variant");

                        if (w is not Win98 w98) break;
                        w98.LogoImage.Source = graphic;
                        w98.Slit1.Source = slit;
                        w98.Slit2.Source = slit;
                        if (variant95 != null)
                        {
                            ms?.Close();
                            if (variant95?.SelectedValue == "Beta 1")
                            {
                                (graphic, ms) = GetImage("Graphic (Beta 1)");
                            }
                            else if (variant95?.SelectedValue == "Plus")
                            {
                                (graphic, ms) = GetImage("Graphic (Plus)");
                            } else if (variant95?.SelectedValue == "Internet Explorer")
                            {
                                (graphic, ms) = GetImage("Graphic (IE)");
                                mss?.Close();
                                (slit, mss) = GetImage("Slit (alternate)");
                                w98.Win95Mode = false;
                                w98.Slit1.Source = slit;
                                w98.Slit2.Source = slit;
                            } else
                            {
                                (graphic, ms) = GetImage("Graphic");
                            }
                            w98.LogoImage.Source = graphic;
                        }
                        w98.Slit1.Height = slit?.Height ?? 0;
                        w98.Slit1.Width = slit?.Width ?? 0;
                        w98.Slit2.Height = slit?.Height ?? 0;
                        w98.Slit2.Width = slit?.Width ?? 0;
                        w98.LogoImage.Height = Math.Min(graphic?.Height ?? 9999, 393);
                        w98.LogoImage.Width = 640;
                        w98.Closed += (_, _) =>
                        {
                            ms?.Close();
                            mss?.Close();
                        };
                        break;
                    case Simulator.Windows2000:
                        w = new Win2k() { Beta = GetBoolValue("Beta") && !GetBoolValue("Neptune"), AnimatedBeta = GetBoolValue("AnimateBar") };
                        if (w is not Win2k w2k) break;
                        var (w2kgs, ms1) = ImageData.ContainsKey("Graphic (server)") ? GetImage("Graphic (server)") : (null, null);
                        var (w2kgw, ms5) = ImageData.ContainsKey("Graphic (Whistler)") ? GetImage("Graphic (Whistler)") : (null, null);
                        var (w2kss, ms2) = ImageData.ContainsKey("Slit (server)") ? GetImage("Slit (server)") : (null, null);
                        var (w2kg, ms3) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                        var (w2ks, ms4) = ImageData.ContainsKey("Slit") ? GetImage("Slit") : (null, null);
                        var (w2kb, msb) = ImageData.ContainsKey("Graphic (Bottom)") ? GetImage("Graphic (Bottom)") : (null, null);
                        if (GetBoolValue("Beta") && !GetBoolValue("Neptune"))
                        {
                            w2k.ProgressPos = new System.Windows.Point(GetIntValue("ProgressL"), GetIntValue("ProgressT"));
                            w2k.BetaLoader.Background = (GetChoice("Variant")?.SelectedValue.StartsWith("Server") ?? false) ? new ImageBrush(w2kgs) : new ImageBrush(w2kg);
                            w2k.StackPanel1.Background = new SolidColorBrush(GetColorValue("Background"));
                            w2k.FrameStep = GetIntValue("Frame step (pixels)");
                            if (GetChoice("Variant")?.SelectedValue == "Server (2000)")
                                w2k.BetaBar.Source = w2kss;
                            else
                                w2k.BetaBar.Source = w2ks;
                        }
                        w2k.Duration = TimeSpan.FromMilliseconds(GetIntValue("Slit animation duration (ms)"));
                        w2k.SlitA.Source = w2ks;
                        w2k.SlitB.Source = w2ks;
                        w2k.BottomLoader.Background = new ImageBrush(w2kb)
                        {
                            Stretch = Stretch.UniformToFill
                        };
                        if (!GetAllColorKeys().Contains("Progress"))
                        {
                            w2k.progressColor = GetColorValue("Progress (Professional)", Color.FromArgb(255, 255, 0, 0));
                        } else
                        {
                            w2k.progressColor = GetBoolValue("Fast boot") ? GetColorValue("Progress (fast boot)") : GetColorValue("Progress", Color.FromArgb(255, 255, 0, 0));
                        }
                        switch (GetChoice("Variant")?.SelectedValue)
                        {
                            default:
                            case "Professional":
                                w2k.LogoImage.Source = w2kg;
                                break;
                            case "Server Family":
                                w2k.LogoImage.Source = w2kgs;
                                w2k.SlitA.Source = w2kss;
                                w2k.SlitB.Source = w2kss;
                                w2k.progressColor = GetColorValue("Progress (Server)", Color.FromArgb(255, 255, 0, 0));
                                break;
                            case "Whistler build 2257":
                                w2k.LogoImage.Source = w2kgw;
                                break;
                        }
                        w2k.increments = GetBoolValue("Fast boot") ? [.. GetProgressorValue("Blocks progress").Select(p => p / 4)] : GetProgressorValue("Blocks progress");
                        w2k.Closing += (_, _) =>
                        {
                            ms1?.Close();
                            ms2?.Close();
                            ms3?.Close();
                            ms4?.Close();
                            ms5?.Close();
                        };
                        break;
                    case Simulator.WindowsNT:
                        w = new WinNT()
                        {
                            OsInfo = GetStringValue("OS information", "(undefined)"),
                            HardInfo = GetStringValue("Computer information", "(undefined)"),
                            Background = new SolidColorBrush(GetColorValue("Background", Color.FromArgb(255, 0, 0, 160))),
                            Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 170, 170, 170))),
                            Dots = GetProgressorValue("Dots progress")
                        };
                        if (w is WinNT wnt)
                        {
                            wnt.Caret.Visibility = GetBoolValue("Caret") ? Visibility.Visible : Visibility.Hidden;
                        }
                        break;
                    case Simulator.WindowsVistaNative:
                        var selVar = GetChoice("Variant")?.SelectedValue;

                        var (wvg, msv) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                        var (gvr, ms6) = ImageData.ContainsKey("Graphic (RTM)") ? GetImage("Graphic (RTM)") : (null, null);
                        var (hbg, ms7) = ImageData.ContainsKey("Progress bar") ? GetImage("Progress bar") : (null, null);
                        var (hgg, ms8) = ImageData.ContainsKey("Progress bar (glow)") ? GetImage("Progress bar (glow)") : (null, null);
                        w = new WinVista()
                        {
                            ShowBottomText = selVar == "RTM" || GetBoolValue("Resume from hibernation"),
                            Hibernation = GetBoolValue("Resume from hibernation")
                        };
                        if (w is WinVista wv)
                        {
                            wv.Graphic.Source = selVar == "RTM" ? gvr : wvg;
                            wv.BottomText.Text = GetBoolValue("Resume from hibernation") ? GetStringValue("Resuming text", "undefined") : GetStringValue("Startup text", "undefined");
                            wv.BottomText.Foreground = new SolidColorBrush(GetColorValue("Foreground"));
                            if (GetBoolValue("Resume from hibernation"))
                            {
                                wv.Bar.Source = hbg;
                                wv.BarL.Source = hbg;
                                wv.BarR.Source = hbg;
                                wv.Glow.Source = hgg;
                            }
                            if (GetFontValue("Bottom text font") != null)
                            {
                                wv.BottomText.FontFamily = new FontFamily(GetFontValue("Bottom text font")?.FontFamily);
                                wv.BottomText.FontSize = GetFontValue("Bottom text font")?.FontSize ?? 0.0;
                            }
                        }
                        w.Closed += (_, _) =>
                        {
                            msv?.Close();
                            ms6?.Close();
                            ms7?.Close();
                            ms8?.Close();
                        };
                        break;
                    case Simulator.Windows7:
                        w = new Win7()
                        {
                            Graphic = ImageData.ContainsKey("Graphic") ? GetImageValue("Graphic") : null,
                            LoopFrame = GetIntValue("Loop start frame", 0),
                            FrameDelay = GetIntValue("Frame delay (ms)", 80),
                            InitialDelay = !GetBoolValue("Resume from hibernation"),
                            FrameCount = GetIntValue("Frame count", 0),
                            FrameWidth = GetIntValue("Frame width"),
                            FrameHeight = GetIntValue("Frame height"),
                            InitialDelayMs = GetIntValue("Initial delay (ms)")
                        };
                        if (w is Win7 w7)
                        {
                            w7.StartupText.Margin = new Thickness(0, GetIntValue("Startup text margin", 235), 0, 0);
                            w7.AnimationGrid.Margin = new Thickness(0, 0, 0, GetIntValue("Animation margin", 100));
                            w7.StartupText.Text = GetBoolValue("Resume from hibernation") ? GetStringValue("Resuming text", "undefined") : GetStringValue("Startup text", "undefined");
                            w7.StartupText.Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 255, 255, 255)));
                            w7.RootGrid.Background = new SolidColorBrush(GetColorValue("Background", Color.FromArgb(255, 0, 0, 0)));
                            w7.CopyrightText.Foreground = new SolidColorBrush(GetColorValue("Secondary", Color.FromArgb(255, 128, 128, 128)));
                            w7.CopyrightText.Margin = new Thickness(0, 0, 0, GetIntValue("Copyright text margin", 51));
                            w7.CopyrightText.Text = GetStringValue("Copyright", "undefined");
                            if (GetFontValue("Center text font") != null && GetFontValue("Copyright font") != null)
                            {
                                w7.StartupText.FontFamily = new FontFamily(GetFontValue("Center text font")?.FontFamily);
                                w7.StartupText.FontSize = GetFontValue("Center text font")?.FontSize ?? 0.0;
                                w7.CopyrightText.FontFamily = new FontFamily(GetFontValue("Copyright font")?.FontFamily);
                                w7.CopyrightText.FontSize = GetFontValue("Copyright font")?.FontSize ?? 0.0;
                            }
                        }
                        break;
                    case Simulator.Windows1to2:
                        w = new Win1()
                        {
                            LogoData = GetDataValue("Logo"),
                            OSName = GetBoolValue("386 version") ? GetStringValue("Operating system (386)", "undefined") : GetStringValue("Operating system", "undefined"),
                            Version = (GetBoolValue("386 version") ? "  " : "") + ((GetChoice("Variant") != null) && (GetChoice("Variant")?.SelectedValue == "Premiere Edition") ? GetStringValue("Version (Premiere)", "undefined") : GetStringValue("Version", "undefined")),
                            Copyright = GetStringValue("Copyright", "undefined"),
                            Trademark = GetStringValue("Trademark", "undefined"),
                            Background = new SolidColorBrush(GetColorValue("Background", Color.FromArgb(255, 0, 0, 0))),
                            Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 255, 255, 255))),
                            FrameDelay = GetIntValue("Frame delay (ms)", 64)
                        };
                        break;
                    case Simulator.Windows3:
                        w = new Win3()
                        {
                            OS = GetStringValue("Operating system", "undefined"),
                            Version = GetStringValue("Version", "undefined"),
                            Copyright = GetStringValue("Copyright", "undefined"),
                            Graphic = GetImageValue("Graphic" + ((GetChoice("Variant") != null) ? (" (" + GetChoice("Variant")?.SelectedValue + ")") : "")),
                            Background = new SolidColorBrush(GetColorValue("Background", Color.FromArgb(255, 0, 0, 0))),
                            Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 255, 255, 255))),
                            Dither = GetColorValue("Dither pattern", Color.FromArgb(255, 255, 0, 255)),
                            Shading = GetColorValue("Shading", Color.FromArgb(255, 128, 128, 128)),
                            ThreePointOne = GetBoolValue("ThreePointOne")
                        };

                        if (w is Win3 w3)
                        {
                            if (!GetBoolValue("ThreePointOne") && GetFontValue("Center text font") != null && GetFontValue("Version text font") != null && GetFontValue("Copyright font") != null)
                            {
                                w3.CenterText.FontFamily = new FontFamily(GetFontValue("Center text font")?.FontFamily);
                                w3.CenterText.FontSize = GetFontValue("Center text font")?.FontSize ?? 0.0;
                                w3.VersionText.FontFamily = new FontFamily(GetFontValue("Version text font")?.FontFamily);
                                w3.VersionText.FontSize = GetFontValue("Version text font")?.FontSize ?? 0.0;
                                w3.BottomText.FontFamily = new FontFamily(GetFontValue("Copyright font")?.FontFamily);
                                w3.BottomText.FontSize = GetFontValue("Copyright font")?.FontSize ?? 0.0;
                                w3.MsftLogo.Margin = new Thickness(3, 5, 0, 0);
                            }
                        }
                        break;
                    case Simulator.PaletteCycleSimulator:
                        var gr = ImageData.ContainsKey("Graphic") ? GetImageValue("Graphic") : null;
                        var cc = GetBoolValue("Chicago");
                        var del = GetIntValue("Frame delay (ms)", 100);
                        if (GetChoice("Variant") != null)
                        {
                            switch (GetChoice("Variant")?.SelectedValue)
                            {
                                case "Build 58s":
                                default:
                                    break;
                                case "Final Beta":
                                    gr = GetImageValue("Graphic (Final Beta)");
                                    del = GetIntValue("Final beta frame delay (ms)", 100);
                                    cc = false;
                                    break;
                                case "Build 405":
                                    gr = GetImageValue("Graphic (Build 405)");
                                    del = GetIntValue("Final beta frame delay (ms)", 100);
                                    cc = false;
                                    break;
                                case "Beta 1":
                                    gr = GetImageValue("Graphic (Beta 1)");
                                    break;
                                case "Beta 2":
                                    gr = GetImageValue("Graphic (Beta 2)");
                                    break;
                                case "Beta 2.1":
                                    gr = GetImageValue("Graphic (Beta 2.1)");
                                    break;
                                case "Beta 3":
                                    gr = GetImageValue("Graphic (Beta 3)");
                                    break;
                            }
                        }
                        w = new PalCycle()
                        {
                            GraphicData = gr,
                            Delay = del,
                            Chicago = cc
                        };
                        break;
                    case Simulator.WindowsWhistler:
                        var (wwg, msw) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                        var (wwh, msh) = ImageData.ContainsKey("Throbber") ? GetImage("Throbber") : (null, null);
                        w = new WinWhistler()
                        {
                            Colors = [GetColorValue("Segment (red)", Color.FromArgb(255, 255, 0, 0)), GetColorValue("Segment (green)", Color.FromArgb(255, 0, 255, 0)), GetColorValue("Segment (blue)", Color.FromArgb(255, 0, 0, 255)), GetColorValue("Segment (yellow)", Color.FromArgb(255, 255, 255, 0))],
                            FadeIn = GetBoolValue("Simulate fade-in", true),
                            FadeOut = GetBoolValue("Simulate fade-out"),
                            FadeInFrameDelay = GetIntValue("Fade-in frame delay (ms)", 100),
                            FadeOutFrameDelay = GetIntValue("Fade-out frame delay (ms)", 100),
                            SegmentDelay = GetIntValue("Segment frame delay (ms)") != -1 ? GetIntValue("Segment frame delay (ms)", 100)
                                           : GetIntValue("Throbber frame delay (ms)") != -1 ? GetIntValue("Throbber frame delay (ms)", 100)
                                           : GetIntValue("Fade frame delay (ms)", 100),
                            SegmentOffset = GetIntValue("Segment fade offset (ms)", 100),
                            AltMode = GetBoolValue("AltMode"),
                            Beta1Mode = GetBoolValue("Beta1"),
                            Build2474Mode = GetBoolValue("Build"+/*tomago*/"2474")
                        };
                        if (w is WinWhistler ww)
                        {
                            ww.GraphicImage.Source = wwg;
                            ww.HighlightImage.Source = wwh;
                            ww.Closed += (_, _) =>
                            {
                                msw?.Close();
                                msh?.Close();
                            };
                        }
                        break;
                    case Simulator.Windows7BetaM2:
                        var (w7m2g, msw7m2) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                        var (w7m2p, msw7m2p) = ImageData.ContainsKey("Progress") ? GetImage("Progress") : (null, null);
                        w = new Win7_M2()
                        {
                            Delay = GetIntValue("Frame delay (ms)", 64)
                        };
                        if (w is Win7_M2 w7m2)
                        {
                            w7m2.BackgroundImg.Source = w7m2g;
                            w7m2.ProgressBarImg.Source = w7m2p;
                            w7m2.Closed += (_, _) =>
                            {
                                msw7m2?.Close();
                                msw7m2p?.Close();
                            };
                        }
                        break;
                    case Simulator.Windows7BetaM3:
                        w = new Win7_M3()
                        {
                            Delay = GetIntValue("Frame delay (ms)"),
                            Graphic = ImageData.ContainsKey("Progress") ? GetImageValue("Progress") : null,
                            EarlyBuild = GetBoolValue("EarlyM3"),
                            FrameCount = GetIntValue("Frame count", 0),
                            FrameWidth = GetIntValue("Frame width", 0),
                            FrameHeight = GetIntValue("Frame height", 0),
                            InitialDelay = GetIntValue("Initial delay (ms)"),
                            Loop = GetIntValue("Loop start frame"),
                            LoopEnd = GetIntValue("Loop end frame"),
                            FadeIn = GetBoolValue("Simulate fade-in")
                        };
                        if (w is Win7_M3 w7m3)
                        {
                            if (GetIntValue("Left") != -1)
                            {
                                w7m3.ProgressBarImg.Margin = new Thickness(GetIntValue("Left"), GetIntValue("Top"), 0, 0);
                            }
                            if (!GetBoolValue("EarlyM3"))
                            {
                                w7m3.StartupText.Text = GetStringValue("Startup text", "");
                                w7m3.StartupText.Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 255, 255, 255)));
                                w7m3.CopyrightText.Text = GetStringValue("Copyright", "");
                                w7m3.RootGrid.Background = new SolidColorBrush(GetColorValue("Background"));
                                w7m3.CopyrightText.Foreground = new SolidColorBrush(GetColorValue("Secondary", Color.FromArgb(255, 128, 128, 128)));
                                if (GetFontValue("Center text font") == null || GetFontValue("Copyright font") == null) break;
                                w7m3.StartupText.FontFamily = new FontFamily(GetFontValue("Center text font")?.FontFamily);
                                w7m3.StartupText.FontSize = GetFontValue("Center text font")?.FontSize ?? 0.0;
                                w7m3.CopyrightText.FontFamily = new FontFamily(GetFontValue("Copyright font")?.FontFamily);
                                w7m3.CopyrightText.FontSize = GetFontValue("Copyright font")?.FontSize ?? 0.0;
                            } else
                            {
                                w7m3.StartupText2.Text = GetStringValue("Startup text", "undefined");
                                w7m3.StartupText2.Foreground = new SolidColorBrush(GetColorValue("Foreground", Color.FromArgb(255, 255, 255, 255)));
                                var (w7m3g, msw7m3g) = ImageData.ContainsKey("Graphic") ? GetImage("Graphic") : (null, null);
                                w7m3.RootGrid.Background = new ImageBrush(w7m3g);
                                w7m3.Closed += (_, _) => msw7m3g?.Close();
                                if (GetFontValue("Center text font") == null) break;
                                w7m3.StartupText2.FontFamily = new FontFamily(GetFontValue("Center text font")?.FontFamily);
                                w7m3.StartupText2.FontSize = GetFontValue("Center text font")?.FontSize ?? 0.0;
                            }
                        }
                        break;
                    default:
                        TaskDialogOptions config = new()
                        {
                            Owner = Window.GetWindow(parent),
                            MainInstruction = Localization.Strings.SimulatorError,
                            Content = Localization.Strings.ErrorsNotImplemented,
                            CustomButtons = [Localization.Strings.DialogOK],
                            MainIcon = TaskDialogIcon.Error,
                            Title = Localization.Strings.ProgramName
                        };
                        TaskDialog.Show(config);
                        return null;
                }
                if (up.Bools["Blank secondary monitors"])
                {
                    foreach (var screen in Screen.AllScreens)
                    {
                        if (screen.Primary) continue;
                        Window bl = CreateBlankWindow(screen, formCursor);
                        bl.Show();
                        bl.WindowState = WindowState.Maximized;
                        bl.MouseRightButtonUp += (_, _) => WbssCommon.OneToOne(w);
                        bl.KeyDown += (_, e) => WbssCommon.CheckKey(w, e);
                        bl.MouseDoubleClick += (_, _) => WbssCommon.MouseDoubleClick(w);
                        var closeCall = false;
                        var ignore = false;
                        bl.Closing += (_, _) =>
                        {
                            if (w.IsVisible && w.IsLoaded && !closeCall && !ignore)
                            {
                                closeCall = true;
                                w?.Close();
                            }
                        };
                        bl.Closed += (_, _) => App.CheckWindows();
                        w.Closed += (_, _) =>
                        {
                            if (bl.IsVisible && bl.IsLoaded && !closeCall)
                            {
                                closeCall = true;
                                bl?.Close();
                            }
                        };

                        if (!up.Bools["Fullscreen"])
                        {
                            ignore = true;
                            bl?.Close();
                        }

                        w.StateChanged += (_, _) =>
                        {
                            if (w.WindowState == WindowState.Maximized && w.WindowStyle == WindowStyle.None)
                            {
                                ignore = false;
                                bl = CreateBlankWindow(screen, formCursor);
                                bl.Show();
                                bl.WindowState = WindowState.Maximized;
                                bl.MouseRightButtonUp += (_, _) => WbssCommon.OneToOne(w);
                                bl.KeyDown += (_, e) => WbssCommon.CheckKey(w, e);
                                bl.MouseDoubleClick += (_, _) => WbssCommon.MouseDoubleClick(w);
                            }
                            else
                            {
                                ignore = true;
                                bl?.Close();
                            }
                        };
                        if (Screen.PrimaryScreen != null)
                        {
                            var bnds = Screen.PrimaryScreen.Bounds;
                            w.WindowStartupLocation = WindowStartupLocation.Manual;
                            w.Left = bnds.Left;
                            w.Top = bnds.Top;
                        }
                    }
                }
                w.WindowStyle = up.Bools["Fullscreen"] ? WindowStyle.None : WindowStyle.SingleBorderWindow;
                w.WindowState = up.Bools["Fullscreen"] ? WindowState.Maximized : WindowState.Normal;
                if (w.FindName("VBox") is Viewbox vb)
                {
                    vb.Stretch = up.SelectedStretchMode switch
                    {
                        UserPreferences.StretchMode.Fill => Stretch.Fill,
                        UserPreferences.StretchMode.NoStretch => Stretch.None,
                        UserPreferences.StretchMode.Uniform => Stretch.Uniform,
                        _ => Stretch.None
                    };

                    if (w is not Win2k && w is not WinXP)
                    {
                        w.DpiChanged += (_, e) =>
                        {
                            if (vb.HorizontalAlignment != System.Windows.HorizontalAlignment.Center) return;
                            if (!w.IsLoaded) return;
                            if (vb.Child is Grid gr)
                            {
                                if (double.IsNaN(gr.Width)) return;
                                vb.MaxWidth = gr.Width * (1.0 / e.NewDpi.DpiScaleX);
                                vb.MaxHeight = gr.Height * (1.0 / e.NewDpi.DpiScaleY);
                            }
                            else if (vb.Child is Image img)
                            {
                                if (double.IsNaN(img.Width)) return;
                                vb.MaxWidth = img.Width * (1.0 / e.NewDpi.DpiScaleX);
                                vb.MaxHeight = img.Height * (1.0 / e.NewDpi.DpiScaleY);
                            }
                            else if (vb.Child is Viewbox vb2)
                            {
                                if (double.IsNaN(vb.Width)) return;
                                vb.MaxWidth = vb2.Width * (1.0 / e.NewDpi.DpiScaleX);
                                vb.MaxHeight = vb2.Height * (1.0 / e.NewDpi.DpiScaleY);
                            }
                        };
                    }

                    if (vb.Stretch == Stretch.None && !((w is Win2k) || (w is WinXP)))
                    {
                        w.Loaded += (_, _) =>
                        {
                            vb.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                            vb.VerticalAlignment = VerticalAlignment.Center;
                            if (vb.Child is Grid gr)
                            {
                                if (double.IsNaN(gr.Width)) return;
                                vb.MaxWidth = gr.Width * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleX);
                                vb.MaxHeight = gr.Height * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleY);
                            }
                            else if (vb.Child is Image img)
                            {
                                if (double.IsNaN(img.Width)) return;
                                vb.MaxWidth = img.Width * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleX);
                                vb.MaxHeight = img.Height * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleY);
                            }
                            else if (vb.Child is Viewbox vb2)
                            {
                                if (double.IsNaN(vb.Width)) return;
                                vb.MaxWidth = vb2.Width * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleX);
                                vb.MaxHeight = vb2.Height * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleY);
                            }
                            vb.Stretch = Stretch.UniformToFill;
                        };
                    }

                    if (up.Enums["Scale filtering"] is UserPreferences.ScaleFilter sf)
                    {
                        if (sf == UserPreferences.ScaleFilter.NearestNeighbor)
                        {
                            RenderOptions.SetBitmapScalingMode(vb, BitmapScalingMode.NearestNeighbor);
                        }
                        else if (sf == UserPreferences.ScaleFilter.HighQuality)
                        {
                            RenderOptions.SetBitmapScalingMode(vb, BitmapScalingMode.HighQuality);
                        }
                    }
                }
                w.MouseRightButtonUp += (_, _) => WbssCommon.OneToOne(w);
                w.KeyDown += (_, e) => WbssCommon.CheckKey(w, e);
                w.MouseDoubleClick += (_, _) => WbssCommon.MouseDoubleClick(w);
                w.Cursor = formCursor;
                w.Closed += (_, _) => App.CheckWindows();
                if (w.WindowStyle != WindowStyle.None)
                    w.SizeToContent = SizeToContent.Height;
                w.ResizeMode = ResizeMode.NoResize;
                w.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                if (up.SelectedStretchMode == UserPreferences.StretchMode.NoStretch && !up.Bools["Fullscreen"])
                {
                    w.SizeToContent = SizeToContent.WidthAndHeight;
                    w.ResizeMode = ResizeMode.CanMinimize;
                } else
                {
                    w.Loaded += (_, _) =>
                    {
                        if (w.WindowState == WindowState.Maximized && w.WindowStyle == WindowStyle.None) return;
                        w.ResizeMode = ResizeMode.CanResize;
                        w.SizeToContent = SizeToContent.Manual;
                    };
                }
                return w;
            }
            catch (Exception ex)
            {
                Program.LogLine($"Program crashed: {ex.Message} (preset: {Name})");
                Program.LogLine(ex.StackTrace ?? "");
                Program.Crash(ex);
                return null;
            }
        }

        private static Window CreateBlankWindow(Screen screen, System.Windows.Input.Cursor formCursor)
        {
            return new Window()
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Left = screen.Bounds.Left,
                Top = screen.Bounds.Top,
                Width = screen.Bounds.Width,
                Height = screen.Bounds.Height,
                WindowStyle = WindowStyle.None,
                Cursor = formCursor,
                Background = new SolidColorBrush(Color.FromArgb(255, 0, 0, 0)),
                ShowInTaskbar = false,
                ShowActivated = false
            };
        }

        /// <summary>
        /// Intialize simulator with default values
        /// </summary>
        private void InitializeSimulator()
        {
            List<int> increments;
            switch (SimulatorType)
            {
                case Simulator.WindowsMetro:
                    SetValue("Initial delay (ms)", 4900);
                    SetValue("Foreground", Color.FromRgb(255, 255, 255));
                    SetValue("Background", Color.FromRgb(0, 0, 0));
                    SetValue("Loading bar size", 22);
                    SetValue("Line thickness", 3);
                    SetValue("Enable BGRT", false);
                    SetValue("Graphic", Properties.Resources.dummy, true);
                    SetValue("Logo offset", 200);
                    SetValue("Progress bar offset", 152);
                    SetValue("Simulate fade-out", true);
                    SetValue("Frame delay (ms)", 24);
                    break;
                case Simulator.WindowsNT:
                    increments = [];
                    increments.Add(Program.RNG.Next(5000, 7000));
                    for (int i = 0; i < 3; i++)
                    {
                        increments.Add(Program.RNG.Next(0, 100));
                    }
                    SetValue("Dots progress", [.. increments]);
                    break;
                case Simulator.Windows2000:
                    increments = [];
                    for (int i = 0; i < 19; i++)
                    {
                        increments.Add(Program.RNG.Next(0, 5000));
                    }
                    SetValue("Blocks progress", [.. increments]);
                    SetValue("Graphic (Bottom)", Properties.Resources.Windows_2000_CopyProgress, true);
                    break;
                case Simulator.WindowsXPVista:
                    SetValue("Simulate fade-in", true);
                    SetValue("Fade-in frame delay (ms)", 100);
                    SetValue("Throbber frame delay (ms)", 50);
                    SetValue("Vertical throbber margin", 354);
                    SetValue("Horizontal throbber margin", 259);
                    SetValue("Segment count", 15);
                    break;
                case Simulator.Windows7:
                    SetValue("Loop start frame", 60);
                    SetValue("Frame delay (ms)", 80);
                    SetValue("Resume from hibernation", false);
                    SetValue("Startup text margin", 235);
                    SetValue("Copyright text margin", 51);
                    SetValue("Animation margin", 100);
                    break;
                case Simulator.Windows9x:
                    HideValue("Invert");
                    SetValue("Frame step (pixels)", 32);
                    SetValue("Frame delay (ms)", 100);
                    break;
                case Simulator.Windows1to2:
                    SetValue("Frame delay (ms)", 64);
                    break;
                case Simulator.WindowsVistaOrb:
                    SetValue("Autoclose", true);
                    SetValue("Play startup sound", true);
                    break;
                case Simulator.PaletteCycleSimulator:
                    SetValue("Frame delay (ms)", 100);
                    break;
                case Simulator.Windows3:
                    SetValue("ThreePointOne", true);
                    HideValue("ThreePointOne");
                    break;
            }
            HideValue("FriendlyName");
            Program.LogLine($"Initialized simulator: {Name} ({Type})");
        }
    }
}
