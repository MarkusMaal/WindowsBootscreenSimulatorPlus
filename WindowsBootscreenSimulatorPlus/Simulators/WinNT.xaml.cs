using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Cursors = System.Windows.Input.Cursors;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for WinNT.xaml
    /// </summary>
    public partial class WinNT : Window
    {

        public required string OsInfo { get; init; }
        public required string HardInfo { get; init; }
        public required int[] Dots { get; init; }

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GetPhysicallyInstalledSystemMemory(out long TotalMemoryInKilobytes);

        public WinNT()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var bg = ((SolidColorBrush)Background).Color;
            var fg = ((SolidColorBrush)Foreground).Color;
            Caret.Fill = new SolidColorBrush(fg);
            Background = new SolidColorBrush(Colors.Black);
            if (Debugger.IsAttached)
            {
                GenerateCenterText.Visibility = Visibility.Visible;
            }
            var cuteDots = "";
            GetPhysicallyInstalledSystemMemory(out long memKb);

            new Thread(() =>
            {
                for (int i = 0; i < (Dots.Length > 0 ? Dots.Length : 1); i++)
                {
                    var pixels = new byte[640 * 480 * 3];
                    string[] bootscreenText = [];
                    try
                    {
                        bootscreenText = [
                            string.Format(OsInfo, memKb),
                        string.Format(HardInfo, HardInfo.Contains("Kb") ? memKb : memKb / 1024),
                        cuteDots
                        ];
                    }
                    catch (FormatException)
                    {
                        bootscreenText = [
                            OsInfo,
                        HardInfo,
                        cuteDots
                        ];
                    }
                    try
                    {
                        Dispatcher.Invoke(() =>
                        {
                            var bmp = WbssCommon.DrawCharacters(bg, fg, bootscreenText, 640, 480);
                            GenerateCenterText.Visibility = Visibility.Collapsed;
                            RasterImage.Source = bmp;
                            if (Cursor != Cursors.None)
                                Cursor = Cursors.Arrow;
                        });
                    }
                    catch (TaskCanceledException)
                    {
                        Debug.WriteLine("[DEBUG] Cannot draw image - main thread has exited!");
                        return;
                    }
                    if (Dots.Length > i)
                        Thread.Sleep(Dots[i]);
                    cuteDots += ".";
                }
            }).Start();
        }
    }
}
