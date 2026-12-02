using ColorFontPickerWPF;
using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TaskDialogInterop;
using WindowsBootscreenSimulatorPlus.Fragments;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        public string[] Simulators
        {
            get { return (string[])GetValue(SimulatorProperty); }
            set { SetValue(SimulatorProperty, value); }
        }

        public static readonly DependencyProperty SimulatorProperty =
            DependencyProperty.Register("Simulators", typeof(string[]), typeof(MainWindow), new PropertyMetadata(Array.Empty<string>()));

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var tr = ((App)Application.Current).TemplateRegistry;
            var up = ((App)Application.Current).UserPreferences;
            if (FindName("TmpView") is TemplatesView tv)
            {
                tv.Templates = new System.Collections.ObjectModel.ObservableCollection<BootscreenTemplate>(tr.Templates);
            }
            up.Load();
            if (up.Bools["Automatically check for updates"])
            {
                _ = ((App)Application.Current).CheckUpdateAsync(false);
            }
            Refresh();
            PaletteHelper paletteHelper = new();
            var theme = paletteHelper.GetTheme();
            switch (up.SelectedTheme)
            {
                case UserPreferences.Theme.Dark:
                    theme.SetDarkTheme();
                    break;
                case UserPreferences.Theme.Light:
                    theme.SetLightTheme();
                    break;
            }
            paletteHelper.SetTheme(theme);
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Mw1.OsList.SelectedIndex == -1) return;
            ((App)Application.Current).TemplateRegistry.Simulate(Mw1.OsList.SelectedIndex, this);
        }

        public void OsSwitch()
        {
            Mw1.TemplateConfig.Children.Clear();
            Mw1.TemplateStrings.Children.Clear();
            Mw1.TemplateImages.Children.Clear();
            Mw1.TemplateColors.Children.Clear();
            Mw1.TemplateNumbers.Children.Clear();
            Mw1.TemplateChoices.Children.Clear();
            if (Mw1.OsList.SelectedIndex < 0) return;
            var bsT = ((App)Application.Current).TemplateRegistry.Templates[Mw1.OsList.SelectedIndex];
            foreach (var b in bsT.GetAllBoolKeys())
            {
                var cb = new CheckBox()
                {
                    Content = b,
                    IsChecked = bsT.GetBoolValue(b),
                };
                cb.Unchecked += (sender, e) =>
                {
                    bsT.SetValue(b, false);
                };
                cb.Checked += (sender, e) =>
                {
                    bsT.SetValue(b, true);
                };
                cb.Margin = new Thickness(0, 0, 10, 0);
                Mw1.TemplateConfig.Children.Add(cb);
            }
            foreach (var c in bsT.GetAllChoiceKeys())
            {
                var items = bsT.GetChoice(c)?.Values ?? [];
                var sp = new Grid()
                {
                    Margin = new Thickness(10)
                };

                sp.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
                sp.ColumnDefinitions.Add(new ColumnDefinition());

                var l = new Label()
                {
                    Content = c,
                    Margin = new Thickness(0,0,5,0)
                };
                l.SetValue(Grid.ColumnProperty, 0);
                var cb = new ComboBox()
                {
                    ItemsSource = items,
                    SelectedIndex = bsT.GetChoice(c)?.SelectedIndex ?? -1,
                    HorizontalAlignment = HorizontalAlignment.Stretch
                };

                cb.SetValue(Grid.ColumnProperty, 1);

                cb.SelectionChanged += (_, _) =>
                {
                    if (cb.SelectedIndex == -1) return;
                    bsT.SetValue(c, new BootscreenTemplate.TemplateChoice()
                    {
                        SelectedIndex = cb.SelectedIndex,
                        Values = items
                    });
                };
                sp.Children.Add(l);
                sp.Children.Add(cb);
                Mw1.TemplateChoices.Children.Add(sp);
            }
            foreach (var b in bsT.GetAllIntKeys())
            {
                var l = new Label()
                {
                    Content = b,
                    Margin = new Thickness(0,0,10,0)
                };
                var cb = new NumericUpDown()
                {
                    Value = bsT.GetIntValue(b),
                    Margin = new Thickness(0,0,10,0)
                };
                cb.ValueChanged += (sender, e) =>
                {
                    if (cb.Value >= 0)
                        bsT.SetValue(b, cb.Value);
                    else
                        cb.Value = e.OldValue;
                };
                cb.Margin = new Thickness(0, 0, 10, 10);
                Mw1.TemplateNumbers.Children.Add(l);
                Mw1.TemplateNumbers.Children.Add(cb);
            }

            foreach (var key in bsT.GetAllColorKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = HorizontalAlignment.Left,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label()
                {
                    Content = key,
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                var rect = new Rectangle()
                {
                    Fill = new SolidColorBrush(bsT.GetColorValue(key)),
                    Width = 100,
                    Height = 20,
                    Margin = new Thickness(4, 0, 0, 0)
                };
                rect.MouseUp += (_, _) =>
                {
                    ColorDialog cD = new()
                    {
                        SelectedColor = bsT.GetColorValue(key),
                        
                    };
                    if (((ColorPickerControl)((Grid)((Grid)cD.Content).Children[0]).Children[0]).FindName("SaveColorButton") is Button sCB)
                    {
                        sCB.Content = "Save color";
                    }
                    cD.Background = this.Background;
                    cD.Foreground = this.Foreground;
                    cD.Height *= 1.25;

                    if (cD.ShowDialog() == true)
                    {
                        bsT.SetValue(key, cD.SelectedColor);
                        rect.Fill = new SolidColorBrush(cD.SelectedColor);
                    }

                };
                rect.SetValue(Grid.RowProperty, 1);
                sp.Children.Add(rect);
                Mw1.TemplateColors.Children.Add(sp);
            }

            foreach (var s in bsT.GetAllStringKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label()
                {
                    Content = s,
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                var txt = new TextBox()
                {
                    Text = bsT.GetStringValue(s),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Margin = new Thickness(5, 0, 5, 0)
                };
                txt.TextChanged += (sender, e) =>
                {
                    bsT.SetValue(s, txt.Text);
                };
                txt.SetValue(Grid.RowProperty, 1);
                sp.Children.Add(txt);
                Mw1.TemplateStrings.Children.Add(sp);
            }

            foreach (var key in bsT.GetAllFontKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = HorizontalAlignment.Left,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label
                {
                    Content = $"{key}: {bsT.GetFontValue(key)?.FontFamily}, {bsT.GetFontValue(key)?.FontSize}pt"
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                var btn = new Button()
                {
                    Content = "Change",
                    HorizontalAlignment = HorizontalAlignment.Left,
                    HorizontalContentAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(0,5,0,0)
                };
                btn.Click += (_, _) =>
                {
                    FontDialog fontDialog = new();
                    var font = bsT.GetFontValue(key);
                    fontDialog.SelectedFont = new Font()
                    {
                        FontFamily = new FontFamily(font?.FontFamily),
                        FontSize = font?.FontSize ?? 0.0,
                    };
                    fontDialog.Language = System.Windows.Markup.XmlLanguage.Empty;
                    fontDialog.Background = this.Background;
                    fontDialog.Foreground = this.Foreground;
                    if (fontDialog.Content is not Grid grd) return;
                    if (grd.Children[0] is not Grid grd2) return;
                    if (grd2.Children[0] is not FontPickerControl fpc) return;
                    if (fpc.Content is not Grid grd3) return;
                    if (grd3.Children[1] is not Grid grd4) return;
                    if (grd4.Children[0] is not GroupBox gb) return;
                    gb.Visibility = Visibility.Collapsed;
                    if (grd4.Children[1] is not Grid grd5) return;
                    if (grd5.Children[0] is not Grid grd6) return;
                    if (grd6.Children[1] is not ComboBox cb) return;
                    for (int i = 0; i < cb.Items.Count; i++)
                    {
                        if (cb.Items[i] is not ComboBoxItem cbi || (cbi.Tag.ToString() != "en")) continue;
                        cb.SelectedIndex = i;
                        break;
                    }
                    fontDialog.Tag = "en";
                    fontDialog.Height *= 1.25;
                    if (fontDialog.ShowDialog() == true)
                    {
                        bsT.SetValue(key, new BootscreenTemplate.TemplateFont()
                        {
                            FontFamily = fontDialog.SelectedFont.FontFamily.ToString(),
                            FontSize = fontDialog.SelectedFont.FontSize,
                        });
                        lbl.Content = $"{key}: {bsT.GetFontValue(key)?.FontFamily}, {bsT.GetFontValue(key)?.FontSize}pt";
                    }
                };
                btn.SetValue(Grid.RowProperty, 1);
                sp.Children.Add(btn);
                Mw1.TemplateStrings.Children.Add(sp);
            }

            foreach (var key in bsT.GetAllImageKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = HorizontalAlignment.Left,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label()
                {
                    Content = key,
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                BitmapImage bmp = new();
                var ms = new MemoryStream(bsT.GetImageValue(key));
                bmp.BeginInit();
                bmp.StreamSource = ms;
                bmp.EndInit();
                var img = new Image()
                {
                    MaxWidth = 200,
                    MaxHeight = 100,
                    Margin = new Thickness(5, 5, 0, 0),
                    Stretch = Stretch.Uniform,
                };
                if (bsT.Type == BootscreenTemplate.Simulator.Windows7)
                {
                    CroppedBitmap cbmp = new(bmp, new Int32Rect(0, bmp.PixelHeight - 200, Math.Min(bmp.PixelWidth, 200), bmp.PixelWidth));
                    img.Source = cbmp;
                    lbl.Content = $"{key} (frame: {cbmp.PixelWidth}x{cbmp.PixelHeight}, full: {bmp.PixelWidth}x{bmp.PixelHeight})";
                }
                else
                {
                    img.Source = bmp;
                    lbl.Content = $"{key} ({bmp.PixelWidth}x{bmp.PixelHeight})";
                }
                img.SetValue(Grid.RowProperty, 1);
                img.Unloaded += (_, _) =>
                {
                    ms.Close();
                };
                sp.Children.Add(img);
                var btn = new Button()
                {
                    Content = "Replace",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                };
                btn.SetValue(Grid.RowProperty, 1);
                btn.Click += (_, _) =>
                {

                    OpenFileDialog ofd = new()
                    {
                        Filter = "Image files (*.png, *.bmp, *.jpeg)|*.png;*.bmp;*.jpeg;*.jpg;*.jpe",
                        Title = "Choose replacement graphic",
                        InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
                    };
                    if (ofd.ShowDialog() == true)
                    {
                        var backup = bsT.GetImageValue(key);
                        bsT.SetValue(key, File.ReadAllBytes(ofd.FileName), true);
                        try
                        {
                            ms.Close();
                            BitmapImage bmp = new();
                            ms = new MemoryStream(bsT.GetImageValue(key));
                            bmp.BeginInit();
                            bmp.StreamSource = ms;
                            bmp.EndInit();
                            if (bsT.Type == BootscreenTemplate.Simulator.Windows7)
                            {
                                CroppedBitmap cbmp = new(bmp, new Int32Rect(0, bmp.PixelHeight - 200, Math.Min(bmp.PixelWidth, 200), bmp.PixelWidth));
                                img.Source = cbmp;
                                lbl.Content = $"{key} (frame: {cbmp.PixelWidth}x{cbmp.PixelHeight}, full: {bmp.PixelWidth}x{bmp.PixelHeight})";
                            }
                            else
                            {
                                img.Source = bmp;
                                lbl.Content = $"{key} ({bmp.PixelWidth}x{bmp.PixelHeight})";
                            }
                        }
                        catch when (!Debugger.IsAttached)
                        {

                            TaskDialogOptions config = new()
                            {
                                Owner = this,
                                MainInstruction = "Graphic replacement",
                                Content = "Failed to replace graphic. Make sure that the imported image is within the expected dimensions and that it's not corrupted!",
                                CustomButtons = ["OK"],
                                MainIcon = TaskDialogIcon.Error,
                                Title = "Windows Bootscreen Simulator Plus"
                            };
                            TaskDialog.Show(config);
                            bsT.SetValue("Graphic", backup, true);
                        }
                    }
                };
                sp.Children.Add(btn);
                Mw1.TemplateImages.Children.Add(sp);
            }
        }

        public void Refresh()
        {
            var tr = ((App)Application.Current).TemplateRegistry;
            Simulators = tr.GetTemplates();
            OsSwitch();
            if (Mw1.OsList.Items.Count > 0) 
                Mw1.OsList.SelectedIndex = 0;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            ((App)Application.Current).UserPreferences.Save();
            App.CheckWindows();
        }

        private string[] DataCheck(DragEventArgs e)
        {
            e.Effects = DragDropEffects.None;
            DropText.Foreground = new SolidColorBrush(Colors.Yellow);
            DropBorder.Opacity = 0;
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                DropText.Text = "Unsupported data format";
                return [];
            }
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] data)
            {
                DropText.Text = "Unsupported file drop object";
                return [];
            }
            if (data.Length != 1)
            {
                DropText.Text = "Cannot import multiple files";
                return [];
            }
            if (Directory.Exists(data[0]))
            {
                DropText.Text = "Cannot import folders";
                return [];
            }
            if (!File.Exists(data[0]))
            {
                DropText.Text = "File does not exist";
                return [];
            }
            if (!new FileInfo(data[0]).Extension.Equals(".json", StringComparison.InvariantCultureIgnoreCase) &&
                !new FileInfo(data[0]).Extension.Equals(".cbst", StringComparison.InvariantCultureIgnoreCase))
            {
                DropText.Text = "File type is not supported";
                return [];
            }
            DropBorder.Opacity = 0.5;
            e.Effects = DragDropEffects.Copy | DragDropEffects.Move;
            DropText.Text = "Drop to import this file";
            DropText.Foreground = new SolidColorBrush(Colors.WhiteSmoke);
            return data;
        }

        private void Window_DragEnter(object sender, DragEventArgs e)
        {
            DragOverLay.Visibility = Visibility.Visible;
            DataCheck(e);
        }

        private void Window_DragLeave(object sender, DragEventArgs e)
        {
            DragOverLay.Visibility = Visibility.Collapsed;
        }

        private void Window_Drop(object sender, DragEventArgs e)
        {
            foreach (var name in DataCheck(e))
            {
                try
                {
                    ((App)Application.Current).ImportTemplates(name);
                    var tr = ((App)Application.Current).TemplateRegistry;
                    if (FindName("TmpView") is TemplatesView tv)
                    {
                        tv.Templates = new System.Collections.ObjectModel.ObservableCollection<BootscreenTemplate>(tr.Templates);
                    }
                } catch (Exception ex)
                {
                    TemplatesView.ShowError(this, ex);
                }
            }
            DragOverLay.Visibility = Visibility.Collapsed;

        }

        private void Window_DragOver(object sender, DragEventArgs e)
        {
            DataCheck(e);
        }
    }
}