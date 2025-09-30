using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace DarkWebWebpageGenerator
{
    public partial class MarketplacePage : Page
    {
        private ObservableCollection<Listing> _listings;
        public ICommand UploadImageCommand { get; }

        public MarketplacePage()
        {
            InitializeComponent();
            _listings = new ObservableCollection<Listing>();
            ListingsPanel.ItemsSource = _listings;
            UploadImageCommand = new RelayCommand<Listing>(UploadImage);
            this.DataContext = this;
        }

        private bool ValidateAll()
        {
            bool ok = true;
            foreach (var l in _listings)
            {
                string[] props = { "ItemTitle", "Category", "SubCategory", "Description", "SellerName", "SourceCountry", "DestinationCountry", "Price" };
                foreach (var p in props)
                {
                    var err = (l as IDataErrorInfo)[p];
                    if (!string.IsNullOrEmpty(err))
                        ok = false;
                }
                l.IsValid = ok;
            }
            return ok;
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateAll())
            {
                System.Windows.MessageBox.Show(
                    "Please fix the highlighted errors before exporting.",
                    "Validation",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            exportPage();
        }

        public void exportPage()
        {
            try
            {
                string asciiArt = @"
                  _________________
              _.-'_____  _________ _`.
            .` ,'      ||         | `.`.
          .` ,'        ||         |   `.`.
        .`  /          ||         |  ,' ] `....___
      _`__.'''''''''''''''''''''''`''''''''|..___ `-.._
    .'                  [='                '     `'-.._`.
 ,:/.'''''''''''''''''''|''''''''''''''''''|'''''''''''\'
  //||    _..._         |                  '    _..._  |)|
 /|//   ,',---.`.       |                  |  .',---.`.\>|
(':/   //' .-. `\\      \_________________/  '/' .-. `\\|_)
 `-...'||  '-'  ||________,,,,,,,,,,,,,,,__.'||  '-'  ||-'
       '.'.___.','                           '.'.___.','
  LGB    '-.m.-'                               '-.m.-'
";
                string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Marketplace ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
    <script src='script.js'></script>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>
<pre>" + asciiArt + @"</pre>
</body>
</html>";

                string cssContent = @"body, pre {
    font-weight: bold;
}";
                string jsContent = @"window.onload = function() {
    alert('Welcome to the Marketplace ASCII Art page!');
};";

                var dialog = new SaveFileDialog
                {
                    Title = "Export Marketplace Page",
                    Filter = "Zip Archive (*.zip)|*.zip",
                    FileName = "MarketplaceExport.zip"
                };
                if (dialog.ShowDialog() != DialogResult.OK) return;

                string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);

                string htmlPath = Path.Combine(tempDir, "marketplace.html");
                string cssPath = Path.Combine(tempDir, "style.css");
                string jsPath = Path.Combine(tempDir, "script.js");

                File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
                File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
                File.WriteAllText(jsPath, jsContent, Encoding.UTF8);

                // Ask user if they want password protection
                var passwordResult = System.Windows.MessageBox.Show(
                    "Would you like to password protect the ZIP file?",
                    "Password Protection",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                string password = "";
                if (passwordResult == MessageBoxResult.Yes)
                {
                    // Keep asking for password until user provides a valid one or cancels
                    while (true)
                    {
                        // Prompt user for ZIP password
                        password = Interaction.InputBox("Enter a password for the ZIP file:", "ZIP Password", "");
                        
                        // If user cancels password input, treat as no password
                        if (password == null)
                        {
                            password = "";
                            break;
                        }

                        // Validate password - must contain at least one non-whitespace character
                        if (string.IsNullOrWhiteSpace(password))
                        {
                            var retryResult = System.Windows.MessageBox.Show(
                                "Password cannot be empty or contain only whitespace characters. Please enter a valid password.\n\nWould you like to try again?",
                                "Invalid Password",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Warning);

                            if (retryResult == MessageBoxResult.No)
                            {
                                password = "";
                                break;
                            }
                            // Continue loop to ask for password again
                        }
                        else
                        {
                            // Valid password entered, break the loop
                            break;
                        }
                    }
                }

                // Create ZIP file with or without password protection
                using (var zip = new ZipFile())
                {
                    // Only set password if user chose to and provided one
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        zip.Password = password;
                        zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                    }
                    
                    zip.AddFile(htmlPath, "");
                    zip.AddFile(cssPath, "");
                    zip.AddFile(jsPath, "");
                    zip.Save(dialog.FileName);
                }

                File.Delete(htmlPath);
                File.Delete(cssPath);
                File.Delete(jsPath);
                Directory.Delete(tempDir);

                // Show success message
                string successMessage = !string.IsNullOrWhiteSpace(password) ? 
                    "Exported successfully with password protection!" : 
                    "Exported successfully!";
                
                System.Windows.MessageBox.Show(successMessage, "Export",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Export failed: {ex.Message}", "Export Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddPanelButton_Click(object sender, RoutedEventArgs e)
        {
            var newListing = new Listing { Position = _listings.Count };
            _listings.Add(newListing);
        }

        private void MoveUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var listing = (Listing)button.DataContext;
            var index = _listings.IndexOf(listing);
            if (index > 0)
            {
                _listings.Move(index, index - 1);
                UpdatePositions();
            }
        }

        private void MoveDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var listing = (Listing)button.DataContext;
            var index = _listings.IndexOf(listing);
            if (index < _listings.Count - 1)
            {
                _listings.Move(index, index + 1);
                UpdatePositions();
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var listing = (Listing)button.DataContext;
            _listings.Remove(listing);
            UpdatePositions();
        }

        private void UpdatePositions()
        {
            for (int i = 0; i < _listings.Count; i++)
                _listings[i].Position = i;
        }

        private void UploadImage(Listing listing)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Select Image",
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif"
            };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(dialog.FileName, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    listing.Image = bitmap;
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Failed to load image:\n{ex.Message}",
                        "Image Load", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public class RelayCommand<T> : ICommand
        {
            private readonly Action<T> _execute;
            public RelayCommand(Action<T> execute) => _execute = execute;
            public bool CanExecute(object parameter) => true;
            public void Execute(object parameter) => _execute((T)parameter);
            public event EventHandler CanExecuteChanged { add { } remove { } }
        }
    }

    // Validation rule embedded in the same file to avoid extra files
    public class DecimalValidationRule : ValidationRule
    {
        public bool AllowNegative { get; set; } = false;

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var text = value?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(text))
                return new ValidationResult(false, "Price is required");

            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var d))
                return new ValidationResult(false, "Must be a number");

            if (d <= 0m) // <-- strictly greater than 0
                return new ValidationResult(false, "Must be greater than 0");

            return ValidationResult.ValidResult;
        }
    }
}
