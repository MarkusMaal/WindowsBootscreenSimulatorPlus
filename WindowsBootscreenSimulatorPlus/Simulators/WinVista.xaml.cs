using System.Windows;
using System.Windows.Media;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for WinVista.xaml
    /// </summary>
    public partial class WinVista : Window
    {
        public required bool ShowBottomText { get; init; }
        public required bool Hibernation { get; init; }
        private bool Terminate { get; set; } = false;

        public WinVista()
        {
            InitializeComponent();
            DpiChanged += (_, e) =>
            {
                if (!IsLoaded) return;
                BarR.RenderTransform = new TranslateTransform(0, -101 + (e.NewDpi.DpiScaleY - 1) * 0.5);
            };
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            BarR.RenderTransform = new TranslateTransform(0, -101 + (VisualTreeHelper.GetDpi(this).DpiScaleY - 1) * 0.5);
            if (ShowBottomText)
            {
                new Thread(() =>
                {
                    if (!Hibernation) Thread.Sleep(5000);
                    Dispatcher.Invoke(() =>
                    {
                        BottomText.Visibility = Visibility.Visible;
                    });
                }).Start();
            }
            if (!Hibernation) return;
            new Thread(() =>
            {
                while (!Terminate)
                {
                    for (int i = -170; i < 170; i+=30)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            Glow.RenderTransform = new TranslateTransform(i, 0);
                            //Glow.Clip = new RectangleGeometry(new Rect(-i,0,160,16));
                        });
                        Thread.Sleep(128);
                    }
                }
            }).Start();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Terminate = true;
        }
    }
}
