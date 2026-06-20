using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FileManipulationDemo
{
    public partial class MainWindow : Window
    {
        private readonly string fayidaFile = "fayida.csv";
        private readonly string telecomFile = "telecom.csv";

        // Model for GridView binding
        public record CsvRow(string Id, string Name, string Dept, string Time);

        public MainWindow()
        {
            InitializeComponent();

            // Event Wiring
            BtnReadAll.Click += async (_, __) => await ReadAllCsv();
            BtnReadLine.Click += async (_, __) => await ReadLineCsv();
            BtnWriteCsv.Click += async (_, __) => await WriteCsv();
            BtnAppendCsv.Click += async (_, __) => await AppendCsv();

            BtnReadTelecom.Click += async (_, __) => await ReadTelecomCsv();
            BtnWriteTelecom.Click += async (_, __) => await WriteTelecomCsv();

            BtnLoadImage.Click += async (_, __) => await LoadImage();
            BtnSaveImage.Click += async (_, __) => await SaveImage();
        }

        #region Fayida CSV
        private async Task ReadAllCsv()
        {
            ListViewOutput.Items.Clear();
            if (!File.Exists(fayidaFile)) return;

            string[] lines = await File.ReadAllLinesAsync(fayidaFile, Encoding.UTF8);

            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 4)
                    ListViewOutput.Items.Add(new CsvRow(parts[0], parts[1], parts[2], parts[3]));
            }
        }

        private async Task ReadLineCsv()
        {
            ListViewOutput.Items.Clear();
            if (!File.Exists(fayidaFile)) return;

            using StreamReader reader = new StreamReader(fayidaFile, Encoding.UTF8);
            while (!reader.EndOfStream)
            {
                string? line = await reader.ReadLineAsync();
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length >= 4)
                    ListViewOutput.Items.Add(new CsvRow(parts[0], parts[1], parts[2], parts[3]));
            }
        }

        private async Task WriteCsv()
        {
            var rows = new List<string>
            {
                $"123,አቶ ታደሰ,Computer Science,{DateTime.Now}",
                $"124,አቶ ሀይለ,Information Systems,{DateTime.Now}"
            };
            await File.WriteAllLinesAsync(fayidaFile, rows, Encoding.UTF8);
            await ShowSnackbar("Fayida CSV Written!");
        }

        private async Task AppendCsv()
        {
            string row = $"125,አቶ ማር,Software Engineering,{DateTime.Now}";
            await File.AppendAllTextAsync(fayidaFile, row + Environment.NewLine, Encoding.UTF8);
            await ShowSnackbar("Row Appended!");
        }
        #endregion

        #region Telecom CSV
        private async Task ReadTelecomCsv()
        {
            ListViewOutput.Items.Clear();
            if (!File.Exists(telecomFile)) return;

            string[] lines = await File.ReadAllLinesAsync(telecomFile, Encoding.UTF8);
            foreach (var line in lines)
            {
                var parts = line.Split(',');
                if (parts.Length >= 5)
                    ListViewOutput.Items.Add(new CsvRow(parts[0], parts[1], parts[3], parts[4]));
            }
        }

        private async Task WriteTelecomCsv()
        {
            var rows = new List<string>
            {
                $"001,አቶ ሀይለ,0912345678,Recharge,{DateTime.Now}",
                $"002,አቶ ማር,0923456789,Call,{DateTime.Now}"
            };
            await File.WriteAllLinesAsync(telecomFile, rows, Encoding.UTF8);
            await ShowSnackbar("Telecom CSV Written!");
        }
        #endregion

        #region Multimedia
        private async Task LoadImage()
        {
            var ofd = new OpenFileDialog { Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp" };
            if (ofd.ShowDialog() != true) return;

            try
            {
                byte[] bytes = await File.ReadAllBytesAsync(ofd.FileName);
                if (bytes.Length == 0) throw new InvalidDataException("Invalid image file.");

                using MemoryStream ms = new MemoryStream(bytes);
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = ms;
                bitmap.EndInit();
                bitmap.Freeze();

                ImgPreview.Source = bitmap;
                await ShowSnackbar($"Image Loaded: {bytes.Length} bytes");
            }
            catch (Exception ex)
            {
                await ShowSnackbar("Error loading image: " + ex.Message);
            }
        }

        private async Task SaveImage()
        {
            var sfd = new SaveFileDialog { Filter = "PNG Image|*.png" };
            if (sfd.ShowDialog() != true) return;

            try
            {
                if (ImgPreview.Source is not BitmapImage bitmap)
                {
                    await ShowSnackbar("No image loaded.");
                    return;
                }

                using MemoryStream ms = new MemoryStream();
                PngBitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(bitmap));
                encoder.Save(ms);

                await File.WriteAllBytesAsync(sfd.FileName, ms.ToArray());
                await ShowSnackbar("Image saved!");
            }
            catch (Exception ex)
            {
                await ShowSnackbar("Error saving image: " + ex.Message);
            }
        }
        #endregion

        #region Snackbar
        private async Task ShowSnackbar(string message)
        {
            SnackbarText.Text = message;
            Snackbar.Visibility = Visibility.Visible;
            await Task.Delay(2500);
            Snackbar.Visibility = Visibility.Collapsed;
        }
        #endregion

        #region Dark Mode
        private void DarkMode_On(object sender, RoutedEventArgs e)
        {
            Background = (Brush)Resources["BgDark"];
        }

        private void DarkMode_Off(object sender, RoutedEventArgs e)
        {
            Background = (Brush)Resources["BgLight"];
        }
        #endregion

        #region Demo Mode
        private void EnableDemoMode(object sender, RoutedEventArgs e)
        {
            BtnAppendCsv.Visibility = Visibility.Collapsed;
            BtnWriteTelecom.Visibility = Visibility.Collapsed;
        }

        private void DisableDemoMode(object sender, RoutedEventArgs e)
        {
            BtnAppendCsv.Visibility = Visibility.Visible;
            BtnWriteTelecom.Visibility = Visibility.Visible;
        }
        #endregion
    }
}
