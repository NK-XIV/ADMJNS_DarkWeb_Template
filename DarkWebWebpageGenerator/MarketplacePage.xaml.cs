using Ionic.Zip;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace DarkWebWebpageGenerator
{
    public partial class MarketplacePage : Page
    {
        private ObservableCollection<Listing> _listings;
        public ICommand UploadImageCommand { get; }

        public static Dictionary<string, List<string>> CategoryMap { get; private set; }

        public MarketplacePage()
        {
            InitializeComponent();
            _listings = new ObservableCollection<Listing>();
            ListingsPanel.ItemsSource = _listings;
            UploadImageCommand = new RelayCommand<Listing>(UploadImage);
            this.DataContext = this;

            // Initialize dictionary
            CategoryMap = new Dictionary<string, List<string>>
            {
                { "Illicit Goods", new List<string>
                    {
                        "Counterfeit Goods (replica clothing, fake electronics)",
                        "Other"
                    }
                },
                { "Digital Contraband", new List<string>
                    {
                        "Stolen Personal Data (PII databases, leaked records)",
                        "Account Access and Credentials (compromised online accounts)",
                        "Pirated Media and Software (unauthorised copies, cracked software)"
                    }
                },
                { "Fraud and Financial Instruments", new List<string>
                    {
                        "Counterfeit/Forged Documents (IDs, certificates)",
                        "Fraud Servicing Items (scam kits, resume laundering services described for detection)",
                        "Payment and Money-Movement Tools (escrow abuse, mule recruitment)"
                    }
                },
                { "Anonymity and Obfuscation Tools", new List<string>
                    {
                        "Financial Obfuscation (mixers, crypto-mixers)",
                        "Communication/Anonymity Services (VPNs, proxies, anonymous email)"
                    }
                }
            };

            // Start with one empty listing
            _listings.Add(new Listing
            {
                ItemTitle = "",
                Category = "",
                SubCategory = "",
                Price = null,
                Description = "",
            });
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
                string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);

                string htmlPath = Path.Combine(tempDir, "marketplace.html");

                // ---- Load template HTML ----
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "MarketplaceTemplate.html");
                string htmlTemplate = File.ReadAllText(templatePath);

                // ---- Prepare images folder ----
                string imagesFolder = Path.Combine(tempDir, "images");
                Directory.CreateDirectory(imagesFolder);

                // ---- NoImage.png in export folder ----
                bool fallbackCopied = false;

                // Check if banner should be included
                bool includeBanner = AddBannerCheckBox.IsChecked == true;

                // ---- Build product rows ----
                var sbListings = new StringBuilder();
                foreach (var listing in _listings)
                {
                    string imagePath;

                    if (listing.Image != null)
                    {
                        // Save uploaded image
                        var bitmap = listing.Image as BitmapSource;
                        string safeName = string.Join("_", listing.ItemTitle.Split(Path.GetInvalidFileNameChars()));
                        string filePath = Path.Combine(imagesFolder, $"{safeName}.png");

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            var encoder = new PngBitmapEncoder();
                            encoder.Frames.Add(BitmapFrame.Create(bitmap));
                            encoder.Save(fileStream);
                        }

                        imagePath = $"images/{safeName}.png";
                    }
                    else
                    {
                        if (!fallbackCopied)
                        {
                            string fallbackSrc = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "NoImage.png");
                            string fallbackDest = Path.Combine(imagesFolder, "NoImage.png");
                            if (File.Exists(fallbackSrc))
                                File.Copy(fallbackSrc, fallbackDest, true);

                            fallbackCopied = true; // only copy once

                        }
                        imagePath = "images/NoImage.png";
                    }

                    sbListings.AppendLine($@"
<div class='product-row' data-category='{listing.Category}' data-subcategory='{listing.SubCategory}'>
  <img src='{imagePath}' alt='{listing.ItemTitle}' class='product-img'>
  <div class='product-info'>
    <h3 class='item-name'>{listing.ItemTitle}</h3>
    <p><strong>Seller:</strong> {listing.SellerName}</p>
    <p><strong>From:</strong> {listing.SourceCountry} | <strong>To:</strong> {listing.DestinationCountry}</p>
    <p><strong>Category:</strong> {listing.Category}</p>
  </div>
  <button class='buy-btn' data-price='{listing.Price} BTC'>Buy Now</button>
</div>");
                }

                /// ---- Replace placeholder ----
                string finalHtml = htmlTemplate.Replace("<!-- {{LISTINGS}} -->", sbListings.ToString());
                File.WriteAllText(htmlPath, finalHtml, Encoding.UTF8);

                string bannerTopHtml = @"
