using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Windows;
using Application = System.Windows.Application;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for About.xaml
    /// </summary>
    public partial class About : UserControl
    {
        #region Assembly Attribute Accessors

        public static string AssemblyVersion
        {
            get
            {
                var assemblyVer = Assembly.GetExecutingAssembly().GetName().Version;
                var majorVer = assemblyVer?.Major;
                var minorVer = assemblyVer?.Minor;
                return string.Format("{0}.{1}{2}{3}", majorVer, minorVer, assemblyVer?.Build > 0 ? "." + assemblyVer?.Build : "", (majorVer > 0 ? "" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 2 ? " (pre-alpha)" : (int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 5 ? " (alpha)" : int.Parse(minorVer.ToString()?[0].ToString() ?? "0") < 9 ? " (beta)" : " (release candidate)")))) ?? "N/A";
            }
        }

        public static string AssemblyDescription
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyDescriptionAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyDescriptionAttribute)attributes[0]).Description;
            }
        }

        public static string AssemblyTitle
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyTitleAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyTitleAttribute)attributes[0]).Title;
            }
        }

        public static string AssemblyCopyright
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCopyrightAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCopyrightAttribute)attributes[0]).Copyright;
            }
        }

        public static string AssemblyCompany
        {
            get
            {
                object[] attributes = Assembly.GetExecutingAssembly().GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
                if (attributes.Length == 0)
                {
                    return "";
                }
                return ((AssemblyCompanyAttribute)attributes[0]).Company;
            }
        }
        #endregion
        public About()
        {
            InitializeComponent();
        }

        private void UpdateCheckButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current is not App app) return;
            UpdateCheckButton.IsEnabled = false;
            new Thread(async () =>
            {
                await app.CheckUpdateAsync(true);
                Dispatcher.Invoke(() =>
                {
                    UpdateCheckButton.IsEnabled = true;
                });
            }).Start();
        }

        private void BugReportButton_Click(object sender, RoutedEventArgs e)
        {
            Program.SendReport(null);
        }

        private void UserManualButton_Click(object sender, RoutedEventArgs e)
        {
            byte[] manualData;
            try
            {
                manualData = ResourceTool.GetBinaryResource("WBSSP manual." + CultureInfo.CurrentUICulture.Name + ".pdf");
            } catch (FileNotFoundException)
            {
                manualData = ResourceTool.GetBinaryResource("WBSSP manual.pdf");
            }

            var tmpPath = Path.ChangeExtension(Path.GetTempFileName(), ".pdf");
            using var fs = File.OpenWrite(tmpPath);

            fs.Write(manualData);
            fs.Close();
            Program.LogLine($"Opening user manual: \"{tmpPath}\"");
            Process.Start(new ProcessStartInfo() {
                FileName = tmpPath,
                UseShellExecute = true
            });
            Task.Delay(20000).ContinueWith(_ => {
                File.Delete(tmpPath);
                Program.LogLine($"Deleting temporary file: \"{tmpPath}\"");
            });
        }
    }
}
