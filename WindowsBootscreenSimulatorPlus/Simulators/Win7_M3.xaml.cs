using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WindowsBootscreenSimulatorPlus.Fragments;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for Win7_M3.xaml
    /// </summary>
    public partial class Win7_M3 : Window
    {
        public required byte[]? Graphic { get; set; }
        public required int Delay { get; set; }
        public required bool EarlyBuild { get; init; }
        public required int FrameWidth { get; init; }
        public required int FrameHeight { get; init; }
        public required int FrameCount { get; init; }
        public required int InitialDelay { get; init; }
        public required int Loop { get; init; }
        public required int LoopEnd { get; init; }
        public required bool FadeIn { get; init; }
        private bool terminate = false;
        public Win7_M3()
        {
            InitializeComponent();
        }

        private void AnimateBuild6730()
        {
            Graphic ??= [];
            StartupText.Visibility = Visibility.Hidden;
            CopyrightText.Visibility = Visibility.Hidden;
            ProgressBarImg.Visibility = Visibility.Hidden;
            StartupText2.Visibility = Visibility.Visible;
            Throbber.Visibility = Visibility.Visible;

            var ms = new MemoryStream(Graphic);
            var animationBitmap = new BitmapImage();
            try
            {
                animationBitmap.BeginInit();
                animationBitmap.CacheOption = BitmapCacheOption.OnLoad;
                animationBitmap.StreamSource = ms;
                animationBitmap.EndInit();
                Throbber.Source = animationBitmap;
                var totalWidth = animationBitmap.PixelWidth;
                new Thread(() =>
                {
                    var localWidth = totalWidth;
                    while (!terminate)
                    {
                        for (int x = 0; x < totalWidth; x += 16)
                        {
                            Dispatcher.Invoke(() =>
                            {
                                Throbber.Clip = new RectangleGeometry(new Rect(x, 0, 16, 16));
                                Throbber.RenderTransform = new TranslateTransform(-x, 0);
                            });
                            Thread.Sleep(Delay);
                        }
                    }
                }).Start();
            } catch (NotSupportedException)
            {
                Program.LogLine("Failed to decode animation graphic for Windows 7 Beta M3 simulator (build 6730 subroutine)");
                TemplatesView.ShowError(this, new FormatException(Localization.Strings.ErrorsImageFormat), TaskDialogInterop.TaskDialogIcon.Warning);
            }
}

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Graphic ??= [];
            var delay = Delay;
            if (EarlyBuild)
            {
                AnimateBuild6730();
                return;
            }
            ProgressBarImg.Clip = new RectangleGeometry(new Rect(0, 0, FrameWidth, FrameHeight));
            var ms = new MemoryStream(Graphic);
            var animationBitmap = new BitmapImage();
            CroppedBitmap?[] frames = new CroppedBitmap?[FrameCount]; // 120

            var animThread = new Thread(() =>
            {
                if (!terminate)
                {
                    Dispatcher.Invoke(() =>
                    {
                        try
                        {
                            animationBitmap.BeginInit();
                            animationBitmap.CacheOption = BitmapCacheOption.OnLoad;
                            animationBitmap.StreamSource = ms;
                            animationBitmap.EndInit();
                        }
                        catch (NotSupportedException)
                        {
                            Program.LogLine("Failed to decode animation graphic for Windows 7 Beta M3 simulator");
                            return;
                        }
                        for (int i = 0; i < FrameCount; i++)
                        {
                            try
                            {
                                frames[i] = new(animationBitmap, new Int32Rect(0, FrameHeight * i, FrameWidth, FrameHeight)); // 34x225
                            }
                            catch (ArgumentException)
                            {
                                Program.LogLine("Failed to decode animation frame for Windows 7 Beta M3 simulator");
                                continue;
                            }
                        }
                    });
                }
                int i;

                var startFrame = Loop;
                var opacity = FadeIn ? 0.0 : 1.0;
                if (frames.Length > 0)
                {
                    Dispatcher.Invoke(() =>
                    {
                        ProgressBarImg.Source = frames[0];
                    });
                }
                if (FadeIn)
                {
                    while (opacity < 1.0)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            ProgressBarImg.Opacity = opacity;
                        });
                        opacity += 0.1;
                        Thread.Sleep(delay);
                    }
                }
                // loop
                while (!terminate)
                {
                    // beginning
                    for (i = startFrame; i < Math.Min(LoopEnd, FrameCount); i++)
                    {
                        if (terminate) break;
                        Thread.Sleep(delay);
                        Dispatcher.Invoke(() =>
                        {
                            ProgressBarImg.Source = frames[i];
                        });
                    }
                    Thread.Sleep(delay);
                    Dispatcher.Invoke(() =>
                    {
                        ProgressBarImg.Source = frames[0];
                    });
                    startFrame = Loop;
                }

                if (!terminate)
                {
                    Dispatcher.Invoke(() =>
                    {
                        animationBitmap = null;
                        for (int i = 0; i < 104; i++)
                        {
                            frames[i] = null;
                        }
                    });
                }
                ms.Close();
                GC.Collect();
            });
            Task.Delay(InitialDelay).ContinueWith(_ => animThread.Start());
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            terminate = true;
        }
    }
}
