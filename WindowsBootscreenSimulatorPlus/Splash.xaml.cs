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
                            RootGrid.RenderTransform = new ScaleTransform(1 + i * 0.025, 1 + i * 0.025)
                            {
                                CenterX = RootGrid.Width / 2,
                                CenterY = RootGrid.Height / 2
                            };
                        });
                    }
                    e.Cancel = false;
                    Dispatcher.Invoke(Close);
                } catch (TaskCanceledException)
                {
                    Program.LogLine("Splash screen was closed prematurely");
                    return;
                }
            }).Start();
        }
    }
}
