using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Win98.xaml
    /// </summary>
    public partial class Win98 : Window
    {
        public required int FrameStep { get; init; }
        public required int FrameDelay { get; init; }
        internal bool Win95Mode { get; set; }
        private bool Terminate { get; set; } = false;

        public Win98()
        {
            InitializeComponent();
        }

        private void AnimateBar()
        {
            var shift = Win95Mode ? 0 : -618;
            new Thread(() =>
            {
                while (!Terminate)
                {
                    Dispatcher.Invoke(() =>
                    {
                        Slit1.RenderTransform = new TranslateTransform(shift, 0);
                        Slit2.RenderTransform = new TranslateTransform(shift, 0);
                        shift += Win95Mode ? -FrameStep : FrameStep;
                        if (shift > 0 && !Win95Mode) shift = -618;
                        if (shift < -618 && Win95Mode) shift = 0;
                    });
                    Thread.Sleep(FrameDelay);
                }
            }).Start();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            AnimateBar();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Terminate = true;
        }
    }
}
