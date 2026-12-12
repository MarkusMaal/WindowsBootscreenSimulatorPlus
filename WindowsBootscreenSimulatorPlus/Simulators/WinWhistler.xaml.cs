using System.Windows;
using System.Windows.Media;
using Color = System.Windows.Media.Color;
using Rectangle = System.Windows.Shapes.Rectangle;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for WinWhistler.xaml
    /// </summary>
    public partial class WinWhistler : Window
    {
        public required Color[] Colors { get; init; }
        private byte[]? OpacityArr { get; set; }
        public required bool FadeIn { get; init; }
        public required int FadeInFrameDelay { get; init; } 
        public required int FadeOutFrameDelay { get; init; }
        public required int SegmentDelay { get; set; }
        public required bool FadeOut { get; set; }
        public required int SegmentOffset { get; set; }
        public required bool AltMode { get; init; }
        public required bool Beta1Mode { get; init; }
        public required bool Build2474Mode { get; init; }
        private bool Terminate { get; set; } = false;
        private bool ClosingSim = false;
        public WinWhistler()
        {
            InitializeComponent();
        }

        private void DisplayGradient()
        {
            try
            {
                Dispatcher.Invoke(() =>
                {
                    for (var i = 0; i < Colors.Length; i++)
                    {
                        Colors[i] = Color.FromArgb(OpacityArr?[i] ?? 0, Colors[i].R, Colors[i].G, Colors[i].B);
                    }
                    var gb = new LinearGradientBrush();

                    gb.GradientStops.Add(new GradientStop(Colors[0], 0.0));
                    gb.GradientStops.Add(new GradientStop(Colors[0], 0.25));
                    gb.GradientStops.Add(new GradientStop(Colors[1], 0.25));
                    gb.GradientStops.Add(new GradientStop(Colors[1], 0.5));
                    gb.GradientStops.Add(new GradientStop(Colors[2], 0.5));
                    gb.GradientStops.Add(new GradientStop(Colors[2], 0.75));
                    gb.GradientStops.Add(new GradientStop(Colors[3], 0.75));
                    gb.GradientStops.Add(new GradientStop(Colors[3], 1.0));
                    for (int i = 0; i < 4; i++)
                    {
                        if (FindName($"Segment{i + 1}") is not Rectangle r) continue;
                        r.Fill = new SolidColorBrush(Colors[i]);
                    }
                    ColorBars.Stroke = gb;
                });
            } catch (TaskCanceledException)
            {
                return;
            }
        }

        private void Beta2474Fader()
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
            else
            {
                Dispatcher.Invoke(() => RootGrid.Opacity = 1.0);
            }
            while (!Terminate)
            {
                var mod = 0.125;
                var sub = true;
                for (int j = 0; j < 2; j++)
                {
                    for (int i = 0; i < (int)(1.0 / mod); i++)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            FadeRect.Opacity += mod * (sub ? -1 : 1);
                        });
                        Thread.Sleep(SegmentDelay);
                    }
                    sub = false;
                }
            }
        }

        private void Beta1Bar()
        {
            while (!Terminate)
            {
                for (int x = 0; x < 503; x += 20)
                {
                    try
                    {
                        Thread.Sleep(SegmentDelay);
                        Dispatcher.Invoke(() =>
                        {
                            HighlightImage.RenderTransform = new TranslateTransform(x, 0);
                        });
                    } catch (TaskCanceledException)
                    {
                        return;
                    }
                }
            }
        }

        private void Beta2Segments(bool allBlack, Random r)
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
            else
            {
                Dispatcher.Invoke(() => RootGrid.Opacity = 1.0);
            }
            if (OpacityArr == null) return;
            while (!ClosingSim && !Terminate)
            {
                byte INC = 100;
                for (int s = 0; s < 4; s++)
                {
                    for (byte i = 0; i < 255 - (255 % INC); i += INC)
                    {
                        OpacityArr[s] = i;
                        Thread.Sleep(SegmentDelay);
                        DisplayGradient();
                    }
                    OpacityArr[s] = 255;
                    Thread.Sleep(SegmentDelay);
                    DisplayGradient();
                }

                INC = 50;
                for (int s = 0; s < 4; s++)
                {
                    new Thread(() =>
                    {
                        var localS = s;
                        if (localS > OpacityArr.Length - 1 || localS < 0) return;
                        for (byte i = (byte)(255 - (255 % INC)); i > 0; i -= INC)
                        {
                            OpacityArr[localS] = i;
                            Thread.Sleep(SegmentDelay);
                            DisplayGradient();
                        }
                        OpacityArr[localS] = 0;
                        Thread.Sleep(SegmentDelay);
                        DisplayGradient();
                    }).Start();
                    Thread.Sleep(SegmentOffset);
                }
                Thread.Sleep((5 * SegmentDelay));
                if (allBlack)
                {
                    for (int c = 0; c < Colors.Length; c++)
                    {
                        Colors[c] = new Color()
                        {
                            R = (byte)r.Next(0, 255),
                            G = (byte)r.Next(0, 255),
                            B = (byte)r.Next(0, 255),
                            A = 0,
                        };
                    }
                }
                if (ClosingSim) break;
            }
            if (ClosingSim) ClosingSim = false;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Random r = new();
            var allBlack = true;
            if (AltMode || Beta1Mode || Build2474Mode)
            {
                ColorBars.Visibility = Visibility.Hidden;
                GraphicEdge1.Visibility = Visibility.Hidden;
                GraphicEdge2.Visibility = Visibility.Hidden;
                GraphicEdge3.Visibility = Visibility.Hidden;
                GraphicEdge4.Visibility = Visibility.Hidden;
                if (AltMode)
                {
                    SeparatedColorBars.Visibility = Visibility.Visible;
                }
            }
            if (Build2474Mode)
            {
                FadeRect.Visibility = Visibility.Visible;
                FadeRect.Opacity = 1.0;
                new Thread(Beta2474Fader).Start();
                return;
            }
            if (Beta1Mode)
            {
                RootGrid.Opacity = 1.0;
                new Thread(Beta1Bar).Start();
                return;
            }
            foreach (var c in Colors)
            {
                if (c.R + c.G + c.B != 0) allBlack = false;
            }
            if (System.Windows.Application.Current is App app)
            {
                if (!app.UserPreferences.Bools["Enable easter eggs"])
                {
                    allBlack = false;
                }
                else if (SegmentDelay == -1 && SegmentOffset == -1) { 
                    SegmentDelay = 100;
                    SegmentOffset = 150;
                    ColorBars.Margin = new Thickness(0, 100, 0, 0);
                }
            }
            OpacityArr = new byte[Colors.Length];
            for (var i = 0; i < Colors.Length; i++)
            {
                OpacityArr[i] = 0;
            }
            DisplayGradient();
            new Thread(() => Beta2Segments(allBlack, r)).Start();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Terminate = true;
            e.Cancel = FadeOut;
            SeparatedColorBars.Visibility = Visibility.Hidden;
            new Thread(() =>
            {
                if (!FadeOut) return;
                while (ClosingSim) Thread.Sleep(SegmentDelay);
                Dispatcher.Invoke(() => ColorBars.Visibility = Visibility.Collapsed);
                FadeOut = false;
                var levels = 16.0;
                for (int i = 0; i < (int)levels; i++)
                {
                    Dispatcher.Invoke(() => GraphicImage.Opacity -= 1.0 / levels);
                    Thread.Sleep(FadeOutFrameDelay);
                }
                Thread.Sleep(5 * FadeOutFrameDelay);
                e.Cancel = false;
                Dispatcher.Invoke(Close);
            }).Start();
        }
    }
}
