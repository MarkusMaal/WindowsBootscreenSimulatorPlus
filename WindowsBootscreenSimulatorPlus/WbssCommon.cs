using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using TaskDialogInterop;
using Color = System.Windows.Media.Color;
using HorizontalAlignment = System.Windows.HorizontalAlignment;
using Image = System.Windows.Controls.Image;
using KeyEventArgs = System.Windows.Input.KeyEventArgs;
using SaveFileDialog = Microsoft.Win32.SaveFileDialog;
using Size = System.Windows.Size;
using TaskDialog = TaskDialogInterop.TaskDialog;
using TaskDialogIcon = TaskDialogInterop.TaskDialogIcon;
using Window = System.Windows.Window;

namespace WindowsBootscreenSimulatorPlus
{
    public abstract class WbssCommon
    {
        private static DateTime NextAllowed = DateTime.Now;
        private static Dictionary<char, bool[,]> letterCache = [];
        private readonly static string NtChars = ResourceTool.GetTextResource("NtChars.txt");
        public static void ResetWindow(Window w, Size size)
        {
            var bck = w.WindowStyle;
            w.WindowStyle = WindowStyle.None;
            w.Width = size.Width;
            w.Height = size.Height;
            w.WindowStyle = bck;
        }

        public static void OneToOne(Window w)
        {
            if (w.ResizeMode == ResizeMode.CanMinimize) return;
            if (w.FindName("VBox") is not Viewbox vb) return;
            if (vb.HorizontalAlignment == HorizontalAlignment.Center)
            {
                vb.Stretch = Stretch.None;
            }
            vb.VerticalAlignment = VerticalAlignment.Stretch;
            vb.HorizontalAlignment = HorizontalAlignment.Stretch;
            vb.MaxWidth = double.PositiveInfinity;
            vb.MaxHeight = double.PositiveInfinity;
            switch (vb.Stretch)
            {
                case Stretch.Fill:
                    if ((w is WinXP) || (w is Win2k))
                    {
                        vb.Stretch = Stretch.None;
                    } else
                    {
                        vb.Stretch = Stretch.UniformToFill;
                        vb.HorizontalAlignment = HorizontalAlignment.Center;
                        vb.VerticalAlignment = VerticalAlignment.Center;
                        if (vb.Child is Grid gr)
                        {
                            vb.MaxWidth = gr.ActualWidth * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleX);
                            vb.MaxHeight = gr.ActualHeight * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleY);
                        }
                        else if (vb.Child is Image img)
                        {
                            vb.MaxWidth = img.ActualWidth * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleX);
                            vb.MaxHeight = img.ActualHeight * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleY);
                        }
                        else if (vb.Child is Viewbox vb2)
                        {
                            vb.MaxWidth = vb2.ActualWidth * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleX);
                            vb.MaxHeight = vb2.ActualHeight * (1.0 / VisualTreeHelper.GetDpi(w).DpiScaleY);
                        }
                    }
                    break;
                case Stretch.None:
                    vb.Stretch = Stretch.Uniform;
                    break;
                case Stretch.Uniform:
                    vb.Stretch = Stretch.Fill;
                    break;
            }
        }

        public static void MouseDoubleClick(Window w)
        {
            if (w.ResizeMode == ResizeMode.CanMinimize) return;
            if (w.WindowStyle == WindowStyle.SingleBorderWindow)
            {
                // fullscreen window
                if (Screen.PrimaryScreen != null)
                {
                    w.Left = Screen.PrimaryScreen.Bounds.Left;
                    w.Top = Screen.PrimaryScreen.Bounds.Top;
                }
                w.WindowStyle = WindowStyle.None;
                w.WindowState = WindowState.Maximized;
                w.SizeToContent = SizeToContent.Manual;
            }
            else
            {
                // restore window
                w.WindowState = WindowState.Normal;
                w.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                w.WindowStyle = WindowStyle.SingleBorderWindow;
                w.ResizeMode = ResizeMode.CanResize;
                if (w.FindName("VBox") is not Viewbox vb) return;
                if (vb.Stretch != Stretch.Fill)
                {
                    if (vb.MaxWidth < double.PositiveInfinity)
                        w.SizeToContent = SizeToContent.WidthAndHeight;
                    else if (w.Height > w.Width)
                        w.SizeToContent = SizeToContent.Width;
                    else
                        w.SizeToContent = SizeToContent.Height;
                }
                MoveToCenter(w);

            }
        }

        /// <summary>
        /// Moves the window to the center of the current screen, also considering dpi.
        /// </summary>
        /// <param name="window"></param>
        /// <exception cref="ArgumentNullException"></exception>

        // Source - https://stackoverflow.com/a/65755995
        // Posted by Konstantin S.
        // Retrieved 2026-12-15, License - CC BY-SA 4.0
        public static void MoveToCenter(Window window)
        {
            window = window ?? throw new ArgumentNullException(nameof(window));

            var helper = new WindowInteropHelper(window);
            var screen = Screen.FromHandle(helper.Handle);
            var area = screen.WorkingArea;

            var source = PresentationSource.FromVisual(window);
            var dpi = source?.CompositionTarget?.TransformFromDevice.M11 ?? 1.0;

            window.Left = dpi * area.Left + (dpi * area.Width - window.Width) / 2;
            window.Top = dpi * area.Top + (dpi * area.Height - window.Height) / 2;
            window.SizeToContent = SizeToContent.Manual;
        }

        public static void CheckKey(Window w, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.F11:
                    MouseDoubleClick(w);
                    break;
                case Key.F9:
                    OneToOne(w);
                    break;
                case Key.F2:
                    if (DateTime.Now < NextAllowed) return;
                    if (w.FindName("VBox") is not Viewbox vb) return;
                    if (vb.Child is not Visual v) return;
                    SaveFileDialog ofd = new()
                    {
                        Filter = $"{Localization.Strings.FileformatPng} (*.png)|*.png",
                        InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                        Title = Localization.Strings.ScreenshotSaveTitle
                    };
                    if (ofd.ShowDialog() != true)
                    {
                        NextAllowed = DateTime.Now + TimeSpan.FromSeconds(1);
                        return;
                    }
                    ScreenShot(ofd.FileName, v);
                    break;
                case Key.Escape:
                case Key.F7:
                    w.Close();
                    break;
            }
        }

        public static void ScreenShot(string saveAs, Visual target)
        {
            Rect bounds = VisualTreeHelper.GetDescendantBounds(target);

            var lastScale = BitmapScalingMode.HighQuality;
            if (target is Grid w)
            {
                if (w.FindName("LogoTest") is Image img)
                {
                    lastScale = RenderOptions.GetBitmapScalingMode(img);
                    RenderOptions.SetBitmapScalingMode(img, BitmapScalingMode.NearestNeighbor);
                }
            }

            RenderTargetBitmap renderTargetBitmap = new((int)bounds.Width, (int)bounds.Height, 96, 96, PixelFormats.Pbgra32);
            renderTargetBitmap.Render(target);

            PngBitmapEncoder png = new();
            png.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
            TaskDialogOptions config;
            try
            {
                using Stream stm = File.Create(saveAs);
                png.Save(stm);
                stm.Close();
                config = new()
                {
                    Owner = Window.GetWindow(target),
                    MainInstruction = Localization.Strings.Success,
                    Content = Localization.Strings.ScreenshotSaveOk,
                    CustomButtons = [Localization.Strings.DialogOK],
                    MainIcon = TaskDialogIcon.Information,
                    Title = Localization.Strings.ProgramName
                };
            } catch (UnauthorizedAccessException)
            {
                Program.LogLine("Failed to take screenshot");
                config = new()
                {
                    Owner = Window.GetWindow(target),
                    MainInstruction = Localization.Strings.ScreenshotFailHeader,
                    Content = Localization.Strings.ErrorsPermission,
                    CustomButtons = [Localization.Strings.DialogOK],
                    MainIcon = TaskDialogIcon.Error
                };
            }
            if (target is Grid grd)
            {
                if (grd.FindName("LogoTest") is Image img)
                {
                    RenderOptions.SetBitmapScalingMode(img, lastScale);
                }
            }
            TaskDialog.Show(config);
            NextAllowed = DateTime.Now + TimeSpan.FromSeconds(1);
        }

        public static BitmapSource? DrawCharacters(Color background, Color foreground, string[] lines, int width, int height, bool doubleHeight = false)
        {
            letterCache.Clear();
            var pixels = new byte[width * height * 3];
            var threadCnt = Math.Min(Environment.ProcessorCount, 4); // a lot of threads can be slower in some cases, 4 threads seems to be a good balance
            var finishFlags = new bool[threadCnt + 1];
            var lineHeight = doubleHeight ? 16 : 8;
            for (int i = 0; i < finishFlags.Length; i++)
            {
                finishFlags[i] = false;
            }
            for (int t = 0; t < threadCnt; t++)
            {
                new Thread(() =>
                {
                    for (int i = 0; i < width * height * 3; i += 3)
                    {
                        if ((i / 3) % threadCnt == t) continue;
                        var rawPixelIdx = (i / 3);
                        var offsetX = (rawPixelIdx % width);
                        var offsetY = (rawPixelIdx / width);
                        var offsetX8 = offsetX % 8;
                        var offsetY8 = offsetY % lineHeight;
                        try
                        {
                            if (offsetY / lineHeight >= lines.Length || offsetX / 8 >= lines[offsetY / lineHeight].Length || !GetLetter(lines[offsetY / lineHeight][offsetX / 8], doubleHeight)![offsetY8, offsetX8])
                            {
                                pixels[i] = background.R;
                                pixels[i + 1] = background.G;
                                pixels[i + 2] = background.B;
                            }
                            else
                            {
                                pixels[i] = foreground.R;
                                pixels[i + 1] = foreground.G;
                                pixels[i + 2] = foreground.B;
                            }
                        } catch (NullReferenceException ex)
                        {
                            Program.LogLine("Error decoding pixel: " + ex.Message);
                            i -= 3;
                            continue;
                        }
                        //if (t == 1) Thread.Sleep(10);
                    }
                    finishFlags[t] = true;
                }).Start();
            }
            while (true)
            {
                var finished = 0;
                foreach (var flg in finishFlags)
                {
                    if (flg) finished++;
                }
                if (finished >= 1) break; // I have no idea why this works or why this value is never above a 1, so I'm not touching this
            }
            try
            {
                return BitmapSource.Create(width, height, 1.0, 1.0, PixelFormats.Rgb24, null, pixels.ToArray(), width * 3);
            } catch (ArgumentException ex)
            {
                Program.LogLine($"Failed to draw characters: {ex.Message}");
                return null;
            }
        }

