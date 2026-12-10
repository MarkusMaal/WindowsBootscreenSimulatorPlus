using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using TaskDialogInterop;
using Application = System.Windows.Application;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsBootscreenSimulatorPlus.Fragments
{
    /// <summary>
    /// Interaction logic for RegEdit.xaml
    /// </summary>
    public partial class RegEdit : UserControl
    {

        public ObservableCollection<BootscreenTemplate> Templates { get; set; } = [];

        public ObservableCollection<string> TemplateNames => [.. Templates.Select(p => p.Name)];

        public RegEdit()
        {
            InitializeComponent();
            this.DataContext = this;
        }

        private void UpdateSelection()
        {
            if (RegistryView == null) return;
            else if (PresetSelector.SelectedIndex == -1)
                RegistryView.ItemsSource = null;
            else if (StringsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Strings;
            else if (ImgsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].ImageData;
            else if (BoolsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Bools;
            else if (IntsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Integers;
            else if (ChoicesRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Choices;
            else if (ColorsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Colors;
            else if (FontsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Fonts;
            else if (ProgsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Progressors;
            else if (BinsRb.IsChecked == true)
                RegistryView.ItemsSource = Templates[PresetSelector.SelectedIndex].Data;
        }

        private void PresetSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateSelection();
        }

        private void BoolsRb_Checked(object sender, RoutedEventArgs e)
        {
            UpdateSelection();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Templates = new ObservableCollection<BootscreenTemplate>(((App)Application.Current).TemplateRegistry.AllTemplates);
            PresetSelector.Items.Clear();
            foreach (var pp in Templates)
                PresetSelector.Items.Add(pp.Name);
            IsEnabled = PresetSelector.Items.Count > 0;
            if (IsEnabled) PresetSelector.SelectedIndex = 0;
        }

        private void DumpButton_Click(object sender, RoutedEventArgs e)
        {
            if (RegistryView == null) return;
            else if (RegistryView.SelectedItems.Count == 0) return;

            SaveFileDialog sfd = new()
            {
                Filter = "Any file (*.*)|*.*",
                Title = "Specify output filename",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)
            };

            if (sfd.ShowDialog(Window.GetWindow(this)) != true) return;

            if (RegistryView.SelectedItem is KeyValuePair<string, string> ks)
                File.WriteAllText(sfd.FileName, ks.Value);
            else if (RegistryView.SelectedItem is KeyValuePair<string, byte[]> kd)
                File.WriteAllBytes(sfd.FileName, kd.Value);
            else if (RegistryView.SelectedItem is KeyValuePair<string, bool> kb)
                File.WriteAllText(sfd.FileName, kb.Value ? "True" : "False");
            else if (RegistryView.SelectedItem is KeyValuePair<string, int> ki)
                File.WriteAllText(sfd.FileName, ki.Value.ToString());
            else if (RegistryView.SelectedItem is KeyValuePair<string, BootscreenTemplate.TemplateChoice> kc)
                File.WriteAllText(sfd.FileName, string.Join(Environment.NewLine, kc.Value.Values));
            else if (RegistryView.SelectedItem is KeyValuePair<string, System.Windows.Media.Color> kCol)
                File.WriteAllText(sfd.FileName, $"ARGB({kCol.Value.A},{kCol.Value.R},{kCol.Value.G},{kCol.Value.B})");
            else if (RegistryView.SelectedItem is KeyValuePair<string, BootscreenTemplate.TemplateFont> kf)
                File.WriteAllText(sfd.FileName, kf.ToString());
            else if (RegistryView.SelectedItem is KeyValuePair<string, int[]> kp)
                File.WriteAllText(sfd.FileName, "[" + string.Join(",", kp.Value.Select(p => p.ToString())) + "]");
            TaskDialogOptions config = new()
            {
                Owner = Window.GetWindow(this),
                MainInstruction = "Export data",
                Content = "The file was saved successfuly",
                CustomButtons = ["OK"],
                MainIcon = TaskDialogIcon.Information
            };

            TaskDialog.Show(config);
        }
    }
}
