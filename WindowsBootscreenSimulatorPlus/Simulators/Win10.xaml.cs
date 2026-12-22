using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using Color = System.Windows.Media.Color;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Win10.xaml
    /// </summary>
    public partial class Win10 : Window
    {
        internal bool Win11Mode { get; set; }
        internal int InitialDelay { get; set; }
        internal Color Grad1 { get; init; }
        internal Color Grad2 { get; init; }
        internal Color LogoColor { get; init; }
        internal bool ModernLoader { get; init; }
        public required int LogoSize { get; init;}
        public int DotSize { get; init; }
        public int WinLogoSize { get; init; }
        public int LineThickness { get; init; }
        public required bool CustGraphic { get; set; }
        public int LogoOffset { get; init; }
        public int SpinnerOffset { get; init; }
        public required bool DeveloperPreview { get; init; }
        public bool FadeOut { get; init; }
        public required int FrameDelay { get; init; }
        private bool Terminate { get; set; }
        
        public TimeSpan Duration
        {
            get { return (TimeSpan)GetValue(DurationProperty); }
            set { SetValue(DurationProperty, value); }
        }
        public static readonly DependencyProperty DurationProperty =
         DependencyProperty.Register("Duration", typeof(TimeSpan),
         typeof(Win10), new PropertyMetadata(TimeSpan.FromSeconds(1)));

        public Win10()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            BottomText.Foreground = this.Foreground;
            MeiryoLoader.Foreground = this.Foreground;
            WpLoader.Foreground = this.Foreground;
            SquareLogo.Visibility = (Win11Mode && !CustGraphic) ? Visibility.Visible : Visibility.Collapsed;
            TiltLogo.Visibility = (!Win11Mode && !CustGraphic) ? Visibility.Visible : Visibility.Collapsed;
            BootGraphicData.Visibility = CustGraphic ? Visibility.Visible : Visibility.Collapsed;
            LogoBox.Margin = new Thickness(0, LogoOffset, 0, 0);
            MeiryoLoader.Margin = new Thickness(0, 0, 0, SpinnerOffset);
            WpLoader.Margin = new Thickness(0, 0, 0, SpinnerOffset);
            RootGrid.Background = Background;
            if (CustGraphic)
            {
                CrossRect1.Visibility = Visibility.Hidden;
                CrossRect2.Visibility = Visibility.Hidden;
            }
            if (DotSize >= 0)
            {
                for (int i = 1; i <= (DeveloperPreview ? 6 : 5); i++)
                {
                    if (FindName($"Dot{i}Ellipse") is Ellipse ellipse)
                    {
                        ellipse.Width = DotSize * 0.5;
                        ellipse.Height = DotSize * 0.5;
                    }
                }
            }
            if (!Win11Mode)
            {
                TiltRect.Fill = new SolidColorBrush(LogoColor);
                if (Background is SolidColorBrush sb)
                {
                    CrossRect1.Fill = new SolidColorBrush(sb.Color);
                    CrossRect2.Fill = new SolidColorBrush(sb.Color);
                }
                //CrossRect1.Margin = new Thickness(CrossRect1.Margin.Left - 20, CrossRect1.Margin.Top, CrossRect1.Margin.Right, CrossRect1.Margin.Bottom);
            } else
            {
                var grad = new LinearGradientBrush();
                grad.GradientStops.Add(new GradientStop() { Color = Grad1, Offset = 0 });
                grad.GradientStops.Add(new GradientStop() { Color = Grad2, Offset = 1 });
                SquareLogo.Fill = grad;
                CrossRect1.Margin = new Thickness(CrossRect1.Margin.Left + 8, CrossRect1.Margin.Top, CrossRect1.Margin.Right, CrossRect1.Margin.Bottom);
                CrossRect2.Margin = new Thickness(CrossRect2.Margin.Left, CrossRect2.Margin.Top - 4, CrossRect2.Margin.Right, CrossRect2.Margin.Bottom);
            }
            if (MeiryoLoader.IsVisible) {
                Task.Delay(InitialDelay).ContinueWith(_ =>
                {
                    new Thread(() =>
                    {
                        while (!Terminate)
                        {
                            for (int ucp = ModernLoader ? 0xE100 : 0xE052; ucp < (ModernLoader ? 0xE176 : 0xE0CB); ucp++) // display characters from U+E052 to U+E0CB
                            {
                                try
                                {
                                    Dispatcher.Invoke(() => MeiryoLoader.Text = char.ConvertFromUtf32(ucp));
                                    Thread.Sleep(FrameDelay);
                                } catch (TaskCanceledException)
                                {
                                    Program.LogLine("Failed to decode character for Meiryo loader");
                                    return;
                                }
                            }
                        }
                    }).Start();
                });
            }
            if (WpLoader.IsVisible)
            {
                Task.Delay(InitialDelay).ContinueWith(_ =>
                {
                    new Thread(() =>
                    {
                        while (!Terminate)
                        {
                            for (int ucp = 0xE052; ucp < 0xE0B7; ucp++) // display characters from U+E052 to U+E0CB
                            {
                                try
                                {
                                    Dispatcher.Invoke(() => WpLoader.Text = char.ConvertFromUtf32(ucp));
                                    Thread.Sleep(FrameDelay);
                                } catch (TaskCanceledException)
                                {
                                    Program.LogLine("Failed to decode character for WP loader");
                                    return;
                                }
                        }
                        }
                    }).Start();
                });
            }
            if (LogoSize <= 0) return;
            MeiryoLoader.FontSize = LogoSize;
            WpLoader.FontSize = LogoSize;
            LogoBox.Width = WinLogoSize;
            LogoBox.Height = WinLogoSize;
            CrossRect1.Width = LineThickness;
            CrossRect2.Height = LineThickness;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Terminate = true;
            if (!FadeOut) return;
            // fade out on close
            if (RootGrid.Opacity != 1.0)
            {
                e.Cancel = false;
                return;
            }
            e.Cancel = true;
            new Thread(() =>
            {
                for (int i = 0; i < 25; i++)
                {
                    Dispatcher.Invoke(() => RootGrid.Opacity -= 0.128);
                    Thread.Sleep(FrameDelay);
                }
                Dispatcher.Invoke(Close); // this is fine, because we do an opacity check at the beginning
            }).Start();
        }

    }
}
