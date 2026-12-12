using MaterialDesignThemes.Wpf;
using Octokit;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using TaskDialogInterop;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application
    {
        public TemplateRegistry TemplateRegistry = new();
        public UserPreferences UserPreferences = new();
        public static Theme DefaultTheme { get; } = new PaletteHelper().GetTheme();
        public static bool ShowMain { get; set; }
        private enum ArgTypes
        {
            FileName,
            TemplateIndex,
            BoolStretch,
            BoolFullscreen,
            BoolCursor,
            ScaleFilter,
            Timeout
        }
        /// <summary>
        /// Terminates the app if every window is closed (i.e. kills orphaned threads).
        /// This ensures the application doesn't stay running in the background.
        /// </summary>
        public static void CheckWindows()
        {
            if (Current.Windows.Cast<Window>().Where(win => win.IsLoaded).ToArray().Length == 0)
            {
                Current.Shutdown();
                return;
                /*new Thread(() =>
                {
                    for (int i = 0; i < 100; i++)
                    {
                        Thread.Sleep(10);
                    }
                    Environment.Exit(0);
                }).Start();*/
            }
        }

        public async Task CheckUpdateAsync(bool interactive)
        {
            try
            {
                var genericCulture = new System.Globalization.CultureInfo("en-US");
                var github = new GitHubClient(new ProductHeaderValue("WindowsBootscreenSimulatorPlus"));
                var releases = await github.Repository.Release.GetAll("MarkusMaal", "WindowsBootscreenSimulatorPlus");
                var assemblyVer = Assembly.GetExecutingAssembly().GetName().Version;
                var majorVer = assemblyVer?.Major;
                var minorVer = assemblyVer?.Minor;
                var maxVer = 0.0;
                var maxUrl = "";
                var changes = "";
                var cpuArchitecture = System.Runtime.InteropServices.RuntimeInformation.ProcessArchitecture.ToString().ToLower();
                foreach (var release in releases)
                {

                    if (double.TryParse(release.TagName, genericCulture, out var result) && result >= maxVer)
                    {
                        maxVer = result;
                        maxUrl = release.Assets.First(p => p.Name.EndsWith($"_{cpuArchitecture}.exe")).BrowserDownloadUrl;
                        changes = release.Body.Split('\n')[0].TrimEnd('\r'); 
                    }
                }
                if (!double.TryParse($"{majorVer}.{minorVer}", genericCulture, out var asmVer)) return;
                asmVer += 0.001 * assemblyVer.Build;
                Dispatcher.Invoke(() =>
                {
                    if (maxVer > asmVer)
                    {
                        TaskDialogOptions opt = new()
                        {
                            Owner = MainWindow,
                            MainInstruction = "Update available",
                            Content = $"There is a new version of Windows Bootscreen Simulator Plus ({maxVer.ToString(genericCulture)}) available.\r\n\r\nWhat's new?\r\n{changes}\r\n\r\nWould like to download it now?",
                            CommonButtons = TaskDialogCommonButtons.YesNo,
                            MainIcon = TaskDialogIcon.Information
                        };
                        if (TaskDialog.Show(opt).Result == TaskDialogSimpleResult.Yes)
                        {
                            var updater = new Updater()
                            {
                                DownloadUrl = maxUrl,
                                Background = MainWindow.Background
                            };
                            updater.Show();
                            MainWindow.Close();
                            updater.Closing += (_, _) =>
                            {
                                var exePath = System.Windows.Forms.Application.ExecutablePath;
                                File.Move(exePath, "DELETE_ME");
                                File.SetAttributes("DELETE_ME", FileAttributes.Hidden);
                                File.Move("dload.dat", exePath);
                                Process.Start(new ProcessStartInfo(exePath)
                                {
                                    UseShellExecute = true,
                                    Arguments = "/update"
                                });
                                Environment.Exit(0);
                            };
                        }
                    }
                    else if (interactive)
                    {
                        TaskDialogOptions opt = new()
                        {
                            Owner = MainWindow,
                            MainInstruction = "No updates available",
                            Content = "This version of Windows Bootscreen Simulator Plus is up to date.",
                            CommonButtons = TaskDialogCommonButtons.OK,
                            MainIcon = TaskDialogIcon.Information
                        };
                        TaskDialog.Show(opt);
                    } else
                    {
                        Debug.WriteLine("[DEBUG] Update check passed - this version is up to date");
                    }
                });
            } catch (RateLimitExceededException)
            {
                if (!interactive)
                {
                    Debug.WriteLine("[ERROR] Rate limit exceeded for update checking, try again later");
                    return;
                }
                Dispatcher.Invoke(() =>
                {
                    TaskDialogOptions opt = new()
                    {
                        Owner = MainWindow,
                        MainInstruction = "Error checking for updates",
                        Content = "Please try again later",
                        FooterText = "API rate limit exceeded",
                        CommonButtons = TaskDialogCommonButtons.OK,
                        MainIcon = TaskDialogIcon.Error
                    };
                    TaskDialog.Show(opt);
                });
            }
            
            catch (System.Net.Http.HttpRequestException ex)
            {
                if (!interactive)
                {
                    Debug.WriteLine("[ERROR] Update check fail: " + ex.Message);
                    return;
                }

                Dispatcher.Invoke(() =>
                {
                    TaskDialogOptions opt = new()
                    {
                        Owner = MainWindow,
                        MainInstruction = "Error checking for updates",
                        Content = "Make sure you are connected to a network and have access to the internet.",
                        FooterText = ex.Source + ": " + ex.Message,
                        CommonButtons = TaskDialogCommonButtons.OK,
                        MainIcon = TaskDialogIcon.Error
                    };
                    TaskDialog.Show(opt);
                });
            }
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            var context = ArgTypes.FileName;
            var simIdx = -1;
            var autoClose = -1;
            var updateMsg = false;
            ShowMain = true;
            foreach (var arg in e.Args)
            {
                switch (arg)
                {
                    case "/?":
                        TaskDialogOptions fileErr = new()
                        {
                            Owner = MainWindow,
                            MainInstruction = "Command line arguments",
                            Content = """
                            /? - Show command line arguments
                            /ns - Disable splash screen
                            /f [filename] - Template file to load (/f is optional if other arguments are omitted)
                            /s [index] - Simulate bootscreen at the specified index
                            /bs - Stretch boot screen (only used if running with /s flag)
                            /bn - 1:1 scale boot screen (only used if running with /s flag)
                            /bf - Enable full screen mode (only used if running with /s flag)
                            /bh - Hide cursor (only used if running with /s flag)
                            /bm - Blank secondary displays (only used if running with /s flag)
                            /de - Disable easter eggs (only used if running with /s flag)
                            /filter - Specify scale filtering mode (requires /s flag, valid values include: NearestNeighbor, HighQuality)
                            /t [milliseconds] - Close the simulator after specified amount of time (required /s flag)
                            """,
                            CommonButtons = TaskDialogCommonButtons.OK,
                            MainIcon = TaskDialogIcon.Information
                        };
                        if (Program.SplashWindow.IsVisible)
                            Program.SplashWindow.Hide();
                        TaskDialog.Show(fileErr);
                        if (!e.Args.Contains("/ns"))
                            Program.SplashWindow.Close();
                        CheckWindows();
                        return;
                    case "/ns":
                        continue;
                    case "/f":
                        context = ArgTypes.FileName;
                        break;
                    case "/t":
                        context = ArgTypes.Timeout;
                        break;
                    case "/s":
                        context = ArgTypes.TemplateIndex;
                        ShowMain = false;
                        break;
                    case "/bs":
                        UserPreferences.SelectedStretchMode = UserPreferences.StretchMode.Fill;
                        break;
                    case "/bn":
                        UserPreferences.SelectedStretchMode = UserPreferences.StretchMode.NoStretch;
                        break;
                    case "/bm":
                        UserPreferences.Bools["Blank secondary monitors"] = true;
                        break;
                    case "/bf":
                        UserPreferences.Bools["Fullscreen"] = true;
                        break;
                    case "/bh":
                        UserPreferences.Bools["Show cursor"] = false;
                        break;
                    case "/de":
                        UserPreferences.Bools["Enable easter eggs"] = false;
                        break;
                    case "/filter":
                        context = ArgTypes.ScaleFilter;
                        break;
                    case "/update":
                        updateMsg = true;
                        break;
                    default:
                        switch (context)
                        {
                            case ArgTypes.FileName:
                                try
                                {
                                    ImportTemplates(arg);
                                } catch (Exception ex)
                                {
                                    ShowError(ex.Message);
                                }
                                break;
                            case ArgTypes.TemplateIndex:
                                if (int.TryParse(arg, out var value) && value >= 0 && value < TemplateRegistry.Templates.Count) {
                                    simIdx = value;
                                    break;
                                }
                                ShowError("Simulator value was not in the valid range");
                                break;
                            case ArgTypes.ScaleFilter:
                                UserPreferences.Enums["Scale filtering"] = arg == "NearestNeighbor" ? UserPreferences.ScaleFilter.NearestNeighbor : arg == "HighQuality" ? UserPreferences.ScaleFilter.HighQuality : UserPreferences.ScaleFilter.Auto;
                                break;
                            case ArgTypes.Timeout:
                                if (int.TryParse(arg, out var v2) && v2 > 0)
                                {
                                    autoClose = v2;
                                    break;
                                }
                                ShowError("Timeout value was not in the valid range");
                                break;
                        }
                        break;
                }
            }
            if (simIdx > -1)
            {
                MainWindow = TemplateRegistry.Templates[simIdx].CreateWindow(null);
                MainWindow?.Show();
                if (Program.SplashWindow.IsVisible)
                {
                    Program.SplashWindow.Hide();
                    Program.SplashWindow.Close();
                }
                if (autoClose > 0)
                {
                    new Thread(() =>
                    {
                        Thread.Sleep(autoClose);
                        Dispatcher.Invoke(() =>
                        {
                            MainWindow?.Close();
                        });
                    }).Start();
                }
            } else
            {
                MainWindow = new MainWindow();
                if (updateMsg)
                {
                    MainWindow.Loaded += (_, _) =>
                    {
                        new Thread(() =>
                        {
                            Thread.Sleep(500);
                            Dispatcher.Invoke(() =>
                            {
                                TaskDialogOptions opt = new()
                                {
                                    Owner = MainWindow,
                                    MainInstruction = "Update successful",
                                    CommonButtons = TaskDialogCommonButtons.OK,
                                    MainIcon = TaskDialogIcon.Information
                                };
                                TaskDialog.Show(opt);
                            });
                        }).Start();
                    };
                }
                MainWindow.Show();
            }
        }

        private void ShowError(string message)
        {
            TaskDialogOptions fileErr = new()
            {
                Owner = MainWindow,
                MainInstruction = "Error",
                Content = message,
                CommonButtons = TaskDialogCommonButtons.OK,
                MainIcon = TaskDialogIcon.Error
            };
            var spl = false;
            if (Program.SplashWindow.IsVisible)
            {
                Program.SplashWindow.Hide();
                spl = true;
            }
            TaskDialog.Show(fileErr);
            if (spl)
                Program.SplashWindow.Close();
            CheckWindows();
        }

        public void ImportTemplates(string arg)
        {

            if (!File.Exists(arg))
            {
                ShowError("The file specified does not exist");
                return;
            }
            var content = "";
            if (new FileInfo(arg).Extension.Equals(".json", StringComparison.InvariantCultureIgnoreCase))
            {
                var fileHandle = File.OpenText(arg);
                content = fileHandle.ReadToEnd();
                fileHandle.Close();
            }
            else
            {
                uint jsonLength = 0;
                short minorVer = 0;
                short majorVer = 0;
                using FileStream ofs = File.OpenRead(arg);
                var buffer = new byte[4];
                ofs.Position = 0x14;
                ofs.ReadExactly(buffer);
                majorVer = BitConverter.ToInt16(buffer.Take(2).ToArray());
                minorVer = BitConverter.ToInt16(buffer.Skip(2).Take(2).ToArray());
                ofs.Position += 4;
                ofs.ReadExactly(buffer);
                jsonLength = BitConverter.ToUInt32(buffer);
                ofs.Position = 0x28;
                var offlineSum = new byte[32];
                ofs.ReadExactly(offlineSum);
                ofs.Position = 0x48;
                buffer = new byte[ofs.Length - ofs.Position];
                ofs.ReadExactly(buffer);
                var onlineSum = SHA256.HashData(buffer);
                if (!onlineSum.SequenceEqual(offlineSum))
                {
                    throw new InvalidDataException("Incorrect SHA256 checksum. The file may be corrupt or created with a newer version of Windows Bootscreen Simulator Plus.\r\n\r\nMinimum version: " + majorVer + "." + minorVer);
                }
                if (majorVer > Assembly.GetExecutingAssembly().GetName().Version?.Major)
                {
                    throw new NotImplementedException("This file was created for a newer version of Windows Bootscreen Simulator Plus and it's incompatible with this release.\r\n\r\nMinimum version: " + majorVer + "." + minorVer);
                }
                if (minorVer > Assembly.GetExecutingAssembly().GetName().Version?.Minor)
                {
                    TaskDialogOptions compWarnConfig = new()
                    {
                        Owner = MainWindow,
                        MainInstruction = "Warning",
                        Content = $"The file was created for a newer version of Windows Bootscreen Simulator Plus than you're currently using. You may try to open it, but it will be missing features present in newer versions of Windows Bootscreen Simulator Plus. Are you sure you want to continue?\r\n\r\nMinimum version: {majorVer}.{minorVer}",
                        CommonButtons = TaskDialogCommonButtons.YesNo,
                        MainIcon = TaskDialogIcon.Warning
                    };
                    var res = TaskDialog.Show(compWarnConfig);
                    if (res.Result == TaskDialogSimpleResult.No)
                    {
                        return;
                    }
                }
                ofs.Position = 0x48;
                using (BrotliStream stream = new(ofs, CompressionMode.Decompress))
                {
                    const int size = 4096;
                    buffer = new byte[size];
                    using MemoryStream memory = new();
                    int count = 0;
                    do
                    {
                        count = stream.Read(buffer, 0, size);
                        if (count > 0) memory.Write(buffer, 0, count);
                    }
                    while (count > 0);
                    content = Encoding.UTF8.GetString(memory.ToArray());
                    memory.Close();
                }
                if (content.Length != jsonLength)
                {
                    throw new InvalidDataException("JSON data length is invalid");
                }
                ofs.Close();
            }
            TemplateRegistry.Deserialize(content);
            if (MainWindow is MainWindow mw)
                mw.Refresh();
        }
    }


}
