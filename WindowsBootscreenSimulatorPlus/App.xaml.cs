using MaterialDesignThemes.Wpf;
using Octokit;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Threading;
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

        [LibraryImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static partial bool AllocConsole();

        public TemplateRegistry? TemplateRegistry;
        public UserPreferences? UserPreferences;

        public static Theme DefaultTheme { get; } = new PaletteHelper().GetTheme();
        public static bool ShowMain { get; set; }
        private bool updateMsg = false;
        private enum ArgTypes
        {
            FileName,
            TemplateIndex,
            BoolStretch,
            BoolFullscreen,
            BoolCursor,
            ScaleFilter,
            Timeout,
            Language
        }

        public App()
        {
            if (Debugger.IsAttached || Program.Help)
            {
                AllocConsole();
                Console.Title = Localization.Strings.ProgramName;
            }
            Program.LogLine("Application started");
            Program.LogLine($"Version: {Assembly.GetExecutingAssembly().GetName().Version?.Major}.{Math.Round(10.0 * (Assembly.GetExecutingAssembly().GetName().Version?.Minor * 0.1 + Assembly.GetExecutingAssembly().GetName().Version?.Build * 0.01) ?? 0.0, 1).ToString(new CultureInfo("en-US"))}");
            Program.LogLine($"Operating system: {RuntimeInformation.OSDescription}");
            Program.LogLine($"CPU architecture: {RuntimeInformation.ProcessArchitecture.ToString().ToLower()}");
            Program.LogLine($"Available CPU threads: {Environment.ProcessorCount}");
            new Thread(() =>
            {
                TemplateRegistry = new();
                UserPreferences = new();
            }).Start();
            InitializeComponent();
        }

        /// <summary>
        /// Terminates the app if every window is closed (i.e. kills orphaned threads).
        /// This ensures the application doesn't stay running in the background.
        /// </summary>
        public static void CheckWindows()
        {
            ((App)Current).Dispatcher.Invoke(() =>
            {
                if (Current.Windows.Cast<Window>().Where(win => win.IsLoaded).ToArray().Length == 0)
                {
                    Program.LogLine("Shutting down application");
                    Current.Shutdown();
                    return;
                }
            });
        }

        public async void UpdateNow()
        {
            var genericCulture = new CultureInfo("en-US");
            var github = new GitHubClient(new ProductHeaderValue("WindowsBootscreenSimulatorPlus"));
            var releases = await github.Repository.Release.GetAll("MarkusMaal", "WindowsBootscreenSimulatorPlus");
            var assemblyVer = Assembly.GetExecutingAssembly().GetName().Version;
            var majorVer = assemblyVer?.Major;
            var minorVer = assemblyVer?.Minor;
            var maxVer = 0.0;
            var maxUrl = "";
            var changes = "";
            var cpuArchitecture = RuntimeInformation.ProcessArchitecture.ToString().ToLower();
            foreach (var release in releases)
            {
                if (release.Prerelease) continue;
                if (double.TryParse(release.TagName, genericCulture, out var result) && result >= maxVer)
                {
                    maxVer = result;
                    maxUrl = release.Assets.First(p => p.Name.EndsWith($"_{cpuArchitecture}.exe")).BrowserDownloadUrl;
                    changes = release.Body.Split('\n')[0].TrimEnd('\r');
                }
            }
            if (!double.TryParse($"{majorVer}.{minorVer}", genericCulture, out var asmVer)) return;
            asmVer += 0.001 * (assemblyVer?.Build ?? 0);
            UpdateNow(MainWindow, maxUrl);
        }

        public async Task CheckUpdateAsync(bool interactive)
        {
            try
            {
                Program.LogLine("Checking for updates");
                var genericCulture = new CultureInfo("en-US");
                var github = new GitHubClient(new ProductHeaderValue("WindowsBootscreenSimulatorPlus"));
                var releases = await github.Repository.Release.GetAll("MarkusMaal", "WindowsBootscreenSimulatorPlus");
                var assemblyVer = Assembly.GetExecutingAssembly().GetName().Version;
                var majorVer = assemblyVer?.Major;
                var minorVer = assemblyVer?.Minor;
                var maxVer = 0.0;
                var maxUrl = "";
                var changes = "";
                var cpuArchitecture = RuntimeInformation.ProcessArchitecture.ToString().ToLower();
                foreach (var release in releases)
                {
                    if (release.Prerelease) continue;
                    if (double.TryParse(release.TagName, genericCulture, out var result) && result >= maxVer)
                    {
                        maxVer = result;
                        maxUrl = release.Assets.First(p => p.Name.EndsWith($"_{cpuArchitecture}.exe")).BrowserDownloadUrl;
                        changes = release.Body.Split('\n')[0].TrimEnd('\r');
                        Program.LogLine($"Update download URL: {maxUrl}");
                    }
                }
                if (!double.TryParse($"{majorVer}.{minorVer}", genericCulture, out var asmVer)) return;
                asmVer += 0.001 * (assemblyVer?.Build ?? 0);
                Dispatcher.Invoke(() =>
                {
                    if (maxVer > asmVer)
                    {
                        Program.LogLine("Update available, notifying user");
                        if (!interactive)
                        {
                            if (MainWindow is MainWindow mw)
                            {
                                mw.SnackBarMessage1.ActionClick += (sender, e) =>
                                {
                                    mw.SnackBar1.IsActive = false;
                                    UpdateNow(MainWindow, maxUrl);
                                };
                                mw.SnackBar1.IsActive = true;
                                Task.Delay(8000).ContinueWith(_ =>
                                {
                                    Dispatcher.Invoke(() => mw.SnackBar1.IsActive = mw.SnackBarMessage1.ActionContent == null && !updateMsg);
                                });
                            }
                        } else
                        {
                            TaskDialogOptions opt = new()
                            {
                                Owner = MainWindow,
                                MainInstruction = Localization.Strings.UpdateAvailable,
                                Content = string.Format(Localization.Strings.UpdateMessage, maxVer.ToString(genericCulture), changes),
                                CustomButtons = [Localization.Strings.DialogYes, Localization.Strings.DialogNo],
                                MainIcon = TaskDialogIcon.Information,
                                Title = Localization.Strings.ProgramName
                            };
                            if (TaskDialog.Show(opt).CustomButtonResult == 0)
                            {
                                UpdateNow(MainWindow, maxUrl);
                            }
                        }
                    }
                    else if (interactive)
                    {
                        TaskDialogOptions opt = new()
                        {
                            Owner = MainWindow,
                            MainInstruction = Localization.Strings.NoUpdates,
                            Content = Localization.Strings.UpToDate,
                            CustomButtons = [Localization.Strings.DialogOK],
                            MainIcon = TaskDialogIcon.Information,
                            Title = Localization.Strings.ProgramName
                        };
                        TaskDialog.Show(opt);
                    } else
                    {
                        Program.LogLine("Update check passed - this version is up to date");
                    }
                });
            } catch (RateLimitExceededException)
            {
                Program.LogLine("Rate limit for update checking has been exceeded");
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
                        MainInstruction = Localization.Strings.ErrorsUpdateCheckHeader,
                        Content = Localization.Strings.ErrorsTryAgain,
                        FooterText = Localization.Strings.ErrorsApiQuota,
                        CustomButtons = [Localization.Strings.DialogOK],
                        MainIcon = TaskDialogIcon.Error,
                        Title = Localization.Strings.ProgramName
                    };
                    TaskDialog.Show(opt);
                });
            }
            
            catch (System.Net.Http.HttpRequestException ex)
            {
                Program.LogLine("Update check failed: " + ex.Message);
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
                        MainInstruction = Localization.Strings.ErrorsUpdateCheckHeader,
                        Content = Localization.Strings.ErrorsNoInternet,
                        FooterText = ex.Source + ": " + ex.Message,
                        CustomButtons = [Localization.Strings.DialogOK],
                        MainIcon = TaskDialogIcon.Error,
                        Title = Localization.Strings.ProgramName
                    };
                    TaskDialog.Show(opt);
                });
            }
        }

        private static void UpdateNow(Window MainWindow, string maxUrl)
        {
            if (MainWindow is not MainWindow mw) return;
            mw.SnackBar1.IsActive = true;
            mw.SnackBarMessage1.ActionContent = null;
            mw.SnackBarMessage1.Content = string.Format(Localization.Strings.UpdaterDownloaded, "0 B");
            var updater = new Updater()
            {
                DownloadUrl = maxUrl,
                Background = MainWindow.Background,
                SnackbarMessage = mw.SnackBarMessage1
            };
            updater.Show();
            updater.Closing += (_, _) =>
            {
                Program.LogLine("Relaunching the program to install the update");
                MainWindow.Close();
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

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            new Thread(() =>
            {
                Thread.Sleep(100);
                while (UserPreferences == null || TemplateRegistry == null)
                    Thread.Sleep(50);
                var context = ArgTypes.FileName;
                var simIdx = -1;
                var autoClose = -1;
                ShowMain = true;
                foreach (var arg in e.Args)
                {
                    switch (arg)
                    {
                        case "/?":
                            Console.Clear();
                            Console.WriteLine();
                            Console.WriteLine(Localization.Strings.CliArgsHeader);
                            Console.WriteLine();
                            Console.WriteLine(Localization.Strings.CliArgs);
                            if (Program.IsSplashVisible())
                                Program.HideSplash();
                            Console.Write($"{Environment.NewLine}{Localization.Strings.PaktcPrompt} . . . ");
                            Console.ReadKey();
                            if (!e.Args.Contains("/ns"))
                                Program.CloseSplash();
                            CheckWindows();
                            return;
                        case "/ns":
                        case "/log":
                        case "/test":
                            continue;
                        case "/f":
                            context = ArgTypes.FileName;
                            break;
                        case "/t":
                            context = ArgTypes.Timeout;
                            break;
                        case "/splash_test":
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
                        case "/lang":
                            context = ArgTypes.Language;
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
                                case ArgTypes.Language:
                                    try
                                    {
                                        CultureInfo.CurrentCulture = new CultureInfo(arg);
                                        CultureInfo.CurrentUICulture = new CultureInfo(arg);
                                    }
                                    catch (CultureNotFoundException)
                                    {
                                        Program.LogLine("Unknown culture specified: " + arg);
                                        ShowError(Localization.Strings.ErrorsBadLanguage);
                                    }
                                    break;
                                case ArgTypes.FileName:
                                    try
                                    {
                                        ImportTemplates(arg);
                                    }
                                    catch (Exception ex) when (!Debugger.IsAttached)
                                    {
                                        Program.LogLine("Error importing templates: " + ex.Message);
                                        ShowError(ex.Message);
                                    }
                                    break;
                                case ArgTypes.TemplateIndex:
                                    if (int.TryParse(arg, out var value) && value >= 0 && value < TemplateRegistry.Templates.Count)
                                    {
                                        simIdx = value;
                                        break;
                                    }
                                    ShowError(Localization.Strings.ErrorsBadSimulatorRange);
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
                                    ShowError(Localization.Strings.ErrorsTimeoutRange);
                                    break;
                            }
                            break;
                    }
                }
                Thread.Sleep(1);
                try
                {
                    Dispatcher.Invoke(() =>
                    {
                            if (e.Args.Contains("/splash_test"))
                            {
                                MainWindow = new Splash();
                                MainWindow?.Show();
                                return;
                            }
                            if (simIdx > -1)
                            {
                                MainWindow = TemplateRegistry.Templates[simIdx].CreateWindow(null);
                                MainWindow?.Show();
                                if (Program.IsSplashVisible())
                                {
                                    Program.HideSplash();
                                    Program.CloseSplash();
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
                            }
                            else
                            {
                                MainWindow = new MainWindow();
                                if (updateMsg)
                                {
                                    MainWindow.Loaded += (_, _) =>
                                    {
                                        new Thread(() =>
                                        {
                                            Dispatcher.Invoke(() =>
                                            {
                                                if (MainWindow is not MainWindow mw) return;
                                                mw.SnackBar1.IsActive = true;
                                                mw.SnackBarMessage1.Content = Localization.Strings.UpdateSuccess;
                                                mw.SnackBarMessage1.ActionContent = null;
                                                Task.Delay(8000).ContinueWith(_ =>
                                                {
                                                    Dispatcher.Invoke(() => mw.SnackBar1.IsActive = false);
                                                });
                                            });
                                        }).Start();
                                    };
                                }
                                MainWindow.Show();
                            }
                    });
                }
                catch (TaskCanceledException)
                {
                    Program.LogLine("App task cancelled");
                    return;
                }
            }).Start();
        }

        private void ShowError(string message)
        {
            Dispatcher.Invoke(() =>
            {
                TaskDialogOptions fileErr = new()
                {
                    Owner = MainWindow,
                    MainInstruction = Localization.Strings.ErrorGeneric,
                    Content = message,
                    CustomButtons = [Localization.Strings.DialogOK],
                    MainIcon = TaskDialogIcon.Error,
                    Title = Localization.Strings.ProgramName
                };
                var spl = false;
                if (Program.IsSplashVisible())
                {
                    Program.HideSplash();
                    spl = true;
                }
                TaskDialog.Show(fileErr);
                if (spl)
                    Program.CloseSplash();
                Shutdown();
            });
        }

        public void ImportTemplates(string arg)
        {
            if (TemplateRegistry == null) return;
            if (!File.Exists(arg))
            {
                Program.LogLine($"Templates file does not exist: \"{arg}\"");
                ShowError(Localization.Strings.FileNotExists);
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
                uint jsonLength;
                short minorVer;
                short majorVer;
                using FileStream ofs = File.OpenRead(arg);
                var buffer = new byte[0x10];
                ofs.ReadExactly(buffer);
                byte[] offlineMagicSum = [
                    0xAA, 0xF3, 0x61, 0x88, 0xFB, 0xF2, 0xEC, 0x41, 0x5A, 0x77, 0xC9, 0x5B,
                    0xC0, 0x8, 0xC2, 0x95, 0xA4, 0x7B, 0x3F, 0x30, 0x37, 0xFB, 0x1D, 0x8B, 0xDA, 0xCD, 0x84,
                    0x53, 0x89, 0x86, 0x4E, 0x21];
                var onlineMagicSum = SHA256.HashData(buffer);
                var magicMatch = true;
                for (int i = 0; i < offlineMagicSum.Length; i++)
                {
                    if (offlineMagicSum[i] != onlineMagicSum[i])
                    {
                        magicMatch= false;
                        break;
                    }
                }
                if (!magicMatch)
                    throw new InvalidDataException(Localization.Strings.ErrorsUnknownFormat);
                buffer = new byte[4];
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
                    throw new InvalidDataException(string.Format(Localization.Strings.ErrorsBadSha, majorVer, minorVer));
                }
                if (majorVer > Assembly.GetExecutingAssembly().GetName().Version?.Major)
                {
                    throw new NotImplementedException(string.Format(Localization.Strings.ErrorsIncompatible, majorVer, minorVer));
                }
                if (minorVer > Assembly.GetExecutingAssembly().GetName().Version?.Minor && majorVer == Assembly.GetExecutingAssembly().GetName().Version?.Major)
                {
                    var cancel = false;
                    Dispatcher.Invoke(() =>
                    {
                        TaskDialogOptions compWarnConfig = new()
                        {
                            Owner = MainWindow,
                            MainInstruction = Localization.Strings.WarningGeneric,
                            Content = string.Format(Localization.Strings.WarningOldVersion, majorVer, minorVer),
                            CustomButtons = [Localization.Strings.DialogYes, Localization.Strings.DialogNo],
                            MainIcon = TaskDialogIcon.Warning,
                            Title = Localization.Strings.ProgramName
                        };
                        var res = TaskDialog.Show(compWarnConfig);
                        if (res.CustomButtonResult == 1)
                            cancel = true;
                    });
                    if (cancel) return;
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
                    throw new InvalidDataException(Localization.Strings.ErrorsJsonLength);
                }
                ofs.Close();
            }
            TemplateRegistry.Deserialize(content);
            if (Thread.CurrentThread.GetApartmentState() != ApartmentState.STA || MainWindow is not MainWindow mw) return; // only run if we're on the UI thread
            mw.Refresh();
        }
    }


}