#pragma warning disable CS0162
        public static bool[,]? GetLetter(char letter, bool win1mode)
        {
            var cHeight = win1mode ? 16 : 8;
            for (int e = 0; e < 20; e++)
            {
                try
                {
                    if (letterCache.TryGetValue(letter, out bool[,]? value1)) return value1;
                }
                catch (InvalidOperationException)
                {
                    Program.LogLine("Cache is corrupt, resetting it - generation will take more time than usual");
                    letterCache = [];
                }
                char originalLetter = letter;
                char[] charset = " ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789:,.+*()[]{}/\\-_!".ToCharArray();
                var rawChars = NtChars;
                if (win1mode)
                {
                    var newChars = "";
                    foreach (var l in rawChars.Split(Environment.NewLine))
                    {
                        newChars += l + Environment.NewLine;
                        newChars += l + Environment.NewLine;
                    }
                    rawChars = newChars;
                }
                bool[,] output = new bool[cHeight, 8];
                var offset = 0;
                var lowerCase = char.IsLower(letter);

                letter = char.ToUpper(letter);
                var found = false;
                for (int i = 0; i < charset.Length; i++)
                {
                    if (charset[i] == letter)
                    {
                        found = true;
                        offset = i;
                        break;
                    }
                }
                if (!found)
                {
                    offset = 0;
                    lowerCase = true;
                }
                for (int i = offset * cHeight; i < offset * cHeight + cHeight; i++)
                {
                    for (int j = 0; j < 8; j++)
                    {
                        output[i - offset * cHeight, j] = rawChars.Split(Environment.NewLine)[i][j + (lowerCase ? 8 : 0)] == '#';
                    }
                }
                try
                {
                    letterCache[originalLetter] = output;
                } catch (InvalidOperationException)
                {
                    Program.LogLine("Cache is corrupt, resetting it - generation will take more time than usual");
                    letterCache = []; // these resets are a workaround for rare cache bugs
                }
                return output; // this line is what the warning surpression is for
            }
            return null;
        }
#pragma warning restore CS0162
    }
}
