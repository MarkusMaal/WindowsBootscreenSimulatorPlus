using System.Windows;
using System.Windows.Media;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for Win7_M2.xaml
    /// </summary>
    public partial class Win7_M2 : Window
    {
        public required int Delay { get; init; }
        private bool Terminate { get; set; } = false;

        public Win7_M2()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            new Thread(() =>
            {
                try
                {
                    while (!Terminate)
                    {
                        for (int i = 0; i < 609; i += 29)
                        {
                            Dispatcher.Invoke(() =>
                            {
                                ProgressBarImg.RenderTransform = new TranslateTransform(0, 640 - i);
                                ProgressBarImg.Clip = new RectangleGeometry(new Rect(0, i + 1, 1024, 27));
                            });
                            Thread.Sleep(Delay);
                        }
                        var vis = false;
                        Dispatcher.Invoke(() => vis = IsVisible);
                        if (!vis) break;
                    }
                } catch (TaskCanceledException)
                {
                    Program.LogLine("Windows 7 Beta M2 simulation task was cancelled!");
                }
            }).Start();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Terminate = true;
        }
    }
}
