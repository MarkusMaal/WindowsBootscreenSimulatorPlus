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

        public WinVista()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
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
                while (true)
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
    }
}
