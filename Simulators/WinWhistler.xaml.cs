using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Color = System.Windows.Media.Color;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for WinWhistler.xaml
    /// </summary>
    public partial class WinWhistler : Window
    {
        public required Color[] Colors { get; init; }
        private byte[] Opacity { get; set; }
        public required bool FadeIn { get; init; }
        public required int FadeInFrameDelay { get; init; } 
        public required int FadeOutFrameDelay { get; init; }
        public required int SegmentDelay { get; set; }
        public required bool FadeOut { get; set; }
        public required int SegmentOffset { get; set; }
        private bool ClosingSim = false;
        public WinWhistler()
        {
            InitializeComponent();
        }

        private void DisplayGradient()
        {
            Dispatcher.Invoke(() =>
            {
                for (var i = 0; i < Colors.Length; i++)
                {
                    Colors[i] = Color.FromArgb(Opacity[i], Colors[i].R, Colors[i].G, Colors[i].B);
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
                ColorBars.Stroke = gb;
            });
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Random r = new();
            var allBlack = true;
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
            Opacity = new byte[Colors.Length];
            for (var i = 0; i < Colors.Length; i++)
            {
                Opacity[i] = 0;
            }
            DisplayGradient();



            new Thread(() =>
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
                } else
                {
                    Dispatcher.Invoke(() => RootGrid.Opacity = 1.0);
                }
                while (!ClosingSim)
                {
                    byte INC = 100;
                    for (int s = 0; s < 4; s++)
                    {
                        for (byte i = 0; i < 255 - (255 % INC); i += INC)
                        {
                            Opacity[s] = i;
                            Thread.Sleep(SegmentDelay);
                            DisplayGradient();
                        }
                        Opacity[s] = 255;
                        Thread.Sleep(SegmentDelay);
                        DisplayGradient();
                    }

                    INC = 50;
                    for (int s = 0; s < 4; s++)
                    {
                        new Thread(() =>
                        {
                            var localS = s;
                            if (localS > Opacity.Length - 1 || localS < 0) return;
                            for (byte i = (byte)(255 - (255 % INC)); i > 0; i -= INC)
                            {
                                Opacity[localS] = i;
                                Thread.Sleep(SegmentDelay);
                                DisplayGradient();
                            }
                            Opacity[localS] = 0;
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
            }).Start();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            e.Cancel = FadeOut;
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
