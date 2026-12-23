using MaterialDesignThemes.Wpf;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TaskDialogInterop;
using WindowsBootscreenSimulatorPlus.Fragments;
using Application = System.Windows.Application;
using Button = System.Windows.Controls.Button;
using CheckBox = System.Windows.Controls.CheckBox;
using Color = System.Windows.Media.Color;
using ComboBox = System.Windows.Controls.ComboBox;
using DataFormats = System.Windows.DataFormats;
using DragDropEffects = System.Windows.DragDropEffects;
using DragEventArgs = System.Windows.DragEventArgs;
using Image = System.Windows.Controls.Image;
using Label = System.Windows.Controls.Label;
using NumericUpDown = MaterialDesignThemes.Wpf.NumericUpDown;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using Rectangle = System.Windows.Shapes.Rectangle;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;
using TextBox = System.Windows.Controls.TextBox;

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
            SystemEvents.UserPreferenceChanged += (sender, e) => Task.Delay(100).ContinueWith(_ => Dispatcher.Invoke(ApplyTheme));
        }

        public string[] Simulators
        {
            get { return (string[])GetValue(SimulatorProperty); }
            set { SetValue(SimulatorProperty, value); }
        }

        public static readonly DependencyProperty SimulatorProperty =
            DependencyProperty.Register("Simulators", typeof(string[]), typeof(MainWindow), new PropertyMetadata(Array.Empty<string>()));

        public static ObservableCollection<BootscreenTemplate> Templates { get => new (((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
            set {
                var tr = ((App)Application.Current).TemplateRegistry;
                if (tr == null) return;
                tr.AllTemplates = [.. value.ToArray()];
            }
        }

        private bool ctrl = false;

        private void ApplyTheme()
        {
            if (Application.Current is not App app) return;
            if (app.UserPreferences is null) return;
            PaletteHelper paletteHelper = new();
            paletteHelper.SetTheme(Theme.Create(BaseTheme.Inherit, ((SolidColorBrush)SystemParameters.WindowGlassBrush).Color, ((SolidColorBrush)SystemParameters.WindowGlassBrush).Color));
            var theme = paletteHelper.GetTheme();
            switch (app.UserPreferences.Enums["Theme preference"])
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

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var tr = ((App)Application.Current).TemplateRegistry;
            var up = ((App)Application.Current).UserPreferences;
            if (FindName("TmpView") is TemplatesView tv)
            {
                tv.Templates = new ObservableCollection<BootscreenTemplate>(tr?.Templates ?? []);
            }
            up?.Load();
            if (up?.Bools["Automatically check for updates"] ?? false)
            {
                _ = ((App)Application.Current).CheckUpdateAsync(false);
            }
            Refresh();
            PaletteHelper paletteHelper = new();
            var theme = paletteHelper.GetTheme();
            switch (up?.SelectedTheme)
            {
                case UserPreferences.Theme.Dark:
                    theme.SetDarkTheme();
                    break;
                case UserPreferences.Theme.Light:
                    theme.SetLightTheme();
                    break;
            }
            paletteHelper.SetTheme(theme);
            if (Program.IsSplashVisible())
            {
                Task.Delay(500).ContinueWith(_ =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        Program.CloseSplash();
                    });
                });
            }

            ApplyTheme();
            if (!Program.Test) return;
            var i = 0;
            foreach (var tmp in tr?.AllTemplates ?? [])
            {
                var variants = tmp.GetChoice("Variant");
                if (tmp.GetChoice("Variant") != null)
                {
                    for (int j = 0; j < variants?.Values.Count; j++)
                    {
                        tmp.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
                        {
                            SelectedIndex = j,
                            Values = variants?.Values ?? []
                        });
                        if (tmp.GetAllBoolKeys().Any(p => p == "Resume from hibernation"))
                            tmp.SetValue("Resume from hibernation", false);
                        var simWindow = tmp.CreateWindow(this);
                        if (simWindow == null) continue;
                        simWindow.Loaded += TestExit;
                        simWindow?.Show();
                        if (tmp.GetAllBoolKeys().Any(p => p == "Resume from hibernation"))
                        {
                            tmp.SetValue("Resume from hibernation", true);
                            simWindow = tmp.CreateWindow(this);
                            if (simWindow == null) continue;
                            simWindow.Loaded += TestExit;
                            simWindow?.Show();
                        }
                    }
                }
                else
                {
                    tmp.SetValue("Play startup sound", false);
                    var simWindow = tmp.CreateWindow(this);
                    if (simWindow == null) continue;
                    simWindow.Loaded += TestExit;
                    simWindow?.Show();
                    if (tmp.GetAllBoolKeys().Any(p => p == "Resume from hibernation"))
                    {
                        tmp.SetValue("Resume from hibernation", true);
                        simWindow = tmp.CreateWindow(this);
                        if (simWindow == null) continue;
                        simWindow.Loaded += TestExit;
                        simWindow?.Show();
                    }
                }
                i++;
            }
            Task.Delay(250).ContinueWith(_ => Dispatcher.Invoke(Close));
        }

        private void TestExit(object? sender, EventArgs e)
        {
            if (sender is Visual v)
            {
                var w = GetWindow(v);
                Debug.WriteLine("Opened " + w.Title);
                Task.Delay(Program.RNG.Next(0, 50)).ContinueWith(_ =>
                {
                    w.Dispatcher.Invoke(() => {
                        Debug.WriteLine("Closing " + w.Title);
                        w.Close();
                    });
                });
            }
        }

        public void Button_Click(object sender, RoutedEventArgs e)
        {
            if (Mw1.OsList.SelectedIndex == -1) return;
            ((App)Application.Current).TemplateRegistry?.Simulate(Mw1.OsList.SelectedIndex, this);
        }

        public void OsSwitch()
        {
            Mw1.TemplateConfig.Children.Clear();
            Mw1.TemplateStrings.Children.Clear();
            Mw1.TemplateImages.Children.Clear();
            Mw1.TemplateColors.Children.Clear();
            Mw1.TemplateNumbers.Children.Clear();
            Mw1.TemplateChoices.Children.Clear();
            Mw1.TemplateConfig.Visibility = Visibility.Collapsed;
            Mw1.TemplateStrings.Visibility = Visibility.Collapsed;
            Mw1.TemplateColors.Visibility = Visibility.Collapsed;
            Mw1.TemplateNumbers.Visibility = Visibility.Collapsed;
            Mw1.TemplateChoices.Visibility = Visibility.Collapsed;
            Mw1.TemplateImages.Visibility = Visibility.Collapsed;
            if (Mw1.OsList.SelectedIndex < 0) return;
            var bsT = ((App)Application.Current).TemplateRegistry?.Templates[Mw1.OsList.SelectedIndex] ?? new BootscreenTemplate();
            var showTips = ((App)Application.Current).UserPreferences?.Bools["Display tooltips"] ?? false;
            var nobetas = ((App)Application.Current).UserPreferences?.Bools["Hide betas"] ?? false;
            foreach (var b in bsT.GetAllBoolKeys())
            {
                var tip = showTips ? BootscreenTemplate.GetTooltip(b) : null;
                var cb = new CheckBox()
                {
                    Content = BootscreenTemplate.TranslateString(b),
                    IsChecked = bsT.GetBoolValue(b),
                    ToolTip = tip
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
            if (Mw1.TemplateConfig.Children.Count > 0)
                Mw1.TemplateConfig.Visibility = Visibility.Visible;
            foreach (var c in bsT.GetAllChoiceKeys())
            {
                var items = new List<string>(bsT.GetChoice(c)?.Values.Where(p => !TemplateRegistry.BetaVariants.Contains(p) || !nobetas).ToArray() ?? []);
                var sp = new Grid()
                {
                    Margin = new Thickness(10,5,10,10)
                };

                sp.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
                sp.ColumnDefinitions.Add(new ColumnDefinition());

                var l = new Label()
                {
                    Content = BootscreenTemplate.TranslateString(c),
                    Margin = new Thickness(0,1,5,0)
                };
                l.SetValue(Grid.ColumnProperty, 0);

                // in case the user has hidden beta versions and have selected a beta variant before doing so
                if (bsT.GetChoice(c)?.SelectedIndex > items.Count - 1)
                {
                    bsT.SetValue(c, new BootscreenTemplate.TemplateChoice()
                    {
                        SelectedIndex = 0,
                        Values = bsT.GetChoice(c)?.Values ?? []
                    });
                }

                var cb = new ComboBox()
                {
                    ItemsSource = items,
                    SelectedIndex = bsT.GetChoice(c)?.SelectedIndex ?? -1,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch
                };

                cb.SetValue(Grid.ColumnProperty, 1);

                cb.SelectionChanged += (_, _) =>
                {
                    if (cb.SelectedIndex == -1) return;
                    bsT.SetValue(c, new BootscreenTemplate.TemplateChoice()
                    {
                        SelectedIndex = cb.SelectedIndex,
                        Values = bsT.GetChoice(c)?.Values ?? []
                    });
                };
                sp.Children.Add(l);
                sp.Children.Add(cb);
                Mw1.TemplateChoices.Children.Add(sp);
            }
            if (Mw1.TemplateChoices.Children.Count > 0)
                Mw1.TemplateChoices.Visibility = Visibility.Visible;
            foreach (var b in bsT.GetAllIntKeys())
            {
                var l = new Label()
                {
                    Content = BootscreenTemplate.TranslateString(b),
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
                var sp = new StackPanel() { Orientation = System.Windows.Controls.Orientation.Horizontal };
                sp.Children.Add(l);
                sp.Children.Add(cb);
                Mw1.TemplateNumbers.Children.Add(sp);
            }
            if (Mw1.TemplateNumbers.Children.Count > 0)
                Mw1.TemplateNumbers.Visibility = Visibility.Visible;

            foreach (var key in bsT.GetAllColorKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label()
                {
                    Content = BootscreenTemplate.TranslateString(key),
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
                    var color = bsT.GetColorValue(key);
                    // process all colors used by this preset as int values for ColorDialog
                    List<int> intCols = [];
                    foreach (var cc in bsT.GetAllColorKeys())
                    {
                        var item = bsT.GetColorValue(cc);
                        var intCol = (int)item.R;
                        intCol += item.G * 0x100;
                        intCol += item.B * 0x10000;
                        intCols.Add(intCol);
                    }
                    System.Windows.Forms.ColorDialog cD = new()
                    {
                        Color = System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B),
                        FullOpen = true,
                        CustomColors = [.. intCols],
                    };
                    if (cD.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        var outputCol = Color.FromArgb(cD.Color.A, cD.Color.R, cD.Color.G, cD.Color.B);
                        bsT.SetValue(key, outputCol);
                        rect.Fill = new SolidColorBrush(outputCol);
                    }

                };
                rect.SetValue(Grid.RowProperty, 1);
                sp.Children.Add(rect);
                Mw1.TemplateColors.Children.Add(sp);
            }
            if (Mw1.TemplateColors.Children.Count > 0)
                Mw1.TemplateColors.Visibility = Visibility.Visible;

            foreach (var s in bsT.GetAllStringKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label()
                {
                    Content = BootscreenTemplate.TranslateString(s),
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                var txt = new TextBox()
                {
                    Text = bsT.GetStringValue(s),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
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
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label
                {
                    Content = $"{BootscreenTemplate.TranslateString(key)}: {bsT.GetFontValue(key)?.FontFamily}, {bsT.GetFontValue(key)?.FontSize}pt"
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                var btn = new Button()
                {
                    Content = Localization.Strings.ButtonChange,
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                    HorizontalContentAlignment = System.Windows.HorizontalAlignment.Left,
                    Margin = new Thickness(0,5,0,0)
                };
                btn.Click += (_, _) =>
                {
                    FontDialog fontDialog = new()
                    {
                        AllowScriptChange = false,
                        AllowVerticalFonts = false,
                        ShowEffects = false,
                        ShowApply = false,
                        FontMustExist = true
                    };
                    var font = bsT.GetFontValue(key);
                    fontDialog.Font = new Font(new System.Drawing.FontFamily(font?.FontFamily ?? ""), (float?)font?.FontSize ?? 8, System.Drawing.FontStyle.Regular);
                    if (fontDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                    {
                        bsT.SetValue(key, new BootscreenTemplate.TemplateFont()
                        {
                            FontFamily = fontDialog.Font.FontFamily.Name,
                            FontSize = fontDialog.Font.Size,
                        });
                        lbl.Content = $"{key}: {bsT.GetFontValue(key)?.FontFamily}, {bsT.GetFontValue(key)?.FontSize}pt";
                    }
                };
                btn.SetValue(Grid.RowProperty, 1);
                sp.Children.Add(btn);
                Mw1.TemplateStrings.Children.Add(sp);
            }
            if (Mw1.TemplateStrings.Children.Count > 0)
                Mw1.TemplateStrings.Visibility = Visibility.Visible;

            foreach (var key in bsT.GetAllImageKeys())
            {
                var sp = new Grid()
                {
                    Margin = new Thickness(10),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                };
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                sp.RowDefinitions.Add(new RowDefinition() { Height = GridLength.Auto });
                var lbl = new Label()
                {
                    Content = BootscreenTemplate.TranslateString(key),
                };
                lbl.SetValue(Grid.RowProperty, 0);
                sp.Children.Add(lbl);
                var img = new Image()
                {
                    MaxWidth = 200,
                    MaxHeight = 100,
                    Margin = new Thickness(5, 5, 0, 0),
                    Stretch = Stretch.Uniform,
                };
                var ms = new MemoryStream(bsT.GetImageValue(key));
                new Thread(() =>
                {
                    BitmapImage bmp = new();
                    bmp.BeginInit();
                    bmp.StreamSource = ms;
                    bmp.EndInit();
                    bmp.Freeze();
                    if (bsT.GetIntValue("Frame width") != -1)
                    {
                        try
                        {
                            var w = bsT.GetIntValue("Frame width");
                            var h = bsT.GetIntValue("Frame height");
                            var rect = new Int32Rect(0, bmp.PixelHeight - h, Math.Min(bmp.PixelWidth, w), h);
                            CroppedBitmap cbmp = new(bmp, rect);
                            cbmp.Freeze();
                            Dispatcher.Invoke(() =>
                            {
                                img.Source = cbmp;
                                lbl.Content = BootscreenTemplate.TranslateString($"{key} (frame: {w}x{h}, full: {bmp.PixelWidth}x{bmp.PixelHeight})");
                            });
                        }
                        catch when (!Debugger.IsAttached)
                        {
                            Program.LogLine($"Error displaying image preview for {key} (preset: {bsT.Name})");
                            Dispatcher.Invoke(() =>
                            {
                                img.Source = null;
                                lbl.Content = BootscreenTemplate.TranslateString($"{key}");
                            });
                        }
                    }
                    else
                    {
                        Dispatcher.Invoke(() =>
                        {
                            img.Source = bmp;
                            lbl.Content = BootscreenTemplate.TranslateString($"{key} ({bmp.PixelWidth}x{bmp.PixelHeight})");
                        });
                    }
                    Dispatcher.Invoke(() =>
                    {
                        img.Unloaded += (_, _) =>
                        {
                            ms.Close();
                        };
                        img.SetValue(Grid.RowProperty, 1);
                        sp.Children.Add(img);
                        var btn = new Button()
                        {
                            Content = Localization.Strings.ButtonReplace,
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                            HorizontalContentAlignment = System.Windows.HorizontalAlignment.Center,
                            VerticalAlignment = VerticalAlignment.Center,
                        };
                        btn.SetValue(Grid.RowProperty, 1);
                        btn.Click += (_, _) =>
                        {

                            OpenFileDialog ofd = new()
                            {
                                Filter = $"{Localization.Strings.FileformatImages} (*.png, *.bmp, *.jpeg)|*.png;*.bmp;*.jpeg;*.jpg;*.jpe|{Localization.Strings.FileformatLogosys} (*.sys)|*.sys",
                                Title = Localization.Strings.ReplacementGraphicHeader,
                                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
                            };
                            if (bsT.Type == BootscreenTemplate.Simulator.PaletteCycleSimulator)
                                ofd.Filter = $"{Localization.Strings.FileformatLogosys} (*.sys)|*.sys|{Localization.Strings.FileformatImages} (*.png, *.bmp, *.jpeg)|*.png;*.bmp;*.jpeg;*.jpg;*.jpe";
                            if (ofd.ShowDialog() == true)
                            {
                                var backup = bsT.GetImageValue(key);
                                bsT.SetValue(key, File.ReadAllBytes(ofd.FileName), true);
                                try
                                {
                                    ms.Close();
                                    new Thread(() =>
                                    {
                                        BitmapImage bmp = new();
                                        ms = new MemoryStream(bsT.GetImageValue(key));
                                        bmp.BeginInit();
                                        bmp.StreamSource = ms;
                                        bmp.EndInit();
                                        bmp.Freeze();
                                        if (bsT.GetIntValue("Frame width") != -1)
                                        {
                                            var w = bsT.GetIntValue("Frame width");
                                            var h = bsT.GetIntValue("Frame height");
                                            CroppedBitmap cbmp = new(bmp, new Int32Rect(0, bmp.PixelHeight - h, Math.Min(bmp.PixelWidth, w), h));
                                            cbmp.Freeze();
                                            Dispatcher.Invoke(() =>
                                            {
                                                img.Source = cbmp;
                                                img.Unloaded += (_, _) => ms.Close();
                                                lbl.Content = $"{key} (frame: {w}x{h}, full: {bmp.PixelWidth}x{bmp.PixelHeight})";
                                            });
                                        }
                                        else
                                        {
                                            Dispatcher.Invoke(() =>
                                            {
                                                img.Source = bmp;
                                                img.Unloaded += (_, _) => ms.Close();
                                                lbl.Content = $"{key} ({bmp.PixelWidth}x{bmp.PixelHeight})";
                                            });
                                        }
                                    }).Start();
                                }
                                catch when (!Debugger.IsAttached)
                                {
                                    Program.LogLine($"Error replacing graphic {key} (preset: {bsT.Name})");
                                    TaskDialogOptions config = new()
                                    {
                                        Owner = this,
                                        MainInstruction = Localization.Strings.HeaderGraphicReplace,
                                        Content = Localization.Strings.ErrorsGraphicReplacement,
                                        CustomButtons = [Localization.Strings.DialogOK],
                                        MainIcon = TaskDialogIcon.Error,
                                        Title = Localization.Strings.ProgramName
                                    };
                                    TaskDialog.Show(config);
                                    bsT.SetValue("Graphic", backup, true);
                                }
                            }
                        };
                        sp.Children.Add(btn);
                    });
                }).Start();
                Mw1.TemplateImages.Children.Add(sp);
            }
            if (Mw1.TemplateImages.Children.Count > 0)
                Mw1.TemplateImages.Visibility = Visibility.Visible;
        }

        public void Refresh()
        {
            var tr = ((App)Application.Current).TemplateRegistry;
            Simulators = tr?.GetTemplates() ?? [];
            OsSwitch();
            if (Mw1.OsList.Items.Count > 0) 
                Mw1.OsList.SelectedIndex = 0;
        }

        private void Window_Closed(object sender, EventArgs e)
        {
            ((App)Application.Current).UserPreferences?.Save();
            App.CheckWindows();
        }

        private string[] DataCheck(DragEventArgs e)
        {
            if (!e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                DragOverLay.Visibility = Visibility.Collapsed;
                e.Effects = DragDropEffects.None;
                return [];
            }
            e.Effects = DragDropEffects.None;
            DropText.Foreground = new SolidColorBrush(Colors.Yellow);
            DropBorder.Opacity = 0;
            if (e.Data.GetData(DataFormats.FileDrop) is not string[] data)
            {
                DropText.Text = Localization.Strings.DropUnsupported;
                return [];
            }
            if (data.Length != 1)
            {
                DropText.Text = Localization.Strings.DropMulti;
                return [];
            }
            if (Directory.Exists(data[0]))
            {
                DropText.Text = Localization.Strings.DropFolder;
                return [];
            }
            if (!File.Exists(data[0]))
            {
                DropText.Text = Localization.Strings.FileNotExists;
                return [];
            }
            if (!new FileInfo(data[0]).Extension.Equals(".json", StringComparison.InvariantCultureIgnoreCase) &&
                !new FileInfo(data[0]).Extension.Equals(".cbst", StringComparison.InvariantCultureIgnoreCase))
            {
                DropText.Text = Localization.Strings.DropUnsupported;
                return [];
            }
            DropBorder.Opacity = 0.5;
            e.Effects = DragDropEffects.Copy | DragDropEffects.Move;
            DropText.Text = Localization.Strings.DropOk;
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
                        tv.Templates = new ObservableCollection<BootscreenTemplate>(tr?.Templates ?? []);
                    }
                    TabV.SelectedIndex = 0;
                } catch (Exception ex)
                {
                    Program.LogLine($"Drag and drop error: {ex.Message}");
                    TemplatesView.ShowError(this, ex);
                }
            }
            DragOverLay.Visibility = Visibility.Collapsed;

        }

        private void Window_DragOver(object sender, DragEventArgs e)
        {
            DataCheck(e);
        }

        private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.F1 && Simulators.Length > 0)
                Mw1.OsList.SelectedIndex = 0;
            if (e.Key == System.Windows.Input.Key.F2 && Mw1.OsList.SelectedIndex > 0)
                Mw1.OsList.SelectedIndex--;
            else if (e.Key == System.Windows.Input.Key.F3 && Mw1.OsList.SelectedIndex < Mw1.OsList.Items.Count)
                Mw1.OsList.SelectedIndex++;
            else if (e.Key == System.Windows.Input.Key.F4 && Simulators.Length > 0)
                Mw1.OsList.SelectedIndex = Simulators.Length - 1;
            else if (e.Key == System.Windows.Input.Key.F5 && Simulators.Length > 0)
                Button_Click(sender, e);
            else if (e.Key == System.Windows.Input.Key.F6 && Simulators.Length > 0)
                FloatingLuckyButton_Click(sender, e);
            else if (e.Key == System.Windows.Input.Key.F8 && (SnackBar1.IsActive || Debugger.IsAttached))
                ((App)Application.Current).UpdateNow();
            if (e.Key == System.Windows.Input.Key.F12 && ctrl)
            {
                Registry.Visibility = Registry.Visibility == Visibility.Collapsed ? Visibility.Visible : Visibility.Collapsed;
            }
            if ((e.Key == System.Windows.Input.Key.LeftCtrl) || (e.Key == System.Windows.Input.Key.RightCtrl))
            {
                ctrl = true;
                return;
            } else
            {
                ctrl = false;
            }
        }

        private void Window_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if ((e.Key == System.Windows.Input.Key.LeftCtrl) || (e.Key == System.Windows.Input.Key.RightCtrl))
            {
                ctrl = false;
            }
        }

        private void TabV_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.IsLoaded) return;
            if (TabV.SelectedItem is not TabItem tI) return;
            TopHeader.Content = $"< {tI.Header} >";
        }

        internal void FloatingLuckyButton_Click(object sender, RoutedEventArgs e)
        {
            if (Mw1.OsList.Items.Count == 0) return;
            List<BootscreenTemplate> allVariants = [];
            var tr = ((App)Application.Current).TemplateRegistry;
            var nobetas = ((App)Application.Current).UserPreferences?.Bools["Hide betas"] ?? false;
            foreach (var template in tr?.Templates ?? [])
            {
                var variant = template.GetChoice("Variant");
                if (variant != null)
                {
                    for (int i = 0; i < variant?.Values.Where(p => !TemplateRegistry.BetaVariants.Contains(p) || !nobetas).ToArray().Length; i++)
                    {
                        var activeTemplate = template.Clone();
                        activeTemplate.SetValue("Variant", new BootscreenTemplate.TemplateChoice()
                        {
                            Values = variant?.Values ?? [],
                            SelectedIndex = i
                        });
                        allVariants.Add(activeTemplate);
                        if (activeTemplate.Bools.ContainsKey("Resume from hibernation"))
                        {
                            var secTemplate = activeTemplate.Clone();
                            secTemplate.SetValue("Resume from hibernation", !activeTemplate.GetBoolValue("Resume from hibernation"));
                            allVariants.Add(secTemplate);
                        }
                    }
                }
                else
                {
                    allVariants.Add(template);

                    if (template.Bools.ContainsKey("Resume from hibernation"))
                    {
                        var secTemplate = template.Clone();
                        secTemplate.SetValue("Resume from hibernation", !template.GetBoolValue("Resume from hibernation"));
                        allVariants.Add(secTemplate);
                    }
                }
            }
            Program.LogLine("Choosing a random boot screen to simulate");
            var chosenVariant = allVariants[Program.RNG.Next(0, allVariants.Count - 1)];
            Program.LogLine("Chosen preset: " + chosenVariant.Name + " (" + chosenVariant.Type + ")");
            chosenVariant.Show(this);
        }
    }
}