using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Color = System.Windows.Media.Color;
using Point = System.Windows.Point;
using Rectangle = System.Windows.Shapes.Rectangle;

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

        private DispatcherTimer dispatcherTimer = new();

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
            var childrenCopy = new object[BottomLoader.Children.Count];
            BottomLoader.Children.CopyTo(childrenCopy, 0);
            foreach (var child in childrenCopy)
            {
                if (child is Rectangle rect)
                {
                    BottomLoader.Children.Remove(rect);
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
    }
}
