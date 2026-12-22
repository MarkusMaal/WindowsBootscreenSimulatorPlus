using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Image = System.Windows.Controls.Image;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for WinXP.xaml
    /// </summary>
    public partial class WinXP : Window
    {

        internal bool FadeIn { get; init; } = false;
        public required byte[]? Throbber { get; init; }
        public required byte[]? Graphic { get; init; }
        public required int FadeInFrameDelay { get; init; }
        public required int ThrobberFrameDelay { get; set; }
        public required int Segments { get; set; }
        public required bool BootskinMode { get; init; }
        public required int PosX { get; init; }
        public required int PosY { get; init; }
        private System.Windows.Media.Color? firstColor; // first color in palette, for BootskinXP loading bar simulation

        public WinXP()
        {
            InitializeComponent();
            this.DpiChanged += (sender, e) =>
            {
                if (!this.IsLoaded) return;
                Rescale(e.NewDpi.DpiScaleX, e.NewDpi.DpiScaleY);
            };
        }
        int pos = 1;
        private Image? throbberA;
        private Image? throbberB;
        private Image? throbberC;

        private void Rescale(double sx, double sy)
        {
            RootGrid.Width = 640 * (1.0 / sx);
            RootGrid.Height = 480 * (1.0 / sy);
            StackPanel1.Width = RootGrid.Width;
            BottomLoader.Width = RootGrid.Width;
            BottomLoader.Height = RootGrid.Height;
            ThrobberBar.Margin = new Thickness(PosX * (1.0 / sx), PosY * (1.0 / sy), 0, 0);
            ThrobberBar.Clip = new RectangleGeometry(new Rect(0, 0, sx * 8 * Segments, 9 * sy));
            var dpiX = 1.0 / sx;
            var dpiY = 1.0 / sy;
            foreach (var child in ThrobberBar.Children)
            {
                if (child is Image img)
                {
                    img.Width = (BootskinMode ? 8 : 6) * dpiX;
                    img.Height = 9 * dpiY;
                    img.Margin = new Thickness(0, 0, (BootskinMode ? 0 : 2) * dpiX, 0);
                    img.Stretch = Stretch.Fill;
                }
            }
        }

        private void AnimateBar()
        {
            var dpiX = 1.0 / VisualTreeHelper.GetDpi(this).DpiScaleX;
            var dpiY = 1.0 / VisualTreeHelper.GetDpi(this).DpiScaleY;
            if (BootskinMode)
            {
                pos = 4;
                for (int i = 1; i <= 15; i++)
                {
                    if (FindName($"Throbber{i}") is Image img)
                    {
                        img.Width = 8 * dpiX;
                        img.Margin = new Thickness(0);
                    }
                }
            }
            if (ThrobberFrameDelay == -1)
            {
                ThrobberFrameDelay = 100;
            }
            DispatcherTimer dispatcherTimer = new()
            {
                Interval = TimeSpan.FromMilliseconds(ThrobberFrameDelay)
            };
            if (Segments > 15)
            {
                for (int i = 16; i <= Segments; i++)
                {
                    ThrobberBar.Children.Add(new Image()
                    {
                        Name = $"Throbber{i}",
                        Width = (BootskinMode ? 8 : 6) * dpiX,
                        Height = 9 * dpiY,
                        Margin = new Thickness(0,0,(BootskinMode ? 0 : 2) * dpiX,0),
                        Stretch = Stretch.None
                    });
                }
            }
            if ((Segments == -1)) Segments = 15;
            if (Segments == 0)
            {
                return;
            }
            dispatcherTimer.Tick += (sender, e) =>
            {
                dpiX = 1.0 / VisualTreeHelper.GetDpi(this).DpiScaleX;
                dpiY = 1.0 / VisualTreeHelper.GetDpi(this).DpiScaleY;
                if ((pos - 4 > 0) && (pos - 4 < (Segments+1)))
                {
                    ((Image)ThrobberBar.Children[pos - 5]).Source = BootskinMode && (pos != Segments + 3) ? GetBlackImage() : null;
                }
                if ((pos - 3 > 0) && (pos - 3 < (Segments + 1)))
                {
                    ((Image)ThrobberBar.Children[pos - 4]).Source = throbberA?.Source;
                }
                if ((pos - 2 > 0) && (pos - 2 < (Segments + 1)))
                {
                    ((Image)ThrobberBar.Children[pos - 3]).Source = throbberB?.Source;
                }
                if ((pos - 1 > 0) && (pos - 1 < (Segments + 1)))
                {
                    ((Image)ThrobberBar.Children[pos - 2]).Source = throbberC?.Source;
                }
                if ((pos > 0) && (pos < (Segments + 1)) && !BootskinMode)
                {
                    ((Image)ThrobberBar.Children[pos - 1]).Source = null;
                }

                if (BootskinMode)
                {
                    BlackDummyFill.Visibility = Visibility.Visible;
                    BlackDummyFill.Height = 8 * dpiY;
                    BlackDummyFill.Margin = new Thickness((ThrobberBar.Margin.Left + 8 * (pos - 4)) * dpiX, (ThrobberBar.Margin.Top + VisualTreeHelper.GetDpi(this).DpiScaleY) * dpiY, 0, 0);
                }
                pos++;
                if (pos == (BootskinMode ? Segments + 3 : (Segments + 1) + 5))
                {
                    pos = BootskinMode ? 5 : 1;
                    if (BootskinMode)
                    {
                        ((Image)ThrobberBar.Children[Segments - 1]).Source = GetBlackImage();
                        ((Image)ThrobberBar.Children[Segments - 2]).Source = GetBlackImage();
                        ((Image)ThrobberBar.Children[Segments - 3]).Source = GetBlackImage();
                        ((Image)ThrobberBar.Children[0]).Source = throbberA?.Source;
                        ((Image)ThrobberBar.Children[1]).Source = throbberB?.Source;
                        ((Image)ThrobberBar.Children[2]).Source = throbberC?.Source;
                        BlackDummyFill.Margin = new Thickness(ThrobberBar.Margin.Left * dpiX, (ThrobberBar.Margin.Top) * dpiY, 0, 0);
                    }
                }
            };
            dispatcherTimer.Start();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var ms = new MemoryStream(Graphic ?? []);
            var bmp = new BitmapImage();
            bmp.BeginInit();
            try
            {
                bmp.StreamSource = ms;
                bmp.EndInit();
                BottomLoader.Background = new ImageBrush(bmp);
            } catch
            {
                Program.LogLine("Failed to display graphic for Windows XP/Vista boot screen simulator, using a blank placeholder graphic");
                BottomLoader.Background = new ImageBrush(BitmapSource.Create(8, 9, 1.0, 1.0, PixelFormats.Rgb24, null, new byte[8 * 9 * 3], 8 * 3));
            }
            Rescale(VisualTreeHelper.GetDpi(this).DpiScaleX, VisualTreeHelper.GetDpi(this).DpiScaleY);
            new Thread(() =>
            {
                try
                {
                    if (FadeIn)
                    {
                        Thread.Sleep(5 * Math.Max(FadeInFrameDelay, 1));
                        var levels = 16.0;
                        for (int i = 0; i < (int)levels; i++)
                        {
                            Dispatcher.Invoke(() => RootGrid.Opacity += 1.0 / levels);
                            Thread.Sleep(FadeInFrameDelay);
                        }
                        Thread.Sleep(FadeInFrameDelay);
                    }
                    Dispatcher.Invoke(() =>
                    {
                        RootGrid.Opacity = 1.0;
                        throbberA = GetCroppedImageResource(Throbber, new Int32Rect(0, 0, BootskinMode ? 8 : 6, 9));
                        throbberB = GetCroppedImageResource(Throbber, new Int32Rect(8, 0, BootskinMode ? 8 : 6, 9));
                        throbberC = GetCroppedImageResource(Throbber, new Int32Rect(16, 0, 6, 9));
                        AnimateBar();
                    });
                } catch (TaskCanceledException)
                {
                    Program.LogLine("Cancelled fade-in for Windows XP/Vista bootscreen");
                    return;
                }
            }).Start();
        }

        private Image? GetCroppedImageResource(byte[]? data, Int32Rect crop)
        {
            BitmapImage biImg = new();
            MemoryStream ms = new(data ?? []);

            try
            {
                biImg.BeginInit();
                biImg.StreamSource = ms;
                biImg.EndInit();
                Image cropped = new()
                {
                    Source = CropBitmapImage(biImg, crop)
                };
                return cropped;
            } catch
            {
                Program.LogLine("Failed to display loading throbber for Windows XP/Vista boot screen, using a magenta placeholder");
                byte[] pixels = new byte[8 * 9 * 3];
                for (int i = 0; i < 8 * 9 * 3; i+=3)
                {
                    pixels[i] = 255;
                    pixels[i+1] = 0;
                    pixels[i+2] = 255;
                }
                var bmp = BitmapSource.Create(8, 9, 1.0, 1.0, PixelFormats.Rgb24, null, pixels.ToArray(), 8 * 3);
                
                return new Image() { Source = bmp };
            }
        }

        private BitmapSource? GetBlackImage()
        {
            byte[] pixels = new byte[8 * 9 * 3];
            for (int i = 0; i < 8 * 9 * 3; i += 3)
            {
                pixels[i] = firstColor?.R ?? 0;
                pixels[i + 1] = firstColor?.G ?? 0;
                pixels[i + 2] = firstColor?.B ?? 0;
            }
            return BitmapSource.Create(8, 9, 1.0, 1.0, PixelFormats.Rgb24, null, pixels.ToArray(), 8 * 3);
        }

        public CroppedBitmap CropBitmapImage(BitmapImage source, Int32Rect cropArea)
        {
            firstColor = source.Palette?.Colors.First() ?? Colors.Black;
            CroppedBitmap cb = new(source, cropArea);
            return cb;
        }


        private void Window_Closed(object sender, EventArgs e)
        {
            if (throbberA == null || throbberB == null || throbberC == null) return;
            throbberA.Source = null;
            throbberB.Source = null;
            throbberC.Source = null;
        }
    }
}
