using Ionic.Zip;
using Microsoft.VisualBasic; // For Interaction.InputBox
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for MarketplacePage.xaml
    /// </summary>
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

            // make this page the DataContext for bindings
            this.DataContext = this;
        }

        /// <summary>
        /// Exports the marketplace page as HTML, CSS, and JavaScript files inside a password-protected ZIP archive.
        /// The HTML file contains marketplace-themed ASCII art, links to a CSS file that makes all text bold,
        /// and includes a JavaScript file that shows an alert when the page loads.
        /// </summary>
        public void exportPage()
        {
            
            
            
            
            //start of HTML logic
            
            
            
            
            
            // Marketplace-themed ASCII art to be embedded in the HTML file
            string asciiArt = @"
                  _________________
              _.-'_____  _________ _`.
            .` ,'      ||         | `.`.
          .` ,'        ||         |   `.`.
        .`  /          ||         |  ,' ] `....___
      _`__.'''''''''''''''''''''''`''''''''|..___ `-.._
    .'                  [='                '     `'-.._`.
 ,:/.'''''''''''''''''''|''''''''''''''''''|'''''''''''\'\
  //||    _..._         |                  '    _..._  |)|
 /|//   ,',---.`.       |                  |  .',---.`.\>|
(':/   //' .-. `\\      \_________________/  '/' .-. `\\|_)
 `-...'||  '-'  ||________,,,,,,,,,,,,,,,__.'||  '-'  ||-'
       '.'.___.','                           '.'.___.','
  LGB    '-.m.-'                               '-.m.-'
";

            // Build HTML content with ASCII art, link to CSS, and include JS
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

            // CSS content to make all text bold
            string cssContent = @"body, pre {
    font-weight: bold;
}";

            // JavaScript content: show an alert when the page loads
            string jsContent = @"window.onload = function() {
    alert('Welcome to the Marketplace ASCII Art page!');
};";





            //end of HTML export logic






            // Show a dialog for the user to select where to save the ZIP file
            var dialog = new SaveFileDialog
            {
                Title = "Export Marketplace Page",
                Filter = "Zip Archive (*.zip)|*.zip",
                FileName = "MarketplaceExport.zip"
            };

            // If the user cancels, exit the function
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            // Create a temporary directory to store the files before zipping
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            // Paths for the HTML, CSS, and JS files
            string htmlPath = Path.Combine(tempDir, "marketplace.html");
            string cssPath = Path.Combine(tempDir, "style.css");
            string jsPath = Path.Combine(tempDir, "script.js");

            // Write the HTML, CSS, and JS files to disk
            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
            File.WriteAllText(jsPath, jsContent, Encoding.UTF8);

            // Prompt the user for a password for the ZIP file
            string password = Interaction.InputBox(
                "Enter a password for the ZIP file:", "ZIP Password", "");

            // Create the ZIP file, add the HTML, CSS, and JS, and set password protection
            using (var zip = new ZipFile())
            {
                zip.Password = password;
                zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                zip.AddFile(htmlPath, "");
                zip.AddFile(cssPath, "");
                zip.AddFile(jsPath, "");
                zip.Save(dialog.FileName);
            }

            // Delete the temporary files and directory
            File.Delete(htmlPath);
            File.Delete(cssPath);
            File.Delete(jsPath);
            Directory.Delete(tempDir);

            // Notify the user of success
            System.Windows.MessageBox.Show("Exported successfully!", "Export",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        // Uses this page's own export logic.
        private void ExportButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            exportPage();
        }

        private void AddPanelButton_Click(object sender, RoutedEventArgs e)
        {
            var newListing = new Listing
            {
                Position = _listings.Count
            };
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
            {
                _listings[i].Position = i;
            }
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
                listing.Image = new BitmapImage(new Uri(dialog.FileName));
            }
        }

        // RelayCommand implementation
        public class RelayCommand<T> : ICommand
        {
            private readonly Action<T> _execute;
            public RelayCommand(Action<T> execute) => _execute = execute;
            public bool CanExecute(object parameter) => true;
            public void Execute(object parameter) => _execute((T)parameter);
            public event EventHandler CanExecuteChanged { add { } remove { } }
        }
    }
}