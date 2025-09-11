using Ionic.Zip;
using System;
using System.IO;
using System.Text;
using System.Windows.Controls;
using System.Windows.Forms;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for ForumPage.xaml
    /// </summary>
    public partial class ForumPage : Page
    {
        public ForumPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Exports the forum page content as HTML, CSS, and JavaScript files inside a password-protected ZIP archive.
        /// The HTML file contains forum ASCII art, links to a CSS file that makes all text bold,
        /// and includes a JavaScript file that shows an alert when the page loads.
        /// </summary>
        public void exportPage()
        {
            // Define ASCII art for the forum page - represents a computer/server rack
            string asciiArt = @"
   ---------------------------.
 `/""""/""""/|""|'|""||""|   ' \.
 /    /    / |__| |__||__|      |
/----------=====================|
| \  /V\  /    _.               |
|()\ \W/ /()   _            _   |
|   \   /     / \          / \  |-( )
=C========C==_| ) |--------| ) _/==] _-{_}_)
 \_\_/__..  \_\_/_ \_\_/ \_\_/__.__.
";

            // Create HTML document with embedded ASCII art, CSS link, and JS include
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Forum ASCII Art</title>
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
    alert('Welcome to the Forum ASCII Art page!');
};";

            // Configure and show save dialog for the ZIP file
            var dialog = new SaveFileDialog
            {
                Title = "Export Forum Page",
                Filter = "Zip Archive (*.zip)|*.zip",
                FileName = "ForumExport.zip"
            };

            // Exit if user cancels the save dialog
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            // Create temporary directory for files before zipping
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            // Define paths for temporary HTML, CSS, and JS files
            string htmlPath = Path.Combine(tempDir, "forum.html");
            string cssPath = Path.Combine(tempDir, "style.css");
            string jsPath = Path.Combine(tempDir, "script.js");

            // Write HTML, CSS, and JS files
            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
            File.WriteAllText(jsPath, jsContent, Encoding.UTF8);

            // Prompt user for ZIP password
            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter a password for the ZIP file:", "ZIP Password", "");

            // Create password-protected ZIP file with AES-256 encryption
            using (var zip = new ZipFile())
            {
                zip.Password = password;
                zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                zip.AddFile(htmlPath, ""); // Add files to ZIP root directory
                zip.AddFile(cssPath, "");
                zip.AddFile(jsPath, "");
                zip.Save(dialog.FileName);
            }

            // Clean up temporary files and directory
            File.Delete(htmlPath);
            File.Delete(cssPath);
            File.Delete(jsPath);
            Directory.Delete(tempDir);

            // Show success message
            System.Windows.MessageBox.Show("Exported successfully!", "Export", 
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        private void ExportButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            exportPage();
        }
    }
}