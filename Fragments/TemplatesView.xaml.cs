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

        private void ShowError(Window w, Exception ex)
        {
            TaskDialogOptions config = new()
            {
                Owner = w,
                MainInstruction = "An error ocurred!",
                Content = ex.Message,
                FooterText = "Source: " + ex.Source,
                CustomButtons = ["OK"],
                MainIcon = TaskDialogIcon.Error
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
                string content = "";
                if (new FileInfo(ofd.FileName).Extension.Equals(".json", StringComparison.InvariantCultureIgnoreCase))
                {
                    var fileHandle = File.OpenText(ofd.FileName);
                    content = fileHandle.ReadToEnd();
                    fileHandle.Close();
                } else // Brotli compressed JSON
                {
                    uint jsonLength = 0;
                    short minorVer = 0;
                    short majorVer = 0;
                    using FileStream ofs = File.OpenRead(ofd.FileName);
                    var buffer = new byte[4];
                    ofs.Position = 0x14;
                    ofs.ReadExactly(buffer);
                    majorVer = BitConverter.ToInt16(buffer.Take(2).ToArray());
                    minorVer = BitConverter.ToInt16(buffer.Skip(2).Take(2).ToArray());
                    ofs.Position += 4;
                    ofs.ReadExactly(buffer);
                    jsonLength = BitConverter.ToUInt32(buffer);
                    ofs.Position = 0x28;
                    var offlineSum = new byte[32];
                    ofs.ReadExactly(offlineSum);
                    ofs.Position = 0x48;
                    buffer = new byte[ofs.Length - ofs.Position];
                    ofs.ReadExactly(buffer);
                    var onlineSum = SHA256.HashData(buffer);
                    if (!onlineSum.SequenceEqual(offlineSum))
                    {
                        throw new InvalidDataException("Incorrect SHA256 checksum. The file may be corrupt or created with a newer version of Windows Bootscreen Simulator Plus.\r\n\r\nMinimum version: " + majorVer + "." + minorVer);
                    }
                    if (majorVer > Assembly.GetExecutingAssembly().GetName().Version?.Major)
                    {
                        throw new NotImplementedException("This file was created for a newer version of Windows Bootscreen Simulator Plus and it's incompatible with this release.\r\n\r\nMinimum version: " + majorVer + "." + minorVer);
                    }
                    if (minorVer > Assembly.GetExecutingAssembly().GetName().Version?.Minor)
                    {
                        TaskDialogOptions compWarnConfig = new()
                        {
                            Owner = w,
                            MainInstruction = "Warning",
                            Content = $"The file was created for a newer version of Windows Bootscreen Simulator Plus than you're currently using. You may try to open it, but it will be missing features present in newer versions of Windows Bootscreen Simulator Plus. Are you sure you want to continue?\r\n\r\nMinimum version: {majorVer}.{minorVer}",
                            CommonButtons = TaskDialogCommonButtons.YesNo,
                            MainIcon = TaskDialogIcon.Warning
                        };
                        var res = TaskDialog.Show(compWarnConfig);
                        if (res.Result == TaskDialogSimpleResult.No)
                        {
                            return;
                        }
                    }
                    ofs.Position = 0x48;
                    using (BrotliStream stream = new(ofs, CompressionMode.Decompress))
                    {
                        const int size = 4096;
                        buffer = new byte[size];
                        using MemoryStream memory = new();
                        int count = 0;
                        do
                        {
                            count = stream.Read(buffer, 0, size);
                            if (count > 0) memory.Write(buffer, 0, count);
                        }
                        while (count > 0);
                        content = Encoding.UTF8.GetString(memory.ToArray());
                        memory.Close();
                    }
                    if (content.Length != jsonLength)
                    {
                        throw new InvalidDataException("JSON data length is invalid");
                    }
                    ofs.Close();
                }
                ((App)Application.Current).TemplateRegistry.Deserialize(content);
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
    }
}
