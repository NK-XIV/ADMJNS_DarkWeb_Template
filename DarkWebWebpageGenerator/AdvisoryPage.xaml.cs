using System;                       // Base types
using System.IO;                    // File and directory handling
using System.IO.Compression;        // Zip file handling
using System.Text;                  // Encoding
using System.Windows.Controls;      // WPF Page
using System.Windows;               // WPF MessageBox
using System.Windows.Forms;         // WinForms SaveFileDialog
using Ionic.Zip;                    // DotNetZip library (NuGet: DotNetZip)
using Microsoft.VisualBasic;        // For Interaction.InputBox

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for AdvisoryPage.xaml
    /// </summary>
    public partial class AdvisoryPage : Page
    {
        public AdvisoryPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Exports the advisory page as HTML, CSS, and JavaScript files inside a password-protected ZIP archive.
        /// The HTML file contains Lightning McQueen police ASCII art, links to a CSS file that makes all text bold,
        /// and includes a JavaScript file that shows an alert when the page loads.
        /// </summary>
        public void exportPage()
        {
            // Get the advisory name from the text box
            string advisoryName = AdvisoryNameTextBox.Text;
            if (string.IsNullOrWhiteSpace(advisoryName))
            {
                advisoryName = "Security Advisory";
            }

            // Define ASCII art for the advisory page (Lightning McQueen police car)
            string asciiArt = @"
                       _____________________
    /  .       .      (<$$$$$$>#####<::::::>)
   .      .     .  _/~~~~~~~~~~~~~~~~~~~~~~~~~\_   .       .   .   \
.(          . .  /~                             ~\ . .   .
  ( . .        .~                                 ~.      .         )
           ()\/_____                           _____\/()   .    .  ).
(         .-''      ~~~~~~~~~~~~~~~~~~~~~~~~~~~     ``-.  ...
.  . . .-~              __________________              ~-.  .    /
 .   ..`~~/~~~~~~~~~~~~TTTTTTTTTTTTTTTTTTTT~~~~~~~~~~~~\~~'    . ) .
    . .| | | #### #### || | | | [] | | | || #### #### | | | .
   (   ;__\|___________|++++++++++++++++++|___________|/__;.   .
     .  (~~====___________________________________====~~~)
 ( .  .. \------_____________[ POLICE ]__________-------/ ..  .     )
         .  |      ||         ~~~~~~~~       ||      |
             \_____/                          \_____/
";

            // Build HTML content with advisory name as H1, ASCII art, link to CSS, and include JS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>" + advisoryName + @"</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
    <script src='script.js'></script>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>
<h1 style='color:#fff;text-align:center;font-family:monospace;'>" + advisoryName + @"</h1>
<pre>" + asciiArt + @"</pre>
</body>
</html>";

            // CSS content to make all text bold
            string cssContent = @"body, pre {
    font-weight: bold;
}

h1 {
    font-weight: bold;
    margin-bottom: 30px;
}";

            // JavaScript content: show an alert when the page loads
            string jsContent = @"window.onload = function() {
    alert('Welcome to the Advisory ASCII Art page!');
};";

            // Show a dialog for the user to select where to save the ZIP file
            var dialog = new SaveFileDialog
            {
                Title = "Export Advisory Page",
                Filter = "Zip Archive (*.zip)|*.zip",
                FileName = "AdvisoryExport.zip"
            };

            // If the user cancels, exit the function
            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            // Create a temporary directory to store the files before zipping
            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            // Paths for the HTML, CSS, and JS files
            string htmlPath = Path.Combine(tempDir, "advisory.html");
            string cssPath = Path.Combine(tempDir, "style.css");
            string jsPath = Path.Combine(tempDir, "script.js");

            // Write the HTML, CSS, and JS files to disk
            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
            File.WriteAllText(jsPath, jsContent, Encoding.UTF8);

            // Prompt the user for a password for the ZIP file
            string password = Microsoft.VisualBasic.Interaction.InputBox(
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
            System.Windows.MessageBox.Show("Exported successfully!", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Now uses this page's own exportPage instead of ForumPage.
        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            exportPage();
        }
    }
}