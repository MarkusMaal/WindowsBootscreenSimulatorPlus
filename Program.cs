using System.Diagnostics;
using System.Reflection;
using TaskDialogInterop;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;

namespace WindowsBootscreenSimulatorPlus
{
    internal class Program
    {
        private const string RepoUrl = "https://github.com/MarkusMaal/WindowsBootscreenSimulatorPlus";

        [STAThread]
        public static void Main()
        {
            try
            {
                App app = new();
                app.InitializeComponent();
                app.Run();
            } catch (Exception ex) when (!Debugger.IsAttached)
            {
                TaskDialogOptions opt = new()
                {
                    Owner = null,
                    MainInstruction = "Unhandled exception",
                    MainIcon = TaskDialogIcon.Error,
                    Content = $"Uh oh, looks like Windows Bootscreen Simulator Plus has crashed and must now close.\r\n\r\nIf this is the first time this has happened, restart the program. If this keeps happening, try figuring out exactly the cause of the crash and then send a bug report to the developer(s) describing the bug.",
                    CustomMainIcon = Properties.Resources.bug,
                    CustomButtons = ["Send bug report", "Don't send"]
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
        }

        public static async void SendReport(Exception ex)
        {
            var assemblyVer = Assembly.GetExecutingAssembly().GetName().Version;
            var majorVer = assemblyVer?.Major;
            var minorVer = assemblyVer?.Minor;
            var verStr = string.Format("{0}.{1}{2}", majorVer, minorVer, (majorVer > 0 ? "" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 2 ? " (pre-alpha)" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 5 ? " (alpha)" : " (beta)")))) ?? "N/A";
            var unencodedBody = $"""
                ## Activity
                <describe what you were doing before this crash occured in as much detail as possible>

                ## Steps to reproduce
                <describe what steps someone else can take to reproduce the same bug>

                ## Exception details
                ```
                {ex.Message}
                {ex.StackTrace}

                Source: {ex.Source}
                ```

                ## Software details

                Program version: {verStr}
                Operating system version: {Environment.OSVersion.VersionString}
                CLR version: {Environment.Version}
                """;
            
            Process.Start(new ProcessStartInfo
            {
                FileName = $"{RepoUrl}/issues/new/?title=Program%20crash%20report&labels=bug&body={Uri.EscapeDataString(unencodedBody)}",
                UseShellExecute = true
            });
        }
    }
}
