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

        public void exportPage()
        {
            // ASCII cartoon character (lightning)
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

            // HTML content with linked CSS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Advisory ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>
<pre>" + asciiArt + @"</pre>
</body>
</html>";

            // Ask user for export location
            var dialog = new SaveFileDialog
            {
                Title = "Export Advisory Page",
                Filter = "Zip Archive (*.zip)|*.zip",
                FileName = "AdvisoryExport.zip"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            string htmlPath = Path.Combine(tempDir, "advisory.html");
            string cssPath = Path.Combine(tempDir, "style.css");

            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            File.WriteAllText(cssPath, string.Empty, Encoding.UTF8);

            // Ask for password
            string password = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter a password for the ZIP file:", "ZIP Password", "");

            using (var zip = new ZipFile())
            {
                zip.Password = password;
                zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                zip.AddFile(htmlPath, "");
                zip.AddFile(cssPath, "");
                zip.Save(dialog.FileName);
            }

            // Clean up temp files
            File.Delete(htmlPath);
            File.Delete(cssPath);
            Directory.Delete(tempDir);

            System.Windows.MessageBox.Show("Exported successfully!", "Export", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        // Click handler for the Export button in Advisory.
        // This intentionally delegates to the existing ForumPage.exportPage method to reuse logic.
        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            new ForumPage().exportPage();
        }
    }
}