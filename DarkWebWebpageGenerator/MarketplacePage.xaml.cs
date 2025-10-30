// ==========================================================
// File: MarketplacePage.xaml.cs
// Description: Backend logic for the MarketplacePage in the
// Dark Web Webpage Generator. Handles listing management,
// export process, image uploads, and file packaging.
// ==========================================================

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
        // ==========================
        // COLLECTIONS & COMMANDS
        // ==========================
        private ObservableCollection<Listing> _listings; // Holds all product listings on the page
        public ICommand UploadImageCommand { get; }      // Command to trigger image uploads from UI

        // ==========================
        // STATIC CATEGORY MAPPING
        // ==========================
        public static Dictionary<string, List<string>> CategoryMap { get; private set; }

        // ==========================
        // CONSTRUCTOR
        // Initializes categories, bindings, and default listing
        // ==========================
        public MarketplacePage()
        {
            InitializeComponent();
            _listings = new ObservableCollection<Listing>();
            ListingsPanel.ItemsSource = _listings;
            UploadImageCommand = new RelayCommand<Listing>(UploadImage);
            this.DataContext = this;

            // Initialize main category–subcategory mapping
            CategoryMap = new Dictionary<string, List<string>>
            {
                { "Illicit Goods", new List<string> { "Counterfeit Goods", "Other" } },
                { "Digital Contraband", new List<string>
                    {
                        "Stolen Personal Data",
                        "Account Access and Credentials",
                        "Pirated Media and Software"
                    }
                },
                { "Fraud and Financial Instruments", new List<string>
                    {
                        "Counterfeit/Forged Documents",
                        "Fraud Servicing Items",
                        "Payment and Money-Movement Tools"
                    }
                },
                { "Anonymity and Obfuscation Tools", new List<string>
                    {
                        "Financial Obfuscation",
                        "Communication/Anonymity Services"
                    }
                }
            };

            // Start with one empty listing row on load
            _listings.Add(new Listing
            {
                ItemTitle = "",
                Category = "",
                SubCategory = "",
                Price = null,
                Description = "",
            });
        }

        // ==========================================================
        // VALIDATION HANDLING
        // Checks all listing fields for required values before export
        // ==========================================================
        private bool ValidateAll()
        {
            bool ok = true;

            foreach (var l in _listings)
            {
                string[] props = {
                    "ItemTitle", "Category", "SubCategory", "Description",
                    "SellerName", "SourceCountry", "DestinationCountry", "Price"
                };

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

        // ==========================================================
        // EXPORT BUTTON EVENT
        // Triggered by the "Export" button on UI
        // Validates all listings, then runs export logic
        // ==========================================================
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

        // ==========================================================
        // EXPORT FUNCTION
        // Generates an HTML marketplace page and packages all assets
        // (HTML, CSS, JS, images) into a ZIP file.
        // ==========================================================
        public void exportPage()
        {
            try
            {
                // --- Create temp workspace ---
                string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);
                string htmlPath = Path.Combine(tempDir, "marketplace.html");

                // --- Load HTML template ---
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "MarketplaceTemplate.html");
                string htmlTemplate = File.ReadAllText(templatePath);

                // --- Prepare assets folders ---
                string imagesFolder = Path.Combine(tempDir, "images");
                Directory.CreateDirectory(imagesFolder);
                    
                string fallbackSrc = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "NoImage.png");
                string fallbackDest = Path.Combine(imagesFolder, "NoImage.png");
                if (File.Exists(fallbackSrc))
                    File.Copy(fallbackSrc, fallbackDest, true);

                bool includeBanner = AddBannerCheckBox.IsChecked == true;

                // ==========================================================
                // BUILD PRODUCT LISTINGS SECTION
                // Replaces the {{LISTINGS}} placeholder in HTML
                // ==========================================================
                var sbListings = new StringBuilder();

                foreach (var listing in _listings)
                {
                    string safeTitle = System.Net.WebUtility.HtmlEncode(listing.ItemTitle);
                    string safeDesc = System.Net.WebUtility.HtmlEncode(listing.Description);
                    string safeSeller = System.Net.WebUtility.HtmlEncode(listing.SellerName);
                    string safeSrc = System.Net.WebUtility.HtmlEncode(listing.SourceCountry);
                    string safeDst = System.Net.WebUtility.HtmlEncode(listing.DestinationCountry);

                    string imagePath = "images/NoImage.png";
                    string safeAlt = "No Image Available";

                    // --- Save user-uploaded image ---
                    if (listing.Image != null)
                    {
                        var bitmap = listing.Image as BitmapSource;

                        // Step 1: Sanitize filename (remove anything unsafe)
                        string safeName = Regex.Replace(listing.ItemTitle, @"[^a-zA-Z0-9_\- ]", "_");

                        // Step 2: Replace spaces with underscores for neatness
                        safeName = safeName.Replace(" ", "_");

                        // Step 3: Build safe file path
                        string filePath = Path.Combine(imagesFolder, $"{safeName}.png");

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            var encoder = new PngBitmapEncoder();
                            encoder.Frames.Add(BitmapFrame.Create(bitmap));
                            encoder.Save(fileStream);
                        }

                        // Step 4: HTML-encode for safe embedding
                        imagePath = System.Net.WebUtility.HtmlEncode($"images/{safeName}.png");
                        safeAlt = System.Net.WebUtility.HtmlEncode(safeTitle);
                    }

                    // --- Append product row markup ---
                    sbListings.AppendLine($@"
<div class='product-row' 
     data-category='{listing.Category}' 
     data-subcategory='{listing.SubCategory}' 
     data-description='{safeDesc}'>
  <img src='{imagePath}' alt='{safeAlt}' class='product-img'>
  <div class='product-info'>
    <h3 class='item-name'>{safeTitle}</h3>
    <p><strong>Seller:</strong> {safeSeller}</p>
    <p><strong>From:</strong> {safeSrc} | <strong>To:</strong> {safeDst}</p>
    <p><strong>Category:</strong> {listing.Category}</p>
  </div>
  <button class='buy-btn' data-price='{listing.Price} BTC'>Buy Now</button>
</div>");
                }

                // --- Replace placeholder in HTML template ---
                string finalHtml = htmlTemplate.Replace("<!-- {{LISTINGS}} -->", sbListings.ToString());
                File.WriteAllText(htmlPath, finalHtml, Encoding.UTF8);

                // ==========================================================
                // OPTIONAL: EXERCISE BANNERS
                // Adds "EXERCISE EXERCISE" disclaimer if enabled
                // ==========================================================
                string bannerTopHtml = @"
<!-- Exercise Banner - Top -->
<div id='exercise-banner-top'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";

                string bannerBottomHtml = @"
<!-- Exercise Banner - Bottom -->
<div id='exercise-banner-bottom'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";

                if (includeBanner)
                {
                    finalHtml = finalHtml.Replace("<!-- {{BANNER-TOP}} -->", bannerTopHtml);
                    finalHtml = Regex.Replace(finalHtml,
                        @"<body([^>]*)>",
                        "<body$1 class='with-banner'>",
                        RegexOptions.IgnoreCase);
                    finalHtml = finalHtml.Replace("<!-- {{BANNER-BOTTOM}} -->", bannerBottomHtml);
                    File.WriteAllText(htmlPath, finalHtml, Encoding.UTF8);
                }

                // ==========================================================
                // COPY CSS/JS FILES
                // ==========================================================
                string cssFolder = Path.Combine(tempDir, "css");
                string jsFolder = Path.Combine(tempDir, "js");
                Directory.CreateDirectory(cssFolder);
                Directory.CreateDirectory(jsFolder);

                File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "css", "MarketplaceTemplate.css"),
                    Path.Combine(cssFolder, "MarketplaceTemplate.css"), true);
                File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Templates", "js", "MarketplaceTemplate.js"),
                    Path.Combine(jsFolder, "MarketplaceTemplate.js"), true);

                // ==========================================================
                // PROMPT SAVE LOCATION
                // ==========================================================
                var dialog = new SaveFileDialog
                {
                    Title = "Export Marketplace Page",
                    Filter = "Zip Archive (*.zip)|*.zip",
                    FileName = "MarketplaceExport.zip"
                };
                if (dialog.ShowDialog() != DialogResult.OK) return;

                // ==========================================================
                // PASSWORD PROTECTION PROMPT
                // ==========================================================
                var result = System.Windows.MessageBox.Show(
                    "Do you want to password protect the ZIP export?",
                    "Password Protection",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question
                );

                string password = null;

                if (result == MessageBoxResult.Yes)
                {
                    // Prompt until valid password entered
                    while (true)
                    {
                        password = Interaction.InputBox("Enter a password for the ZIP file:", "ZIP Password", "");

                        if (password == null)
                        {
                            System.Windows.MessageBox.Show("Export cancelled.", "Export",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }

                        if (string.IsNullOrWhiteSpace(password))
                        {
                            System.Windows.MessageBox.Show("Password cannot be empty. Please try again.",
                                "Invalid Password", MessageBoxButton.OK, MessageBoxImage.Warning);
                            continue;
                        }
                        break;
                    }
                }

                // ==========================================================
                // ZIP CREATION
                // Packages HTML, CSS, JS, and images into archive
                // ==========================================================
                using (var zip = new ZipFile())
                {
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        zip.Password = password;
                        zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                    }

                    zip.AddFile(htmlPath, "");
                    zip.AddFile(Path.Combine(cssFolder, "MarketplaceTemplate.css"), "css");
                    zip.AddFile(Path.Combine(jsFolder, "MarketplaceTemplate.js"), "js");

                    if (Directory.Exists(imagesFolder))
                    {
                        foreach (var file in Directory.GetFiles(imagesFolder))
                            zip.AddFile(file, "images");
                    }

                    zip.Save(dialog.FileName);
                }

                Directory.Delete(tempDir, true);

                // --- Success message ---
                string bannerStatus = includeBanner ? "with exercise banner" : "without exercise banner";
                string successMessage = !string.IsNullOrWhiteSpace(password)
                    ? $"Exported successfully {bannerStatus} with password protection!"
                    : $"Exported successfully {bannerStatus}!";
                System.Windows.MessageBox.Show(successMessage, "Export",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Export failed: {ex.Message}", "Export Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ==========================================================
        // LIST MANAGEMENT BUTTONS (Add, Move, Delete)
        // ==========================================================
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

        // Updates the order index of all listings after move/delete
        private void UpdatePositions()
        {
            for (int i = 0; i < _listings.Count; i++)
                _listings[i].Position = i;
        }

        // ==========================================================
        // IMAGE UPLOAD HANDLER
        // Opens file dialog and loads selected image as BitmapImage
        // ==========================================================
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

        // ==========================================================
        // REUSABLE COMMAND WRAPPER
        // Allows binding UI buttons to parameterized actions
        // ==========================================================
        public class RelayCommand<T> : ICommand
        {
            private readonly Action<T> _execute;
            public RelayCommand(Action<T> execute) => _execute = execute;
            public bool CanExecute(object parameter) => true;
            public void Execute(object parameter) => _execute((T)parameter);
            public event EventHandler CanExecuteChanged { add { } remove { } }
        }
    }

    // ==========================================================
    // DECIMAL VALIDATION RULE
    // Used for validating Price fields in the listing form
    // ==========================================================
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

            if (d <= 0m)
                return new ValidationResult(false, "Must be greater than 0");

            return ValidationResult.ValidResult;
        }
    }
}
