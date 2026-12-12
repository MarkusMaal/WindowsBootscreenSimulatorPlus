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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Application = System.Windows.Application;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsBootscreenSimulatorPlus.Fragments
{
    /// <summary>
    /// Interaction logic for ProgressTuner.xaml
    /// </summary>
    public partial class ProgressTuner : UserControl
    {
        private BootscreenTemplate? selectedTemplate;
        private string? progressor;
        public ProgressTuner()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Reload();
        }

        private void Reload()
        {
            SelectedProgressTemplate.Items.Clear();
            PresetData.ItemsSource = null;
            if (Application.Current is not App app) return;
            var nm = "";
            foreach (var tmp in app.TemplateRegistry.Templates.Where(p => p.GetAllProgressorKeys().Length > 0))
            {
                nm = tmp.GetStringValue("FriendlyName");
                SelectedProgressTemplate.Items.Add(nm);
            }
            SelectedProgressTemplate.Visibility = Visibility.Visible;
            SelectedPresetLabel.SetValue(Grid.ColumnSpanProperty, 1);
            if (SelectedProgressTemplate.Items.Count > 1)
            {
                SelectedPresetLabel.Content = string.Format(Localization.Strings.ProgressBarsSel, "");
                return;
            }
            SelectedProgressTemplate.Visibility = Visibility.Collapsed;
            SelectedProgressTemplate.SelectedIndex = 0;
            SelectedPresetLabel.SetValue(Grid.ColumnSpanProperty, 2);
            if (SelectedProgressTemplate.Items.Count == 0)
            {
                SelectedPresetLabel.Content = Localization.Strings.ProgressBarsNa;
                return;
            }
            SelectedPresetLabel.Content = string.Format(Localization.Strings.ProgressBarsSel, SelectedProgressTemplate.SelectedItem.ToString());
        }

        private void ReloadSelection()
        {
            if (Application.Current is not App app) return;
            var filteredTemplates = app.TemplateRegistry.Templates.Where(p => p.GetAllProgressorKeys().Length > 0).ToArray();
            selectedTemplate = filteredTemplates[SelectedProgressTemplate.SelectedIndex];
            progressor = selectedTemplate.GetAllProgressorKeys()[0];
            PresetData.ItemsSource = null;
            PresetData.ItemsSource = selectedTemplate.GetProgressorValue(progressor);
            if (Window.GetWindow(this) is MainWindow mw) mw.Refresh();
        }

        private void SelectedProgressTemplate_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (Application.Current is not App app) return;
            if (SelectedProgressTemplate.SelectedIndex.Equals(-1)) return;
            ReloadSelection();
        }

        private void DelKf_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTemplate == null || progressor == null) return;
            if (PresetData.SelectedIndex.Equals(-1)) return;
            selectedTemplate.DelProgressorValue(progressor, PresetData.SelectedIndex);
            PresetData.SelectedIndex = -1;
            EditText.Text = "";
            ReloadSelection();
        }

        private void SetKf_Click(object sender, RoutedEventArgs e)
        {
            if (selectedTemplate == null || progressor == null) return;
            if (!int.TryParse(EditText.Text, out var value)) return;
            if (PresetData.SelectedIndex.Equals(-1))
            {
                selectedTemplate.PushProgressorValue(progressor, value);
            } else
            {
                selectedTemplate.SetProgressorValue(progressor, PresetData.SelectedIndex, value);
            }
            PresetData.SelectedIndex = -1;
            EditText.Text = "";
            ReloadSelection();
        }

        private void PresetData_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (selectedTemplate == null || progressor == null) return;
            if (PresetData.SelectedIndex.Equals(-1)) return;
            EditText.Text = selectedTemplate.GetProgressorValue(progressor)[PresetData.SelectedIndex].ToString();
        }

        private void DeselButton_Click(object sender, RoutedEventArgs e)
        {
            PresetData.SelectedIndex = -1;
        }
    }
}
