using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using TaskDialogInterop;
using Color = System.Windows.Media.Color;
using Point = System.Windows.Point;
using Rectangle = System.Windows.Shapes.Rectangle;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Win2k.xaml
    /// </summary>
    public partial class Win2k : Window
    {
        public TimeSpan Duration { get; set; }
        public Color progressColor = Color.FromArgb(0xFF, 0x00, 0x28, 0x9C);
        public int[] increments = new int[19];
        private int Progress { get; set; } = 0;
        public Point ProgressPos { get; set; } = new Point(274, 11);
        public required bool Beta { get; init; }
        public required bool AnimatedBeta { get; set; }
        private bool Terminate { get; set; } = false;
        private bool SkipBetaAnimation { get; set; } = false;
        public int FrameStep { get; set; } = 1;

        private readonly DispatcherTimer dispatcherTimer = new();

        public Win2k()
        {
            InitializeComponent();
            this.DpiChanged += (sender, e) =>
            {
                var sx = e.NewDpi.DpiScaleX;
                var sy = e.NewDpi.DpiScaleY;
                if (this.IsLoaded)
                    UpdateDpi(sx, sy);
            };
        }

        private void UpdateDpi(double sx, double sy)
        {
            RootGrid.Width = 640 * (1 / sx);
            RootGrid.Height = 480 * (1 / sy);
            StackPanel1.Width = RootGrid.Width * 2;
            LogoImage.Width = RootGrid.Width;
            LogoImage.Height = RootGrid.Height * (416 / 480.0);
            Slit.MinWidth = RootGrid.Width * 2;
            SlitA.Height = RootGrid.Height * (10 / 480.0);
            SlitB.Height = RootGrid.Height * (10 / 480.0);
            BottomLoader.Width = RootGrid.Width;
            BottomLoader.Height = RootGrid.Height * (54 / 480.0);
            if (Beta)
            {
                BetaLoader.Width = 640 * (1 / sx);
                BetaLoader.Height = 480 * (1 / sy);
                if (BetaBar.Source is BitmapImage bImg)
                {
                    BetaBar.Width = bImg.PixelWidth * (1 / sx);
                    BetaBar.Height = bImg.PixelHeight * (1 / sy);
                }
                else if (BetaBar.Source is BitmapSource bSrc)
                {
                    BetaBar.Width = bSrc.PixelWidth * (1 / sx);
                    BetaBar.Height = bSrc.PixelHeight * (1 / sy);
                }
                BetaBar.Margin = new Thickness(170 * (1.0 / VisualTreeHelper.GetDpi(this).DpiScaleX), 311 * (1.0 / VisualTreeHelper.GetDpi(this).DpiScaleY), 0, 0);
            }
            ResetAnimation();
            ClearDots();
            for (int i = 0; i < Progress; i++) DrawDot(i);
        }

        private void ResetAnimation()
        {
            Slit.RenderTransform = null;
            AnimateBar();
        }

        private void AnimateBar()
        {
            if (AnimatedBeta && !SkipBetaAnimation)
            {
                SkipBetaAnimation = true;
                BetaBar.Margin = new Thickness(170 * (1.0 / VisualTreeHelper.GetDpi(this).DpiScaleX), 311 * (1.0 / VisualTreeHelper.GetDpi(this).DpiScaleY), 0, 0);
                BitmapPalette? pal = null;
                var w = 0;
                var h = 0;
                if (BetaBar.Source is BitmapImage bmp)
                {
                    pal = bmp.Palette;
                    w = bmp.PixelWidth;
                    h = bmp.PixelHeight;
                    if (!(bmp.Format == PixelFormats.Bgr32 || bmp.Format == PixelFormats.Bgra32 || bmp.Format == PixelFormats.Cmyk32 || bmp.Format == PixelFormats.Pbgra32))
                    {
                        TaskDialogOptions fileErr = new()
                        {
                            Owner = System.Windows.Application.Current.MainWindow,
                            MainInstruction = Localization.Strings.ErrorGeneric,
                            Content = Localization.Strings.ErrorsSlitColorDepth,
                            CustomButtons = [Localization.Strings.DialogOK],
                            MainIcon = TaskDialogIcon.Error,
                            Title = Localization.Strings.ProgramName
                        };
                        Hide();
                        TaskDialog.Show(fileErr);
                        Close();
                        return;
                    }
                }
                if (w == 0 || h == 0)
                {
                    TaskDialogOptions fileErr = new()
                    {
                        Owner = System.Windows.Application.Current.MainWindow,
                        MainInstruction = Localization.Strings.ErrorGeneric,
                        Content = Localization.Strings.ErrorsSlitFormat,
                        CustomButtons = [Localization.Strings.DialogOK],
                        MainIcon = TaskDialogIcon.Error,
                        Title = Localization.Strings.ProgramName
                    };
                    Hide();
                    TaskDialog.Show(fileErr);
                    Close();
                    return;
                }
                pal?.Colors.Reverse();
                var stride = w * 4;
                new Thread(() =>
                {
                    while (!Terminate)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            var rawPixels = new byte[h * stride];
                            // first frame
                            if (BetaBar.Source is BitmapImage bmp)
                            {
                                try
                                {
                                    bmp.CopyPixels(rawPixels, stride, 0);
                                } catch (ObjectDisposedException)
                                {
                                    Program.LogLine("Failed to copy loading bar pixels for Windows 2000 boot screen simulator");
                                    return;
                                }
                            }
                            // all other frames
                            else if (BetaBar.Source is BitmapSource bmpS)
                            {
                                bmpS.CopyPixels(rawPixels, stride, 0);
                            }
                            for (int stp = 0; stp < FrameStep; stp++)
                            {
                                var newPixels = new byte[rawPixels.Length]; // use a separate array, so we don't alter the original pixels
                                for (int l = 0; l < h; l++) // row index
                                {
                                    for (int i = l * stride; i < l * stride + stride - 4; i++) // 4 bytes = 1 pixel
                                        newPixels[i + 4] = rawPixels[i];
                                    for (int i = 0; i < 4; i++) // 1st pixel = last pixel of the unaltered row
                                        newPixels[l * stride + i] = rawPixels[(l + 1) * stride - 4 + i];
                                }
                                rawPixels = newPixels;
                            }
                            BetaBar.Source = BitmapSource.Create(w, h, 96.0, 96.0, PixelFormats.Bgra32, pal, rawPixels, stride);
                        });
                        Thread.Sleep(32); // = 30 FPS (can be slower dep. on how good your computer is)
                    }
                }).Start();
                return;
            }
            if (SkipBetaAnimation) return;
            if (Duration < TimeSpan.FromSeconds(0)) Duration = TimeSpan.FromMilliseconds(5000);
            DoubleAnimation da = new(-(Math.Floor((638.0 - VisualTreeHelper.GetDpi(this).DpiScaleX) * (1.0 / VisualTreeHelper.GetDpi(this).DpiScaleX))), 0, new Duration(Duration));

            StackPanel[] images = [Slit];
            DoubleAnimation[] animations = [da];
            TranslateTransform[] transforms = [new TranslateTransform()];
            for (int i = 0; i < images.Length; i++)
            {
                images[i].RenderTransform = transforms[i];
                images[i].RenderTransformOrigin = new Point(0, 0);
                animations[i].RepeatBehavior = RepeatBehavior.Forever;
            }
            for (int i = 0; i < images.Length; i++)
            {
                transforms[i].BeginAnimation(TranslateTransform.XProperty, animations[i]);
            }
        }

        private void ClearDots()
        {
            var loaderParent = Beta ? BetaLoader : BottomLoader;
            var childrenCopy = new object[loaderParent.Children.Count];
            loaderParent.Children.CopyTo(childrenCopy, 0);
            foreach (var child in childrenCopy)
            {
                if (child is Rectangle rect)
                {
                    loaderParent.Children.Remove(rect);
                }
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SetDots();
            AnimateBar();
            UpdateDpi(VisualTreeHelper.GetDpi(this).DpiScaleX, VisualTreeHelper.GetDpi(this).DpiScaleY);
            if (Beta)
            {
                BottomLoader.Visibility = Visibility.Collapsed;
                Slit.Visibility = Visibility.Collapsed;
                LogoImage.Height = 480;
                BetaLoader.Visibility = Visibility.Visible;
            }
        }

        private void SetDots()
        {
            dispatcherTimer.Tick += new EventHandler((s, x) =>
            {
                DrawDot(Progress);
                Progress++;
                if (Progress == increments.Length)
                {
                    dispatcherTimer.Stop();
                    return;
                }
                dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 0, increments[Progress]);

            });

            if (increments.Length < 1) return;
            dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 0, increments[0]);

            dispatcherTimer.Start();
        }

        // draws a rectangle to the progress bar
        private void DrawDot(int increment)
        {
            if (increment > 18) { return; }
            Point startPoint;
            Rectangle rect;
            startPoint = new Point((ProgressPos.X + (9 * increment)) * (1 / VisualTreeHelper.GetDpi(this).DpiScaleX), ProgressPos.Y * (1 / VisualTreeHelper.GetDpi(this).DpiScaleY));

            rect = new Rectangle
            {
                Fill = new SolidColorBrush(progressColor),
                Stroke = null,
                Width = (increment < 18 ? 8 : 1) * (1 / VisualTreeHelper.GetDpi(this).DpiScaleX),
                Height = 8 * (1 / VisualTreeHelper.GetDpi(this).DpiScaleX)
            };
            Canvas.SetLeft(rect, startPoint.X);
            Canvas.SetTop(rect, startPoint.Y);
            if (!Beta)
            {
                BottomLoader.Children.Add(rect);
            } else
            {
                BetaLoader.Children.Add(rect);
            }
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            Terminate = true;
        }
    }
}
