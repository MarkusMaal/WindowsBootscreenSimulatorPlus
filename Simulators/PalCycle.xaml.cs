using MaterialDesignThemes.Wpf.Converters;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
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
using Color = System.Windows.Media.Color;

namespace WindowsBootscreenSimulatorPlus.Simulators
{
    /// <summary>
    /// Interaction logic for PalCycle.xaml
    /// </summary>
    public partial class PalCycle : Window
    {
        public byte[] GraphicData { get; set; }
        public int Delay { get; set; }
        private BitmapPalette Palette { get; set; }
        private int ImportantColors;
        private BitmapSource bmps { get; set; }
        public required bool Chicago { get; init; }

        public PalCycle()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            MemoryStream ms = new(GraphicData);
            BitmapImage bmp = new();
            bmp.BeginInit();
            bmp.StreamSource = ms;
            bmp.EndInit();
            Palette = bmp.Palette;
            ImportantColors = BitConverter.ToInt32([.. GraphicData.Skip(0x32).Take(4)]);
            if (Palette == null || Palette.Colors.Count < 256)
            {
                CycleBitmap.Source = bmp;
                return;
            }
            var pixelOffset = BitConverter.ToInt32([.. GraphicData.Skip(0xA).Take(4)]);
            var pixels = GraphicData.Skip(pixelOffset).Take(GraphicData.Length - pixelOffset);
            var reverse = false;
            if (ImportantColors > 256)
            {
                reverse = true;
                ImportantColors -= 256;
            }
            var cycleSize = 256 - ImportantColors;
            var rev = false;
            ms.Close();
            Random r = new Random();
            new Thread(() =>
            {
                var j = 0;
                while (true)
                {
                    
                    var lastColors = Palette.Colors.Skip(ImportantColors).Take(256 - ImportantColors).ToArray();
                    
                    List<Color> colorArray = [];
                    colorArray.AddRange(Palette.Colors);
                    if (lastColors.Length > 0)
                    {
                        if (rev)
                        {
                            for (int i = 0; i < lastColors.Length - 1; i++)
                            {
                                colorArray[ImportantColors + (i + 1)] = lastColors[i];
                            }
                            colorArray[ImportantColors] = lastColors[^1];
                        }
                        else
                        {
                            for (int i = 1; i < lastColors.Length; i++)
                            {
                                colorArray[ImportantColors + (i - 1)] = lastColors[i];
                            }
                            colorArray[^1] = lastColors[0];
                        }
                    }
                    Palette = new BitmapPalette(colorArray);
                    var tempPal = colorArray;
                    if (Chicago)
                    {
                        for (int i = ImportantColors; i < colorArray.Count; i++)
                        {
                            if (tempPal[i].R == 255 && tempPal[i].B == 255)
                            {
                                tempPal[i] = Color.FromRgb((byte)r.Next(0, 255), (byte)r.Next(0, 255), (byte)r.Next(0, 255));
                            }
                        }
                    }
                    var p2 = new BitmapPalette(tempPal);
                    Dispatcher.Invoke(() =>
                    {
                        bmps = BitmapSource.Create((int)bmp.PixelWidth, (int)bmp.PixelHeight, 1.0, 1.0, PixelFormats.Indexed8, p2, pixels.Reverse().ToArray(), (int)bmp.PixelWidth);
                        CycleBitmap.Source = bmps;
                        bmps = null;
                    });
                    Thread.Sleep(Delay);
                    if (j++ == cycleSize - 2)
                    {
                        if (reverse) rev = !rev;
                        j = 0;
                    }
                }
            }).Start();
        }
    }
}
