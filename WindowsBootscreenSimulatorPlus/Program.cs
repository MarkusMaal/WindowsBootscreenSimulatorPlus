using System.Diagnostics;
using System.IO;
using System.Reflection;
using TaskDialogInterop;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;

namespace WindowsBootscreenSimulatorPlus
{
    internal class Program
    {
        private const string RepoUrl = "https://github.com/MarkusMaal/WindowsBootscreenSimulatorPlus";
        public static Splash? SplashWindow;
        public static bool Test { get; set; } = false;
        public static Random RNG = new();
        public static bool Log { get; set; } = false;
        private static string PreLoadLog = "";
        public static bool Help { get; set; } = false;

        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                App? app = null;
                if (!args.Contains("/ns") && !args.Contains("/splash_test"))
                {
                    SplashWindow = new();
                    SplashWindow.Show();
                }
                if (args.Contains("/test"))
                {
                    Test = true;
                    if (SplashWindow != null) SplashWindow.CenterText.Text = Localization.Strings.SplashTest;
                }
                if (args.Contains("/log"))
                    Log = true;
                if (args.Contains("/?"))
                    Help = true;
                try
                {
                    if (File.Exists("wbssp.log")) File.Delete("wbssp.log");
                    if (File.Exists("DELETE_ME")) File.Delete("DELETE_ME");
                    if (File.Exists("dload.dat")) File.Delete("dload.dat");
                }
                catch
                {
                    LogLine("Failed to delete temporary files. Will try again next time the program starts.");
                }
                new Thread(Application.EnableVisualStyles).Start();
                app = new();
                app.Run();
            } catch (Exception ex) when (!Debugger.IsAttached)
            {
                LogLine($"Program crashed: {ex.Message}\n{ex.StackTrace}");
                Crash(ex);
            }
        }

        public static void LogLine(string line)
        {
            var logLine = $"[{DateTime.Now}] {line}" + Environment.NewLine;
            Console.Write(logLine);
            if (System.Windows.Application.Current is App app && app.UserPreferences == null)
            {
                PreLoadLog += logLine;
            }
            if (!Log) return;
            try
            {
                File.AppendAllText("wbssp.log", logLine);
            }
            catch (IOException)
            {
                Debug.WriteLine(logLine); // write to debug output as a fallback
            }
            catch (UnauthorizedAccessException)
            {
                Debug.WriteLine(logLine); // write to debug output as a fallback
            }
        }

        public static void DumpLog()
        {
            File.AppendAllText("wbssp.log", PreLoadLog);
        }

        public static bool IsSplashVisible()
        {
            var res = false;
            SplashWindow?.Dispatcher.Invoke(() => res = SplashWindow.IsVisible);
            return res;
        }

        public static void HideSplash()
        {
            SplashWindow?.Dispatcher.Invoke(SplashWindow.Hide);
        }

        public static void CloseSplash()
        {
            SplashWindow?.Dispatcher.Invoke(SplashWindow.Close);
        }

        public static void Crash(Exception ex)
        {
            TaskDialogOptions opt = new()
            {
                Owner = null,
                MainInstruction = Localization.Strings.BugUnhandled,
                MainIcon = TaskDialogIcon.Error,
                Content = Localization.Strings.CrashBugReportText,
                CustomMainIcon = Properties.Resources.bug,
                CustomButtons = [Localization.Strings.BugReportSend, Localization.Strings.BugReportWaive],
                Title = Localization.Strings.ProgramName
            };
            var res = TaskDialog.Show(opt).CustomButtonResult;
            if (res == 0)
            {
                new Thread(() =>
                {
                    SendReport(ex);
                }).Start();
                Thread.Sleep(5000);
            }
        }

        public static async void SendReport(Exception? ex)
        {
            var assemblyVer = Assembly.GetExecutingAssembly().GetName().Version;
            var majorVer = assemblyVer?.Major;
            var minorVer = assemblyVer?.Minor;
            var verStr = string.Format("{0}.{1}{2}", majorVer, minorVer, (majorVer > 0 ? "" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 2 ? " (pre-alpha)" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 5 ? " (alpha)" : int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 9 ? " (beta)" : " (release candidate)")))) ?? "N/A";
            var exD = $"""
                
                ## Exception details
                ```
                {ex?.Message}
                {ex?.StackTrace}
                
                Source: {ex?.Source}
                ```

                """;
            if (ex == null) exD = "";
            var unencodedBody = $"""
                ## Activity
                <describe what you were doing before this crash occured in as much detail as possible>

                ## Steps to reproduce
                <describe what steps someone else can take to reproduce the same bug>
                {exD}
                ## Software details

                Program version: {verStr}
                Operating system version: {Environment.OSVersion.VersionString}
                CLR version: {Environment.Version}
                """;

            var title = ex != null ? "Program%20crash%20report" : "Bug%20report";
            Process.Start(new ProcessStartInfo
            {
                FileName = $"{RepoUrl}/issues/new/?title={title}&labels=bug&body={Uri.EscapeDataString(unencodedBody)}",
                UseShellExecute = true
            });
        }
    }
}
