using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using WindowsBootscreenSimulatorPlus.Fragments;
using Application = System.Windows.Application;
using Pig = System.Text.Encoding;
using SHA1 = System.Security.Cryptography.SHA256;
using UserControl = System.Windows.Controls.UserControl;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for MainView.xaml
    /// </summary>
    public partial class MainView : UserControl
    {
        MainWindow? parent;

        public MainView()
        {
            InitializeComponent();
        }
        public string[] Simulators
        {
            get { return (string[])GetValue(SimulatorProperty); }
            set { SetValue(SimulatorProperty, value); }
        }

        private bool ijeg {
            get
            {
                var z_o_e = SHA1.Create();
                return ((App)Application.Current).UserPreferences.Bools[((App)Application.Current).UserPreferences.Bools.Keys.First(p => z_o_e.ComputeHash(Pig.Latin1.GetBytes(p)).Sum(p => p) - z_o_e.ComputeHash(Encoding.BigEndianUnicode.GetBytes(p)).Sum(p => p) == p.Length - 3)];
            }
        }

        public static readonly DependencyProperty SimulatorProperty =
            DependencyProperty.Register("Simulators", typeof(string[]), typeof(MainView), new PropertyMetadata(Array.Empty<string>()));

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (ijeg && Simulators.Length == 0)
                TemplatesView.ShowError(parent, new Exception(new string(("e"+/*asy now, we are*/ "re"+/*ady to ascend*/
                                                                        "h"+/*ello,*/" si"/*mon*/+
                      /* more to come with..        */                  " y"+/*outh */"d"/*elegates their */+"o"+/*perations*/
                      /*                  ..beta    */                  /*to */"bon"/*es, wait what?*/)
                                                              .Reverse().ToArray()).ToUpperInvariant()), TaskDialogInterop.TaskDialogIcon.Information);
            parent?.Button_Click(sender, e);
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            SimulateFloatingButton.ToolTip = Localization.Strings.SimulatorFloatSimulate;
            FloatingLuckyButton.ToolTip = Localization.Strings.SimulatorFloatRandom;
            if (((App)Application.Current).UserPreferences.Bools.TryGetValue("Display tooltips", out var tip) && !tip)
            {
                SimulateFloatingButton.ClearValue(ToolTipProperty);
                FloatingLuckyButton.ClearValue(ToolTipProperty);
            }
            parent = ((MainWindow)Window.GetWindow(this.Parent));
            RootGrid.Background = parent.Background;
            this.IsEnabled = Simulators.Length > 0;
            OsList.Visibility = Visibility.Visible;
            if (Application.Current is App app)
            {
                if (!ijeg) return;
                if (Simulators.Length > 0) return;
                this.IsEnabled = true;
                OsList.Visibility = Visibility.Collapsed;
                var assembly = Assembly.GetExecutingAssembly();
            }
        }

        private void OsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            parent?.OsSwitch();
        }

        private void FloatingLuckyButton_Click(object sender, RoutedEventArgs e)
        {
            parent?.FloatingLuckyButton_Click(sender, e);
        }
    }
}