<!-- Exercise Banner - Top -->
<div id='exercise-banner-top'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>
";
                /// ---- Add banner if needed ---- ///
                if (includeBanner)
                {
                    string bannerTopPlaceholder = "<!-- {{BANNER-TOP}} -->";
                    finalHtml = finalHtml.Replace(bannerTopPlaceholder, bannerTopHtml);
                    // If banner is included, add 'with-banner' class to <body>
                    finalHtml = Regex.Replace(finalHtml,
       @"<body([^>]*)>",
       "<body$1 class='with-banner'>",
       RegexOptions.IgnoreCase);

                    File.WriteAllText(htmlPath, finalHtml, Encoding.UTF8);
                }

                string bannerBottomHtml = @"
<!-- Exercise Banner - Bottom -->
<div id='exercise-banner-bottom'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>
";
                /// ---- Add banner if needed ---- ///
                if (includeBanner)
                {
                    string bannerBottomPlaceholder = "<!-- {{BANNER-BOTTOM}} -->";
                    finalHtml = finalHtml.Replace(bannerBottomPlaceholder, bannerBottomHtml);
                    File.WriteAllText(htmlPath, finalHtml, Encoding.UTF8);
                }

                    // ---- Copy CSS/JS ----
                    string cssFolder = Path.Combine(tempDir, "css");
                    string jsFolder = Path.Combine(tempDir, "js");
                    Directory.CreateDirectory(cssFolder);
                    Directory.CreateDirectory(jsFolder);

                    string cssPath = Path.Combine(cssFolder, "MarketplaceTemplate.css");
                    string jsPath = Path.Combine(jsFolder, "MarketplaceTemplate.js");

                    File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "css", "MarketplaceTemplate.css"), cssPath, true);
                    File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "js", "MarketplaceTemplate.js"), jsPath, true);

                    // ---- SaveFileDialog ----
                    var dialog = new SaveFileDialog
                    {
                        Title = "Export Marketplace Page",
                        Filter = "Zip Archive (*.zip)|*.zip",
                        FileName = "MarketplaceExport.zip"
                    };
                    if (dialog.ShowDialog() != DialogResult.OK) return;

                    // ---- Ask if user wants a password ----
                    var result = System.Windows.MessageBox.Show(
                        "Do you want to password protect the ZIP export?",
                        "Password Protection",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question
                    );

                    string password = null;

                    if (result == MessageBoxResult.Yes)
                    {
                        // Prompt for password
                        while (true)
                        {
                            password = Microsoft.VisualBasic.Interaction.InputBox(
                                "Enter a password for the ZIP file:",
                                "ZIP Password",
                                ""
                            );

                            if (password == null)
                            {
                                // user hit Cancel
                                System.Windows.MessageBox.Show("Export cancelled.", "Export", MessageBoxButton.OK, MessageBoxImage.Warning);
                                return;
                            }

                            if (string.IsNullOrWhiteSpace(password))
                            {
                                System.Windows.MessageBox.Show("Password cannot be empty. Please try again.", "Invalid Password",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                                continue;
                            }

                            break;
                        }
                    }

                    // ---- Always password protected ----
                    using (var zip = new ZipFile())
                    {
                        if (!string.IsNullOrWhiteSpace(password))
                        {
                            zip.Password = password;
                            zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                        }

                        zip.AddFile(htmlPath, "");
                        zip.AddFile(cssPath, "css");
                        zip.AddFile(jsPath, "js");

                        if (Directory.Exists(imagesFolder))
                        {
                            var files = Directory.GetFiles(imagesFolder);
                            foreach (var file in files)
                                zip.AddFile(file, "images");
                        }

                        zip.Save(dialog.FileName);
                    }

                    Directory.Delete(tempDir, true);

                    // Show success message
                    string bannerStatus = includeBanner ? "with exercise banner" : "without exercise banner";
                    string successMessage = !string.IsNullOrWhiteSpace(password) ?
                        $"Exported successfully {bannerStatus} with password protection!" :
                        $"Exported successfully {bannerStatus}!";

                    System.Windows.MessageBox.Show(successMessage, "Export",
                        System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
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
