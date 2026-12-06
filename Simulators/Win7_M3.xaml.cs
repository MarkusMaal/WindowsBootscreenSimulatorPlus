using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for Win7_M3.xaml
    /// </summary>
    public partial class Win7_M3 : Window
    {
        public required byte[] Graphic { get; init; }
        public required int Delay { get; set; }
        private bool terminate = false;
        public Win7_M3()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var delay = Delay;
            var ms = new MemoryStream(Graphic);
            var animationBitmap = new BitmapImage();
            CroppedBitmap?[] frames = new CroppedBitmap?[120];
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
                            return;
                        }
                        for (int i = 0; i < 120; i++)
                        {
                            try
                            {
                                frames[i] = new(animationBitmap, new Int32Rect(0, 34 * i, 225, 34));
                            }
                            catch (ArgumentException)
                            {
                                continue;
                            }
                        }
                    });
                }
                int i;

                // loop
                while (!terminate)
                {
                    // beginning
                    for (i = 0; i < 120; i++)
                    {
                        if (terminate) break;
                        Thread.Sleep(delay);
                        Dispatcher.Invoke(() =>
                        {
                            ProgressBarImg.Source = frames[i];
                        });
                    }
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
            }).Start();
        }
    }
}
