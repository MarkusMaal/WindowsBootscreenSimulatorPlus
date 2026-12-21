using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using WindowsBootscreenSimulatorPlus.Fragments;
using Color = System.Windows.Media.Color;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for Win3.xaml
    /// </summary>
    public partial class Win3 : Window
    {
        public required string Copyright { get; init; }
        public required string Version { get; init; }
        public required string OS { get; init; }
        public required byte[] Graphic { get; init; }
        public required Color Dither { get; init; }
        public required Color Shading { get; init; }
        public required bool ThreePointOne { get; init; }
        public Win3()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var ms = new MemoryStream(Graphic);
            var logoBitmap = new BitmapImage();
            try
            {
                logoBitmap.BeginInit();
                logoBitmap.StreamSource = ms;
                logoBitmap.EndInit();
                MsftLogo.Source = logoBitmap;
            } catch (NotSupportedException)
            {
                Program.LogLine("Failed to decode graphic for Windows 3.x simulator");
                TemplatesView.ShowError(this, new FormatException(Localization.Strings.ErrorsImageFormat), TaskDialogInterop.TaskDialogIcon.Warning);
                MsftLogo.Source = null;
            }


            if (Foreground is SolidColorBrush sb)
            {
                BottomText.Foreground = new SolidColorBrush(sb.Color);
                RegisteredTrademarkLabel.Foreground = new SolidColorBrush(sb.Color);
                TrademarkLabel.Foreground = new SolidColorBrush(sb.Color);
            }


            // generate dither pattern
            var cols = new List<Color>
            {
                ((SolidColorBrush)Background).Color,
                Dither
            };

            Background = new SolidColorBrush(Colors.Black);

            if (ThreePointOne)
            {
                MsftLogo.Width = logoBitmap.PixelWidth;
                MsftLogo.Height = logoBitmap.PixelHeight;
                MsftLogo.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                MsftLogo.VerticalAlignment = System.Windows.VerticalAlignment.Center;
                Win3Grid.Background = new SolidColorBrush(cols[0]);
                BottomText.Visibility = Visibility.Hidden;
                RegisteredTrademarkLabel.Visibility = Visibility.Hidden;
                TrademarkLabel.Visibility = Visibility.Hidden;
                return;
            }

            CenterText.Effect = new DropShadowEffect()
            {
                BlurRadius = 0,
                Direction = 0,
                Color = Shading,
                ShadowDepth = 1.5
            };
            var pixels = new byte[4];
            pixels[0] = 1;
            pixels[3] = 1;
            Win3Grid.Background = new ImageBrush()
            {
                TileMode = TileMode.Tile,
                ViewportUnits = BrushMappingMode.Absolute,
                Viewport = new Rect(0, 0, 2, 2),
                ImageSource = BitmapSource.Create(2, 2, 1.0, 1.0, PixelFormats.Indexed8, new BitmapPalette(cols), pixels, 2)
            };

            CenterText.Text = OS;
            VersionText.Text = Version;
            BottomText.Content = Copyright;
        }
    }
}
