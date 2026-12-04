using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using TaskDialogInterop;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Updater.xaml
    /// </summary>
    public partial class Updater : Window
    {
        private WebClient webClient;               // Our WebClient that will be doing the downloading for us
        private readonly Stopwatch sw = new Stopwatch();    // The stopwatch which we will be using to calculate the download speed
        public required string DownloadUrl { get; init; }
        public bool Result { get; set; }
        public Updater()
        {
            InitializeComponent();
        }

        public void DownloadFile(string urlAddress, string location)
        {
            using (webClient = new WebClient())
            {
                webClient.DownloadFileCompleted += new AsyncCompletedEventHandler(Completed);
                webClient.DownloadProgressChanged += new DownloadProgressChangedEventHandler(ProgressChanged);

                // The variable that will be holding the url address (making sure it starts with http://)
                Uri URL = new Uri(urlAddress);

                // Start the stopwatch which we will be using to calculate the download speed
                sw.Start();

                try
                {
                    // Start downloading the file
                    webClient.DownloadFileAsync(URL, location);
                }
                catch (Exception ex) when (!Debugger.IsAttached)
                {
                    TaskDialogOptions config = new()
                    {
                        Owner = this,
                        MainInstruction = "Download failed",
                        Content = ex.Message,
                        CustomButtons = ["OK"],
                        MainIcon = TaskDialogIcon.Error,
                        Title = "Windows Bootscreen Simulator Plus"
                    };
                    TaskDialog.Show(config);
                }
            }
        }

        // The event that will fire whenever the progress of the WebClient is changed
        private void ProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            // Calculate download speed and output it to labelSpeed.
            if (!this.IsVisible)
            {
                return;
            }
            ProgressLabel.Content = string.Format("{0} KB downloaded (Transfer rate: {1} kb/s)", (e.BytesReceived / 1024d).ToString("0.00"), (e.BytesReceived / 1024d / sw.Elapsed.TotalSeconds).ToString("0.00"));

            // Update the progressbar percentage only when the value is not the same.
            DownloadProgress.Value = e.ProgressPercentage;

        }

        // The event that will trigger when the WebClient is completed
        private void Completed(object sender, AsyncCompletedEventArgs e)
        {
            // Reset the stopwatch.
            sw.Reset();
            Result = e.Cancelled != true;
            Close();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DownloadFile(DownloadUrl, "dload.dat");
        }
    }
}
