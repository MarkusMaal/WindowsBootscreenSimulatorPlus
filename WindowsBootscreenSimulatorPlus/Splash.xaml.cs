using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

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
            var bmp = new BitmapImage();
            bmp.BeginInit();
            bmp.StreamSource = new MemoryStream(Localization.Images.splash_test);
            bmp.EndInit();
            SplashImg.Source = bmp;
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
                    for (int i = 0; i < 5; i++)
                    {
                        Thread.Sleep(32);
                        Dispatcher.Invoke(() => {
                            Opacity -= 0.2;
                            RootGrid.Background = new SolidColorBrush(Colors.Black)
                            {
                                Opacity = 0.6 - i * 0.12
                            };
                            SplashImg.Margin = new Thickness(-i * 2.4);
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
