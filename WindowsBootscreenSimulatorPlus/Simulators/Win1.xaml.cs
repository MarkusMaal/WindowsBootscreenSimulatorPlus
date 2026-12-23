using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Color = System.Windows.Media.Color;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for Win1.xaml
    /// </summary>
    public partial class Win1 : Window
    {
        public required string OSName { get; init; }
        public required string Version { get; init; }
        public required string Copyright { get; init; }
        public required string Trademark { get; init; }
        public required byte[] LogoData { get; init; }
        public required int FrameDelay { get; init; }
        public Win1()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var bgCol = ((SolidColorBrush)Background).Color;
            var fgCol = ((SolidColorBrush)Foreground).Color;
            Background = new SolidColorBrush(Colors.Black);
            BgGrid.Background = new SolidColorBrush(Colors.Black);
            new Thread(() =>
            {
                Thread.Sleep(128);
                for (int i = 0; i < 8; i++)
                {
                    Dispatcher.Invoke(() => InterleaveLogo(i, bgCol));
                    Thread.Sleep(FrameDelay);
                }
            }).Start();
            new Thread(() =>
            {
                Thread.Sleep(128);
                Dispatcher.Invoke(() =>
                {
                    string[] lines = [OSName, Version];
                    var centerText = WbssCommon.DrawCharacters(bgCol, fgCol, lines, 8 * Math.Max(lines[0].Length, lines[^1].Length), lines.Length * 16, true);
                    CenterText.Source = centerText;
                    CenterText.Width = Math.Max(lines[0].Length, lines[^1].Length) * 8;
                    lines = [Copyright, Trademark];
                    var bottomText = WbssCommon.DrawCharacters(bgCol, fgCol, lines, 8 * Math.Max(lines[0].Length, lines[^1].Length), lines.Length * 16, true);
                    BottomText.Source = bottomText;
                    BottomText.Width = Math.Max(lines[0].Length, lines[^1].Length) * 8;
                    BgGrid.Background = new SolidColorBrush(bgCol);
                });
            }).Start();
        }

        private void InterleaveLogo(int shift, Color background)
        {

            var outputWidth = 81;
            var pixels = new byte[outputWidth * 36];
            if (LogoData.Length == 0) return;
            var scanLine1 = LogoData.Take(67 * 36 / 2).ToArray();
            var scanLine2 = LogoData.Skip(67 * 36 / 2).Take(67 * 36 / 2).ToArray();

            List<Color> colorPalette = [];
            colorPalette.Add(background);
            colorPalette.Add(Colors.Black);
            colorPalette.Add(Colors.White);
            colorPalette.Add(((SolidColorBrush)Foreground).Color);

            for (int y = 0; y < 36; y++)
            {
                for (int x = 0; x < 67; x++)
                {
                    if (y % 2 == 0)
                    {
                        pixels[y * outputWidth + x + shift] = scanLine1[67 * (y / 2) + x];
                    }
                    else
                    {
                        pixels[(y + 1) * outputWidth - 67 + x - shift] = scanLine2[67 * (y / 2) + x];
                    }
                }
            }

            var doublePixels = new byte[outputWidth * 74];
            for (int y = 0; y < 74 - 2; y+=2)
            {
                for (int x = 0; x < outputWidth; x++)
                {
                    var originalPixel = pixels[(y / 2) * outputWidth + x];
                    doublePixels[y * outputWidth + x] = originalPixel;
                    doublePixels[(y + 1) * outputWidth + x] = originalPixel;
                }
            }
            BgGrid.Background = new SolidColorBrush(background);
            LogoTest.Source = BitmapSource.Create(outputWidth * 4, 74, 1.0, 1.0, PixelFormats.Indexed2, new BitmapPalette(colorPalette), doublePixels.ToArray(), outputWidth);
            LogoTest.Width = outputWidth * 8;
        }
    }
}
