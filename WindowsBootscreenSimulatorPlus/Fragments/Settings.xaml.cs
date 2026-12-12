using System.Windows;
using System.Windows.Controls;
using Application = System.Windows.Application;
using CheckBox = System.Windows.Controls.CheckBox;
using Label = System.Windows.Controls.Label;
using RadioButton = System.Windows.Controls.RadioButton;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsBootscreenSimulatorPlus.Fragments
{
    /// <summary>
    /// Interaction logic for Settings.xaml
    /// </summary>
    public partial class Settings : UserControl
    {
        public Settings()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            var up = ((App)Application.Current).UserPreferences;
            RootStackPanel.Children.Clear();
            var bwp = new WrapPanel()
            {
            };
            foreach (var key in up.Bools.Keys)
            {
                var tip = up.Bools["Display tooltips"] ? UserPreferences.GetTooltip(key) : null;
                var cb = new CheckBox()
                {
                    IsChecked = up.Bools[key],
                    Content = UserPreferences.TranslateString(key),
                    ToolTip = tip
                };
                cb.Checked += (_, _) => up.Bools[key] = cb.IsChecked ?? false;
                cb.Unchecked += (_, _) => up.Bools[key] = cb.IsChecked ?? false;
                if (key == "Hide betas" && Window.GetWindow(this) is MainWindow mw)
                {
                    cb.Checked += (_, _) => mw.Refresh();
                    cb.Unchecked += (_, _) => mw.Refresh();
                }
                bwp.Children.Add(cb);
            }
            RootStackPanel.Children.Add(bwp);
            foreach (var key in up.Enums.Keys)
            {
                var humanNames = UserPreferences.HumanizeEnumValues(up.Enums[key].GetType());
                RootStackPanel.Children.Add(new Label()
                {
                    Content = UserPreferences.TranslateString(key),
                    VerticalAlignment = VerticalAlignment.Center,
                    Foreground = Foreground
                });
                var i = 0;
                var wrapPanel = new WrapPanel();
                foreach (var enumVal in UserPreferences.GetEnumValues(up.Enums[key].GetType()))
                {
                    var tip = up.Bools["Display tooltips"] ? UserPreferences.GetTooltip(humanNames[i]) : null;
                    var rb = new RadioButton()
                    {
                        IsChecked = Convert.ToInt32(up.Enums[key]) == i,
                        Content = UserPreferences.TranslateString(humanNames[i]),
                        ToolTip = tip
                    };
                    var t = up.Enums[key].GetType();
                    var localI = i;
                    rb.Checked += (_, _) =>
                    {
                        up.SetEnumValue(key, localI);
                        UserControl_Loaded(sender, e);
                    };
                    wrapPanel.Children.Add(rb);
                    
                    i++;
                }
                RootStackPanel.Children.Add(wrapPanel);
            }
        }
    }
}
