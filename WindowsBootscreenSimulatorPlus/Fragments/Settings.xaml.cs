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
            var usedLetters = "";
            RootStackPanel.Children.Clear();
            var bwp = new WrapPanel()
            {
            };
            if (up == null) return;
            foreach (var key in up.Bools.Keys)
            {
                var tip = up.Bools["Display tooltips"] ? UserPreferences.GetTooltip(key) : null;
                var tag = UserPreferences.TranslateString(key);
                var mneumonicTag = "";
                for (int i = 0; i < tag.Length; i++)
                {
                    if (!usedLetters.Contains(tag[i]) && !mneumonicTag.Contains('_'))
                    {
                        usedLetters += tag[i];
                        mneumonicTag += "_";
                    }
                    mneumonicTag += tag[i];
                }
                var cb = new CheckBox()
                {
                    IsChecked = up.Bools[key],
                    Content = mneumonicTag,
                    ToolTip = tip
                };
                cb.Checked += (_, _) => up.Bools[key] = cb.IsChecked ?? false;
                cb.Unchecked += (_, _) => up.Bools[key] = cb.IsChecked ?? false;
                if (key == "Hide betas" && Window.GetWindow(this) is MainWindow mw)
                {
                    cb.Checked += (_, _) => mw.Refresh();
                    cb.Unchecked += (_, _) => mw.Refresh();
                }
                if (key == "Save logs")
                {
                    cb.Checked += (_, _) => Program.Log = cb.IsChecked ?? false;
                    cb.Unchecked += (_, _) => Program.Log = cb.IsChecked ?? false;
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
                    var tag = UserPreferences.TranslateString(humanNames[i]);
                    var mneumonicTag = "";
                    for (int j = 0; j < tag.Length; j++)
                    {
                        if (!usedLetters.Contains(tag[j]) && !mneumonicTag.Contains('_'))
                        {
                            usedLetters += tag[j];
                            mneumonicTag += "_";
                        }
                        mneumonicTag += tag[j];
                    }
                    var tip = up.Bools["Display tooltips"] ? UserPreferences.GetTooltip(humanNames[i]) : null;
                    var rb = new RadioButton()
                    {
                        IsChecked = Convert.ToInt32(up.Enums[key]) == i,
                        Content = mneumonicTag,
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
