using System.Windows;
using System.Windows.Media;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Splash.xaml
    /// </summary>
    public partial class Splash : Window
    {
        private bool closing = false;
        public Splash()
        {
            InitializeComponent();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!closing)
            {
                e.Cancel = true;
                closing = true;
            }
            Cursor = System.Windows.Input.Cursors.Arrow;
            new Thread(() =>
            {
                try
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Thread.Sleep(16);
                        Dispatcher.Invoke(() => {
                            Opacity -= 0.1;
                            RootGrid.Background = new SolidColorBrush(Colors.Black)
                            {
                                Opacity = 0.6 - i * 0.06
                            };
                            SplashImg.Margin = new Thickness(i * 0.6);
                            //SplashImg.RenderTransform = new RotateTransform(i * 0.125, 256, 74);
                        });
                    }
                    e.Cancel = false;
                    Dispatcher.Invoke(Close);
                } catch (TaskCanceledException)
                {
                    return;
                }
            }).Start();
        }
    }
}
