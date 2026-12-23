using ICSharpCode.SharpZipLib;
using ICSharpCode.SharpZipLib.Core;
using ICSharpCode.SharpZipLib.Zip;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using TaskDialogInterop;
using static WindowsBootscreenSimulatorPlus.BootscreenTemplate;
using Application = System.Windows.Application;
using OpenFileDialog = Microsoft.Win32.OpenFileDialog;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;
using UserControl = System.Windows.Controls.UserControl;
using ZipFile = ICSharpCode.SharpZipLib.Zip.ZipFile;

namespace WindowsBootscreenSimulatorPlus.Fragments
{
    /// <summary>
    /// Interaction logic for TemplatesView.xaml
    /// </summary>
    public partial class TemplatesView : UserControl
    {

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private extern static bool DestroyIcon(IntPtr handle);

        public TemplatesView()
        {
            InitializeComponent();
            DataContext = this;
        }

        private static readonly TemplateRegistry PrivateRegistry = new(true);
        public static string[] BaseTemplates => [.. PrivateRegistry.AllTemplates.Select(s => s.GetStringValue("FriendlyName"))];
        public static string[] Systems => Enum.GetNames(typeof(Simulator));

        public ObservableCollection<BootscreenTemplate> Templates
        {
            get { return (ObservableCollection<BootscreenTemplate>)GetValue(TemplatesProperty); }
            set { SetValue(TemplatesProperty, value); }
        }

        public static readonly DependencyProperty TemplatesProperty =
            DependencyProperty.Register("Templates", typeof(ObservableCollection<BootscreenTemplate>), typeof(TemplatesView), new PropertyMetadata(new ObservableCollection<BootscreenTemplate>()));

