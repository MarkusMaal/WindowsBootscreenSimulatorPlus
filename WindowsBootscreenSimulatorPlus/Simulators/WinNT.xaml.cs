using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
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
                        Program.LogLine("Failed to format string for boot screen text");
                        bootscreenText = [
                            OsInfo,
                        HardInfo,
                        cuteDots
                        ];
                    }
                    try
                    {
                        var bmp = WbssCommon.DrawCharacters(bg, fg, bootscreenText, 640, 480);
                        bmp?.CopyPixels(pixels, bmp.PixelWidth * 3, 0);
                        if (bmp == null) continue;
                        var pixelWidth = bmp.PixelWidth;
                        var pixelHeight = bmp.PixelHeight;
                        var dpiX = bmp.DpiX;
                        var dpiY = bmp.DpiY;
                        Dispatcher.Invoke(() =>
                        {
                            var lpixels = pixels;
                            bmp = BitmapSource.Create(pixelWidth, pixelHeight, dpiX, dpiY, PixelFormats.Rgb24, null, lpixels, pixelWidth * 3);
                            GenerateCenterText.Visibility = Visibility.Collapsed;
                            RasterImage.Source = bmp;
                            if (Cursor != Cursors.None)
                                Cursor = Cursors.Arrow;
                        });
                    }
                    catch (TaskCanceledException)
                    {
                        Program.LogLine("Cannot draw image for Windows NT simulator - main thread has exited!");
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
