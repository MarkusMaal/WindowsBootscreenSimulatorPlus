using System;
using System.Collections.Generic;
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
    /// Interaction logic for Win7_M2.xaml
    /// </summary>
    public partial class Win7_M2 : Window
    {
        public required int Delay { get; init; }

        public Win7_M2()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            new Thread(() =>
            {
                while (true)
                {
                    for (int i = 0; i < 609; i += 29)
                    {
                        Dispatcher.Invoke(() =>
                        {
                            ProgressBarImg.RenderTransform = new TranslateTransform(0, 638 - i);
                            ProgressBarImg.Clip = new RectangleGeometry(new Rect(0, i, 1024, 29));
                        });
                        Thread.Sleep(Delay);
                    }
                    var vis = false;
                    Dispatcher.Invoke(() => vis = IsVisible);
                    if (!vis) break;
                }
            }).Start();
        }
    }
}