        public static string[] Types { get => UserPreferences.GetEnumValues(typeof(Simulator)); }
        private void NewPresetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            AddPresetButton.IsEnabled = NewPresetComboBox.SelectedIndex != -1;
            if (!AddPresetButton.IsEnabled) return;
            List<string> systems = [.. Systems];
            var baseSimulator = PrivateRegistry.AllTemplates.First(s => s.GetStringValue("FriendlyName").Equals(NewPresetComboBox.SelectedItem));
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
            var newPreset = PrivateRegistry.AllTemplates[NewPresetComboBox.SelectedIndex].Clone();
            newPreset.SetSimulatorType((BootscreenTemplate.Simulator)NewPresetOsComboBox.SelectedIndex);
            newPreset.SetValue("FriendlyName", NewPresetName.Text);
            ((App)Application.Current).TemplateRegistry?.AllTemplates.Add(newPreset);
            NewPresetName.Text = "";
            NewPresetOsComboBox.SelectedIndex = -1;
            NewPresetComboBox.SelectedIndex = -1;
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void Remove_Click(object sender, RoutedEventArgs? e)
        {
            if (TemplatesListView.SelectedItems.Count == 0) return;
            ((App)Application.Current).TemplateRegistry?.AllTemplates.RemoveAt(TemplatesListView.SelectedIndex);
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);

            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void RestoreDefaultsButton_Click(object sender, RoutedEventArgs e)
        {
            RestoreDefaultsButton.IsEnabled = false;
            new Thread(() =>
            {
                ((App)Application.Current).TemplateRegistry?.InitDefaultTemplates();
                Dispatcher.Invoke(() =>
                {
                    Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
                    if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
                    RestoreDefaultsButton.IsEnabled = true;
                });
            }).Start();
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new()
            {
                Filter = $"{Localization.Strings.FileformatCbst} (*.cbst)|*.cbst|{Localization.Strings.FileformatJson} (*.json)|*.json",
                Title = Localization.Strings.OutputFilenameHeader,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            var w = Window.GetWindow(this);
            if (!(sfd.ShowDialog(w) ?? false)) return;
            ExportButton.IsEnabled = false;
            ImportButton.IsEnabled = false;
            var fileName = sfd.FileName;
            new Thread(async () =>
            {
                try
                {
                    var isJson = new FileInfo(fileName).Extension.Equals(".json", StringComparison.InvariantCultureIgnoreCase);
                    var serializedJson = Encoding.UTF8.GetBytes(((App)Application.Current).TemplateRegistry?.Serialize(isJson) ?? "");

                    if (isJson) // RAW json
                    {
                        File.WriteAllBytes(fileName, serializedJson);
                    }
                    else // Brotli compressed JSON
                    {
                        using FileStream fs = File.OpenWrite(fileName);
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
                    Dispatcher.Invoke(() =>
                    {
                        ExportButton.IsEnabled = true;
                        ImportButton.IsEnabled = true;
                        TaskDialogOptions config = new()
                        {
                            Owner = w,
                            MainInstruction = Localization.Strings.TemplatesExport,
                            Content = Localization.Strings.SaveOk,
                            CustomButtons = [Localization.Strings.DialogOK],
                            MainIcon = TaskDialogIcon.Information,
                            Title = Localization.Strings.ProgramName
                        };

                        TaskDialog.Show(config);
                    });
                }
                catch (Exception ex)
                {
                    Program.LogLine($"Export error: {ex.Message}");
                    Dispatcher.Invoke(() =>
                    {
                        ExportButton.IsEnabled = true;
                        ImportButton.IsEnabled = true;
                        ShowError(w, ex);
                    });
                }
            }).Start();
        }

        public static void ShowError(Window? w, Exception ex, TaskDialogIcon icon = TaskDialogIcon.Error)
        {
            TaskDialogOptions config = new()
            {
                Owner = w,
                MainInstruction = Localization.Strings.ErrorGeneric,
                Content = ex.Message,
                FooterText = string.Format(Localization.Strings.ErrorSource, ex.Source),
                CustomButtons = [Localization.Strings.DialogOK],
                MainIcon = icon,
                Title = Localization.Strings.ProgramName
            };
            TaskDialog.Show(config);
        }

        private void ImportButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new()
            {
                Filter = $"{Localization.Strings.FileformatAllSupportedConfig} (*.cbst, *.json)|*.cbst;*.json|{Localization.Strings.FileformatCbst} (*.cbst)|*.cbst|{Localization.Strings.FileformatJson} (*.json)|*.json",
                Title = Localization.Strings.InputFilenameHeader,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            var w = Window.GetWindow(this);
            var dr = ofd.ShowDialog(w);
            if (!(dr ?? false)) return;
            ExportButton.IsEnabled = false;
            ImportButton.IsEnabled = false;
            new Thread(() =>
            {
                try
                {
                    ((App)Application.Current).ImportTemplates(ofd.FileName);
                    Dispatcher.Invoke(() =>
                    {
                        ExportButton.IsEnabled = true;
                        ImportButton.IsEnabled = true;
                        Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
                        if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
                        TaskDialogOptions config = new()
                        {
                            Owner = w,
                            MainInstruction = Localization.Strings.TemplatesImport,
                            Content = Localization.Strings.LoadOk,
                            CustomButtons = [Localization.Strings.DialogOK],
                            MainIcon = TaskDialogIcon.Information,
                            Title = Localization.Strings.ProgramName
                        };
                        TaskDialog.Show(config);
                    });
                }
                catch (Exception ex)
                {
                    Program.LogLine($"Import error: {ex.Message}");
                    Dispatcher.Invoke(() => {
                        ExportButton.IsEnabled = true;
                        ImportButton.IsEnabled = true;
                        ShowError(w, ex);
                    });
                }
        }).Start();
        }

        private void TemplatesListView_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Delete && TemplatesListView.SelectedItems.Count > 0)
                Remove_Click(sender, null);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ((App)Application.Current).TemplateRegistry?.AllTemplates.Clear();
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void TemplatesListView_CurrentCellChanged(object sender, EventArgs e)
        {
            ((App)Application.Current).TemplateRegistry?.AllTemplates.Clear();
            ((App)Application.Current).TemplateRegistry?.AllTemplates.AddRange(Templates);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void AddFromLogoButton_Click(object sender, RoutedEventArgs e)
        {
            if (((App)Application.Current).UserPreferences?.Bools["Enable easter eggs"] ?? false)
            {
                using var ms = new MemoryStream(Properties.Resources.EE);
                ms.Position = 0x7E0;
                var icon = new byte[0x720];
                ms.ReadExactly(icon);
                var iconStr = new MemoryStream(icon);
                Bitmap drBmp = new(iconStr);
                var iconHandle = drBmp.GetHicon();
                var iconObj = Icon.FromHandle(iconHandle);
                ms.Position = 0xC;
                var buffer = new byte[4];
                ms.ReadExactly(buffer);
                var entries = BitConverter.ToInt32(buffer);
                var ok = false;
                for (int i = 0; i < entries; i++)
                {
                    ms.Position = 0x10 + i * 8;
                    buffer = new byte[8];
                    ms.ReadExactly(buffer);
                    var offset = BitConverter.ToInt32([.. buffer.Take(4)]);
                    var size = BitConverter.ToInt32([.. buffer.Skip(4).Take(4)]);
                    ms.Position = offset;
                    buffer = new byte[size];
                    ms.ReadExactly(buffer);
                    using var sInput = new MemoryStream(buffer);
                    using var zf = new ZipFile(sInput);
                    if (string.IsNullOrEmpty(NewPresetName.Text))
                    {
                        iconStr.Close();
                        DestroyIcon(iconHandle);
                        return;
                    }
                    zf.Password = NewPresetName.Text;
                    try
                    {
                        foreach (ZipEntry zipEntry in zf)
                        {
                            var outFile = Path.ChangeExtension(Path.GetTempFileName(), Path.GetExtension(zipEntry.Name));
                            buffer = new byte[4096];

                            using (var zipStream = zf.GetInputStream(zipEntry))
                            using (Stream fsOutput = File.Create(outFile))
                            {
                                StreamUtils.Copy(zipStream, fsOutput, buffer);
                            }

                            TaskDialogOptions config = new()
                            {
                                Owner = Window.GetWindow(this),
                                MainInstruction = Localization.Strings.EgueHeader,
                                Content = Localization.Strings.EgueNotice,
                                CustomButtons = [Localization.Strings.DialogYes, Localization.Strings.DialogNo],
                                Title = Localization.Strings.EgueFoundMe,
                                MainIcon = TaskDialogIcon.Warning,
                                CustomMainIcon = iconObj,
                                AllowDialogCancellation = true
                            };
                            switch (TaskDialog.Show(config).CustomButtonResult)
                            {
                                case 0:
                                    NewPresetName.Text = "";
                                    ((App)Application.Current).ImportTemplates(outFile);
                                    var fst = ((App)Application.Current).TemplateRegistry?.AllTemplates.First();
                                    if (fst != null && fst.GetBoolValue("Beta"))
                                        fst.SetValue("Beta", false);
                                    Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
                                    if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
                                    ok = true;
                                    break;
                                case 1:
                                    break;
                                default:
                                    ok = true;
                                    break;
                            }
                            File.Delete(outFile);
                            break;
                        }
                    }
                    catch (SharpZipBaseException ze)
                    {
                        if (ze.Message.Equals("Invalid password")) goto leaveCatch; // ignore wrong password errors, because nobody cares
                        Program.LogLine($"Zip error: {ze.Message}");
                        Debug.WriteLine("[DEBUG] Zip error: " + ze.Message);
                        if (Debugger.IsAttached)
                            throw;
                    }
                leaveCatch:;
                    sInput.Close();
                }

                ms.Close();
                iconStr.Close();
                DestroyIcon(iconHandle);
                if (ok)
                    return;
            }
            OpenFileDialog ofd = new()
            {
                Filter = $"{Localization.Strings.FileformatAllSupportedBootscreen} (*.sys,*.bmp,*.bootskin)|*.sys;*.bmp;*.bootskin|{Localization.Strings.FileformatLogosys} (*.sys,*.bmp)|*.sys;*.bmp|{Localization.Strings.FileformatBootskin} (*.bootskin)|*.bootskin",
                Title = Localization.Strings.TitleImportBootscreen,
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };
            if (ofd.ShowDialog() == true)
            {
                BootscreenTemplate? tmp = null;
                if (Path.GetExtension(ofd.FileName).Equals(".bmp", StringComparison.InvariantCultureIgnoreCase) || Path.GetExtension(ofd.FileName).Equals(".sys", StringComparison.InvariantCultureIgnoreCase))
                {
                    tmp = new(Simulator.PaletteCycleSimulator, NewPresetName.Text);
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
                } else if (Path.GetExtension(ofd.FileName).Equals(".bootskin", StringComparison.InvariantCultureIgnoreCase))
                {
                    string? delFile = null;
                    tmp = new(Simulator.WindowsXPVista, NewPresetName.Text);
                    ZipArchive archive = System.IO.Compression.ZipFile.OpenRead(ofd.FileName);
                    if (archive.Entries.Any(p => p.Name.EndsWith(".bootskin")))
                    {
                        var tmpFile = Path.GetTempFileName();
                        var recursiveArchiveEntry = archive.Entries.First(p => p.FullName.EndsWith(".bootskin", StringComparison.InvariantCultureIgnoreCase));
                        var recursiveArchiveBuffer = new byte[recursiveArchiveEntry.Length];
                        using Stream rs = recursiveArchiveEntry.Open();
                        rs.ReadExactly(recursiveArchiveBuffer);
                        rs.Close();
                        File.WriteAllBytes(tmpFile, recursiveArchiveBuffer);
                        archive = System.IO.Compression.ZipFile.OpenRead(tmpFile);
                        delFile = tmpFile;
                    }
                    if (File.Exists(delFile)) {
                        File.Delete(delFile);
                    }
                    var iniFile = archive.Entries.First(p => p.FullName.EndsWith("bootskin.ini", StringComparison.InvariantCultureIgnoreCase)).Open();
                    using StreamReader r = new(iniFile);
                    var iniContent = r.ReadToEnd();
                    var screenFile = "";
                    var progressFile = "";
                    var progressX = 0;
                    var progressY = 0;
                    var progressWidth = 0;
                    foreach (var line in iniContent.Split(Environment.NewLine))
                    {
                        var lineTokens = line.Replace(" = ", "=").Split('=');
                        switch (lineTokens[0].ToLower())
                        {
                            case "screen":
                                screenFile = lineTokens[1].Trim('"').Trim();
                                break;
                            case "progressbar":
                                progressFile = lineTokens[1].Trim('"').Trim();
                                break;
                            case "progressbarx":
                                progressX = int.Parse(lineTokens[1].Trim('"').Trim());
                                break;
                            case "progressbary":
                                progressY = int.Parse(lineTokens[1].Trim('"').Trim());
                                break;
                            case "progressbarwidth":
                                progressWidth = int.Parse(lineTokens[1].Trim('"').Trim());
                                break;
                        }
                    }
                    var screenFileEntry = archive.Entries.First(p => p.FullName.EndsWith(screenFile, StringComparison.InvariantCultureIgnoreCase));
                    var progressFileEntry = archive.Entries.First(p => p.FullName.EndsWith(progressFile, StringComparison.InvariantCultureIgnoreCase));
                    var screenFileBuffer = new byte[screenFileEntry.Length];
                    var progressFileBuffer = new byte[progressFileEntry.Length];
                    using Stream s = screenFileEntry.Open();
                    s.ReadExactly(screenFileBuffer);
                    s.Close();
                    using Stream ps = progressFileEntry.Open();
                    ps.ReadExactly(progressFileBuffer);
                    s.Close();
                    r.Close();
                    archive.Dispose();
                    tmp.SetValue("Graphic", screenFileBuffer, true);
                    if (!string.IsNullOrEmpty(progressFile))
                    {
                        tmp.SetValue("Throbber", progressFileBuffer, true);
                    } else
                    {
                        tmp.HideValue("Vertical throbber margin");
                        tmp.HideValue("Horizontal throbber margin");
                        tmp.HideValue("Segment count");
                        tmp.HideValue("Throbber frame delay (ms)");
                    }
                    tmp.SetValue("Vertical throbber margin", progressY);
                    tmp.SetValue("Horizontal throbber margin", progressX);
                    tmp.SetValue("Segment count", progressWidth / 8);
                    tmp.SetValue("Simulate Bootskin throbber", true);
                    tmp.SetValue("Simulate fade-in", false);
                }
                if (tmp == null) return;
                ((App)Application.Current).TemplateRegistry?.AllTemplates.Add(tmp);
                NewPresetName.Text = "";
                NewPresetOsComboBox.SelectedIndex = -1;
                NewPresetComboBox.SelectedIndex = -1;
                Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry?.AllTemplates ?? []);
                if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
            }
        }
    }
}
