using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for WinXP.xaml
    /// </summary>
    public partial class WinXP : Window
    {

        internal bool FadeIn { get; init; } = false;
        public required byte[] Throbber { get; init; }
        public required byte[] Graphic { get; init; }
        public required int FadeInFrameDelay { get; init; }
        public required int ThrobberFrameDelay { get; set; }
        public required int Segments { get; set; }

        public WinXP()
        {
            InitializeComponent();
        }
        int pos = 1;
        private Image? throbberA;
        private Image? throbberB;
        private Image? throbberC;

        private void AnimateBar()
        {
            if (ThrobberFrameDelay == -1)
            {
                ThrobberFrameDelay = 100;
            }
            DispatcherTimer dispatcherTimer = new()
            {
                Interval = TimeSpan.FromMilliseconds(ThrobberFrameDelay)
            };
            if (Segments > 15) Segments = 15;
            dispatcherTimer.Tick += (sender, e) =>
            {
                if ((pos - 4 > 0) && (pos - 4 < (Segments+1)))
                {
                    ((Image)this.FindName("Throbber" + (pos - 4).ToString())).Source = null;
                }
                if ((pos - 3 > 0) && (pos - 3 < (Segments + 1)))
                {
                    ((Image)this.FindName("Throbber" + (pos - 3).ToString())).Source = throbberA?.Source;
                }
                if ((pos - 2 > 0) && (pos - 2 < (Segments + 1)))
                {
                    ((Image)this.FindName("Throbber" + (pos - 2).ToString())).Source = throbberB?.Source;
                }
                if ((pos - 1 > 0) && (pos - 1 < (Segments + 1)))
                {
                    ((Image)this.FindName("Throbber" + (pos - 1).ToString())).Source = throbberC?.Source;
                }
                if ((pos > 0) && (pos < (Segments + 1)))
                {
                    ((Image)this.FindName("Throbber" + (pos).ToString())).Source = null;
                }

                pos++;
                if (pos == (Segments + 1) + 5)
                {
                    pos = 1;
                }
            };
            dispatcherTimer.Start();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var ms = new MemoryStream(Graphic);
            var bmp = new BitmapImage();
            bmp.BeginInit();
            try
            {
                bmp.StreamSource = ms;
                bmp.EndInit();
                BottomLoader.Background = new ImageBrush(bmp);
            } catch
            {
                BottomLoader.Background = new ImageBrush(BitmapSource.Create(8, 9, 1.0, 1.0, PixelFormats.Rgb24, null, new byte[8 * 9 * 3], 8 * 3));
            }
            new Thread(() =>
            {
                try
                {
                    if (FadeIn)
                    {
                        Thread.Sleep(5 * FadeInFrameDelay);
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
                        throbberA = GetCroppedImageResource(Throbber, new Int32Rect(0, 0, 6, 9));
                        throbberB = GetCroppedImageResource(Throbber, new Int32Rect(8, 0, 6, 9));
                        throbberC = GetCroppedImageResource(Throbber, new Int32Rect(16, 0, 6, 9));
                        AnimateBar();
                    });
                } catch (TaskCanceledException)
                {
                    Debug.WriteLine("[DEBUG] Cancelled fade-in for Windows XP/Vista bootscreen");
                    return;
                }
            }).Start();
        }

        private static Image? GetCroppedImageResource(byte[] data, Int32Rect crop)
        {
            BitmapImage biImg = new();
            MemoryStream ms = new(data);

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

        public static CroppedBitmap CropBitmapImage(BitmapImage source, Int32Rect cropArea)
        {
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

        private void Window_MouseRightButtonUp(object sender, MouseButtonEventArgs e) => WbssCommon.ResetWindow(this, new Size(656, 519));
        public void Window_KeyDown(object sender, KeyEventArgs e) => WbssCommon.CheckKey(this, e);
        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e) => WbssCommon.MouseDoubleClick(this);
    }
}
