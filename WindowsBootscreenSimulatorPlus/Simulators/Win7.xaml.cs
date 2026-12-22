using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Win7.xaml
    /// </summary>
    public partial class Win7 : Window
    {
        public required byte[]? Graphic { get; init; }
        public required int LoopFrame { get; init; }
        public required int FrameDelay { get; init; }
        public required bool InitialDelay { get; init; }
        public required int InitialDelayMs { get; init; }
        public required int FrameWidth { get; init; }
        public required int FrameHeight { get; init; }
        public required int FrameCount { get; init; }
        bool terminate = false;
        public Win7()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var loopPoint = LoopFrame;
            var delay = FrameDelay;
            var ms = new MemoryStream(Graphic ?? []);
            var animationBitmap = new BitmapImage();
            CroppedBitmap?[] frames = new CroppedBitmap?[FrameCount]; // 105
            Task.Delay(InitialDelay ? InitialDelayMs : 0).ContinueWith(_ =>
            {
                new Thread(() =>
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
                                Program.LogLine("Failed to decode animation graphic for Windows 7 simulator");
                                return;
                            }
                            for (int i = 0; i < FrameCount; i++)
                            {
                                try
                                {
                                    frames[i] = new(animationBitmap, new Int32Rect(0, FrameHeight * i, FrameWidth, FrameHeight)); // 200x200
                                }
                                catch (ArgumentException)
                                {
                                    Program.LogLine("Failed to frame in animation graphic for Windows 7 simulator");
                                    continue;
                                }
                            }
                        });
                    }
                    int i;
                    try
                    {
                        // beginning
                        for (i = 0; i < Math.Min(loopPoint, FrameCount); i++)
                        {
                            if (terminate) break;
                            Thread.Sleep(delay);
                            Dispatcher.Invoke(() =>
                            {
                                GlowFunAnimation.Source = frames[i];
                            });
                        }
                        // loop
                        while (!terminate)
                        {
                            Thread.Sleep(delay);
                            Dispatcher.Invoke(() =>
                            {
                                if (i < 0) return;
                                if (i >= frames.Length) return;
                                GlowFunAnimation.Source = frames[i];
                            });
                            i++;
                            if (i > 104) i = loopPoint;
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
                    } catch (TaskCanceledException)
                    {
                        Program.LogLine("Cancelled Windows 7 simulator task");
                        return;
                    }
                    //GC.Collect();
                }).Start();
            });
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            terminate = true;
        }
    }
}
