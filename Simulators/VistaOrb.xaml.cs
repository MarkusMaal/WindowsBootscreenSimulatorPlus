using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for VistaOrb.xaml
    /// </summary>
    public partial class VistaOrb : Window
    {
        public required bool PlaySound { get; set; }
        public required bool AutoClose { get; set; }
        public required MemoryStream Orb1Source { get; set; }
        public required MemoryStream Orb2Source { get; set; }
        public required MemoryStream Orb3Source { get; set; }
        public required MemoryStream Orb4Source { get; set; }
        private MediaPlayer? mp;
        private string? tmpFile;
        public VistaOrb()
        {
            InitializeComponent();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (File.Exists(tmpFile)) File.Delete(tmpFile);
            Orb1Source.Close();
            Orb2Source.Close();
            Orb3Source.Close();
            Orb4Source.Close();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Orb1Source.Length == 0 || Orb2Source.Length == 0 || Orb3Source.Length == 0 || Orb4Source.Length == 0) return;
            BitmapImage bmp = new();

            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.StreamSource = Orb1Source;
            bmp.EndInit();
            Orb1.Source = bmp;

            bmp = new();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.StreamSource = Orb2Source;
            bmp.EndInit();
            Orb2.Source = bmp;

            bmp = new();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.StreamSource = Orb3Source;
            bmp.EndInit();
            Orb3.Source = bmp;

            bmp = new();
            bmp.BeginInit();
            bmp.CacheOption = BitmapCacheOption.OnLoad;
            bmp.StreamSource = Orb4Source;
            bmp.EndInit();
            Orb4.Source = bmp;
            Orb1.Opacity = 0;
            Orb2.Opacity = 0;
            Orb3.Opacity = 0;
            Orb4.Opacity = 0;
            Orb5.Opacity = 0;

            if (PlaySound)
            {
                new Thread(() =>
                {
                    mp = new();
                    tmpFile = System.IO.Path.ChangeExtension(System.IO.Path.GetTempFileName(), ".wav");
                    using var str = File.OpenWrite(tmpFile);
                    var buff = new byte[Properties.Resources.vistart.Length];
                    Properties.Resources.vistart.ReadExactly(buff);
                    str.Write(buff);
                    str.Close();
                    mp.Open(new Uri(tmpFile));
                    mp.MediaEnded += (_, _) =>
                    {
                        if (File.Exists(tmpFile)) File.Delete(tmpFile);
                    };
                    mp.Play();
                }).Start();
            }
            new Thread(async () =>
            {
                Thread.Sleep(100);
                FadeInImage(1, 100, 0, 1);
                Thread.Sleep(700);
                FadeInImage(2, 200, 0, 0.5);
                FadeInImage(2, 600, 0.5, 1);
                FadeInImage(3, 350, 0, 1);
                FadeInImage(4, 600, 0, 1);
                FadeInImage(5, 500, 0, 1);
            }).Start();
            if (AutoClose)
            {
                new Thread(() =>
                {
                    Thread.Sleep(5000);
                    Dispatcher.Invoke(() =>
                    {
                        Close();
                    });
                }).Start();
            }
        }


        private void FadeInImage(int imageId, int duration, double startOpacity, double endOpacity)
        {
            Dispatcher.Invoke(() =>
            {
                var fadeIn = new DoubleAnimation(startOpacity, endOpacity, TimeSpan.FromMilliseconds(duration))
                {
                    AccelerationRatio = 0.0,
                    DecelerationRatio = 0.0
                };
                if (FindName($"Orb{imageId}") is Image img)
                    img.BeginAnimation(OpacityProperty, fadeIn);
                else if (FindName($"Orb{imageId}") is Rectangle rect)
                    rect.BeginAnimation(OpacityProperty, fadeIn);
            });
            Thread.Sleep(duration);
        }

        private void Window_MouseRightButtonUp(object sender, MouseButtonEventArgs e) => WbssCommon.ResetWindow(this, new Size(1024, 768));
        public void Window_KeyDown(object sender, KeyEventArgs e) => WbssCommon.CheckKey(this, e);
        private void Window_MouseDoubleClick(object sender, MouseButtonEventArgs e) => WbssCommon.MouseDoubleClick(this);
    }
}
