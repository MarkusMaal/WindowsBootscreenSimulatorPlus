using System.Diagnostics;
using System.Globalization;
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

        [STAThread]
        public static void Main(string[] args)
        {
            try
            {
                if (!args.Contains("/ns") && !args.Contains("/splash_test"))
                {
                    SplashWindow = new();
                    SplashWindow.Show();
                }
                if (args.Contains("/test"))
                    Test = true;
                try
                {
                    if (File.Exists("DELETE_ME")) File.Delete("DELETE_ME");
                    if (File.Exists("dload.dat")) File.Delete("dload.dat");
                } catch
                {
                    Debug.WriteLine("[ERROR] Unable to temporary file. Will try again next time the program starts.");
                }
                App app = new();
                app.InitializeComponent();
                Application.EnableVisualStyles(); // makes ColorDialog and FontDialog look nicer
                app.Run();
            } catch (Exception ex) when (!Debugger.IsAttached)
            {
                Crash(ex);
            }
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
                CustomButtons = [Localization.Strings.BugReportSend, Localization.Strings.BugReportWaive]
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
            var verStr = string.Format("{0}.{1}{2}", majorVer, minorVer, (majorVer > 0 ? "" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 2 ? " (pre-alpha)" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 5 ? " (alpha)" : " (beta)")))) ?? "N/A";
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
