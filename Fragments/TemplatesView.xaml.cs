using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using TaskDialogInterop;
using Application = System.Windows.Application;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsBootscreenSimulatorPlus.Fragments
{
    /// <summary>
    /// Interaction logic for TemplatesView.xaml
    /// </summary>
    public partial class TemplatesView : UserControl
    {
        public TemplatesView()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        public string[] BaseTemplates => [.. new TemplateRegistry().Templates.Select(s => s.GetStringValue("FriendlyName"))];
        public string[] Systems => Enum.GetNames(typeof(BootscreenTemplate.Simulator));

        public ObservableCollection<BootscreenTemplate> Templates
        {
            get { return (ObservableCollection<BootscreenTemplate>)GetValue(TemplatesProperty); }
            set { SetValue(TemplatesProperty, value); }
        }

        public static readonly DependencyProperty TemplatesProperty =
            DependencyProperty.Register("Templates", typeof(ObservableCollection<BootscreenTemplate>), typeof(TemplatesView), new PropertyMetadata(new ObservableCollection<BootscreenTemplate>()));

        private void NewPresetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AddPresetButton.IsEnabled = NewPresetComboBox.SelectedIndex != -1;
            if (!AddPresetButton.IsEnabled) return;
            List<string> systems = [.. Systems];
            var baseSimulator = new TemplateRegistry().Templates.First(s => s.GetStringValue("FriendlyName").Equals(NewPresetComboBox.SelectedItem));
            var simulatorType = baseSimulator.GetSimulatorType().ToString();
            NewPresetOsComboBox.SelectedIndex = systems.FindIndex(p => p == simulatorType);
            NewPresetName.Text = baseSimulator.GetStringValue("FriendlyName");
        }

        private void NewPresetName_TextChanged(object sender, TextChangedEventArgs e)
        {
            AddPresetButton.IsEnabled = NewPresetName.Text != null && NewPresetName.Text.Length > 0 && NewPresetComboBox.SelectedIndex != -1;
            AddFromLogoButton.IsEnabled = NewPresetName.Text != null && NewPresetName.Text.Length > 0;
        }

        private void AddPresetButton_Click(object sender, RoutedEventArgs e)
        {
            var newPreset = new TemplateRegistry().Templates[NewPresetComboBox.SelectedIndex];
            newPreset.SetSimulatorType((BootscreenTemplate.Simulator)NewPresetOsComboBox.SelectedIndex);
            newPreset.SetValue("FriendlyName", NewPresetName.Text);
            ((App)Application.Current).TemplateRegistry.Templates.Add(newPreset);
            NewPresetName.Text = "";
            NewPresetOsComboBox.SelectedIndex = -1;
            NewPresetComboBox.SelectedIndex = -1;
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.Templates);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void Remove_Click(object sender, RoutedEventArgs? e)
        {
            if (TemplatesListView.SelectedItems.Count == 0) return;
            ((App)Application.Current).TemplateRegistry.Templates.RemoveAt(TemplatesListView.SelectedIndex);
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.Templates);

            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void RestoreDefaultsButton_Click(object sender, RoutedEventArgs e)
        {
            ((App)Application.Current).TemplateRegistry.InitDefaultTemplates();
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.Templates);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new()
            {
                Filter = "Compressed template file (*.cbst)|*.cbst|Javascript Object Notation (*.json)|*.json",
                Title = "Specify output filename",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            var w = Window.GetWindow(this);
            if (!(sfd.ShowDialog(w) ?? false)) return;
            try
            {
                var isJson = new FileInfo(sfd.FileName).Extension.Equals(".json", StringComparison.InvariantCultureIgnoreCase);
                var serializedJson = Encoding.UTF8.GetBytes(((App)Application.Current).TemplateRegistry.Serialize(isJson));

                if (isJson) // RAW json
                {
                    File.WriteAllBytes(sfd.FileName, serializedJson);
                } else // Brotli compressed JSON
                {
                    using FileStream fs = File.OpenWrite(sfd.FileName);
                    fs.WriteByte(0x87);
                    fs.Write("WBSSPCBST\r\n"u8);
                    fs.WriteByte(0x1A);
                    fs.WriteByte(0x0A);
                    fs.Position = 0x10;
                    fs.Write("VER\0"u8);
                    fs.Write(BitConverter.GetBytes((short)(System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.Major ?? 0)));
                    fs.Write(BitConverter.GetBytes((short)(System.Reflection.Assembly.GetExecutingAssembly().GetName().Version?.Minor ?? 0)));
                    fs.Write("JSON"u8);
                    fs.Write(BitConverter.GetBytes(serializedJson.Length));
                    fs.Write("SHA256\0"u8);
                    fs.Position = 0x48;
                    SHA256 sha = SHA256.Create();
                    MemoryStream ms = new();
                    using (BrotliStream brottli = new(ms, CompressionMode.Compress, true))
                    {
                        brottli.Write(serializedJson, 0, serializedJson.Length);
                    }
                    ms.Position = 0;
                    fs.Write(ms.ToArray());
                    fs.Position = 0x28;
                    ms.Position = 0;
                    fs.Write(await sha.ComputeHashAsync(ms));
                    ms.Close();

                    fs.Close();
                }
                TaskDialogOptions config = new()
                {
                    Owner = w,
                    MainInstruction = "Export presets",
                    Content = "The file was saved successfuly",
                    CustomButtons = ["OK"],
                    MainIcon = TaskDialogIcon.Information
                };

                TaskDialog.Show(config);
            } catch (Exception ex)
            {
                ShowError(w, ex);
            }
        }

        public static void ShowError(Window w, Exception ex, TaskDialogIcon icon = TaskDialogIcon.Error)
        {
            TaskDialogOptions config = new()
            {
                Owner = w,
                MainInstruction = "An error ocurred!",
                Content = ex.Message,
                FooterText = "Source: " + ex.Source,
                CustomButtons = ["OK"],
                MainIcon = icon
            };
            TaskDialog.Show(config);
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new()
            {
                Filter = "All supported configuration file formats (*.cbst, *.json)|*.cbst;*.json|Compressed template file (*.cbst)|*.cbst|Javascript Object Notation (*.json)|*.json",
                Title = "Specify output filename",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            var w = Window.GetWindow(this);
            var dr = ofd.ShowDialog(w);
            if (!(dr ?? false)) return;
            try
            {
                ((App)Application.Current).ImportTemplates(ofd.FileName);
                Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.Templates);
                if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
                TaskDialogOptions config = new()
                {
                    Owner = w,
                    MainInstruction = "Import presets",
                    Content = "The file was loaded successfuly",
                    CustomButtons = ["OK"],
                    MainIcon = TaskDialogIcon.Information
                };
                TaskDialog.Show(config);
            } catch (Exception ex)
            {
                ShowError(w, ex);
            }
        }

        private void TemplatesListView_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Delete && TemplatesListView.SelectedItems.Count > 0)
                Remove_Click(sender, null);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ((App)Application.Current).TemplateRegistry.Templates.Clear();
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.Templates);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void TemplatesListView_CurrentCellChanged(object sender, EventArgs e)
        {
            ((App)Application.Current).TemplateRegistry.Templates.Clear();
            ((App)Application.Current).TemplateRegistry.Templates.AddRange(Templates);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void AddFromLogoButton_Click(object sender, RoutedEventArgs e)
        {

            OpenFileDialog ofd = new()
            {
                Filter = "Windows 9x bootscreen files (*.sys,*.bmp)|*.sys;*.bmp",
                Title = "Import from LOGO.SYS",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            if (ofd.ShowDialog() == true)
            {
                BootscreenTemplate tmp = new BootscreenTemplate(BootscreenTemplate.Simulator.PaletteCycleSimulator, NewPresetName.Text);
                var data = File.ReadAllBytes(ofd.FileName);
                if (BitConverter.ToInt32(data.Skip(0x32).Take(4).ToArray()) == 0) // some patching for early Chicago builds
                {
                    var lastColor = BitConverter.ToUInt32(data.Skip(10).Take(4).ToArray()) - 4;
                    if (data[lastColor] != 0 || data[lastColor + 1] != 0 || data[lastColor + 2] != 0 || data[lastColor + 3] != 0) goto notChicago;
                    tmp.SetValue("Chicago", true);
                    tmp.HideValue("Chicago");
                    tmp.SetValue("Frame delay (ms)", 150);
                    data[0x32] = 0xEB;
                    data[lastColor] = 0xFF;
                    data[lastColor + 2] = 0xFF;
                notChicago:;
                }
                tmp.SetValue("Graphic", data, true);
                ((App)Application.Current).TemplateRegistry.Templates.Add(tmp);
                NewPresetName.Text = "";
                NewPresetOsComboBox.SelectedIndex = -1;
                NewPresetComboBox.SelectedIndex = -1;
                Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.Templates);
                if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
            }
        }
    }
}
