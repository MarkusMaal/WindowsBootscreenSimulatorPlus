using MaterialDesignThemes.Wpf;
using System.IO;
using System.Net.Http;
using System.Windows;

namespace WindowsBootscreenSimulatorPlus
{
    /// <summary>
    /// Interaction logic for Updater.xaml
    /// </summary>
    public partial class Updater : Window
    {           
        public required string DownloadUrl { get; init; }
        public bool Result { get; set; }
        public SnackbarMessage? SnackbarMessage { get; set; }
        public Updater()
        {
            InitializeComponent();
            Title = Localization.Strings.TitlesUpdater;
        }

        public void DownloadFile(string urlAddress, string location)
        {
            new Thread(async () =>
            {
                using var client = new HttpClientDownloadWithProgress(urlAddress, location);
                client.ProgressChanged += (totalFileSize, totalBytesDownloaded, progressPercentage) =>
                {
                    Dispatcher.Invoke(() =>
                    {
                        if (!this.IsVisible) return;
                        ProgressLabel.Content = string.Format(Localization.Strings.UpdaterProgress, (int)Math.Round(progressPercentage ?? 0.0, 0));
                        DownloadProgress.Value = progressPercentage ?? 0;
                        if (SnackbarMessage != null)
                            SnackbarMessage.Content = string.Format(Localization.Strings.UpdaterDownloaded, GetFriendlySize(totalBytesDownloaded) + (totalFileSize != null ? "/" + GetFriendlySize(totalFileSize ?? 0) : ""));
                        BottomLabel.Content = string.Format(Localization.Strings.UpdaterDownloaded, GetFriendlySize(totalBytesDownloaded));
                    });
                };
                await client.StartDownload();
                Dispatcher.Invoke(() =>
                {
                    Result = true;
                    Close();
                });
            }).Start();
        }

        private static string GetFriendlySize(long bytes)
        {
            if (bytes > 1048576)
            {
                return $"{Math.Round(bytes / 1048576.0, 2)} MiB";
            } else if (bytes > 1024)
            {
                return $"{Math.Round(bytes/ 1024.0, 2)} kiB";
            } else
            {
                return $"{bytes} B";
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.LogLine("Downloading update");
            DownloadFile(DownloadUrl, "dload.dat");
            if (SnackbarMessage != null)
            {
                WindowState = WindowState.Minimized;
                ShowInTaskbar = false;
            }
        }
    }

    // Source - https://stackoverflow.com/a/43169927
    // Posted by René Sackers, modified by community. See post 'Timeline' for change history
    // Retrieved 2026-12-07, License - CC BY-SA 3.0

    public class HttpClientDownloadWithProgress(string downloadUrl, string destinationFilePath) : IDisposable
    {
        private readonly string _downloadUrl = downloadUrl;
        private readonly string _destinationFilePath = destinationFilePath;

        private HttpClient? _httpClient;

        public delegate void ProgressChangedHandler(long? totalFileSize, long totalBytesDownloaded, double? progressPercentage);

        public event ProgressChangedHandler? ProgressChanged;

        public async Task StartDownload()
        {
            _httpClient = new HttpClient { Timeout = TimeSpan.FromDays(1) };

            using var response = await _httpClient.GetAsync(_downloadUrl, HttpCompletionOption.ResponseHeadersRead);
            await DownloadFileFromHttpResponseMessage(response);
        }

        private async Task DownloadFileFromHttpResponseMessage(HttpResponseMessage response)
        {
            response.EnsureSuccessStatusCode();

            var totalBytes = response.Content.Headers.ContentLength;

            using var contentStream = await response.Content.ReadAsStreamAsync();
            await ProcessContentStream(totalBytes, contentStream);
        }

        private async Task ProcessContentStream(long? totalDownloadSize, Stream contentStream)
        {
            var totalBytesRead = 0L;
            var readCount = 0L;
            var buffer = new byte[8192];
            var isMoreToRead = true;

            using var fileStream = new FileStream(_destinationFilePath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true);
            do
            {
                var bytesRead = await contentStream.ReadAsync(buffer);
                if (bytesRead == 0)
                {
                    isMoreToRead = false;
                    TriggerProgressChanged(totalDownloadSize, totalBytesRead);
                    continue;
                }

                await fileStream.WriteAsync(buffer.AsMemory(0, bytesRead));

                totalBytesRead += bytesRead;
                readCount += 1;

                if (readCount % 100 == 0)
                    TriggerProgressChanged(totalDownloadSize, totalBytesRead);
            }
            while (isMoreToRead);
        }

        private void TriggerProgressChanged(long? totalDownloadSize, long totalBytesRead)
        {
            if (ProgressChanged == null)
                return;

            double? progressPercentage = null;
            if (totalDownloadSize.HasValue)
                progressPercentage = Math.Round((double)totalBytesRead / totalDownloadSize.Value * 100, 2);

            ProgressChanged(totalDownloadSize, totalBytesRead, progressPercentage);
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
            GC.SuppressFinalize(this);
        }
    }

}
