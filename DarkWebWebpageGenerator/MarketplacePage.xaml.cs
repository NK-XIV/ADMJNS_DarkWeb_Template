using Ionic.Zip;
using System;
using System.IO;
using System.Text;
using System.Windows.Controls;
using System.Windows.Forms;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for MarketplacePage.xaml
    /// </summary>
    public partial class MarketplacePage : Page
    {
        public MarketplacePage()
        {
            InitializeComponent();
        }


        public void exportPage()
        {
            // ASCII cartoon character (lightning)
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

        // Click handler for the Export button in Marketplace.
        // This intentionally delegates to the existing ForumPage.exportPage method.
        private void ExportButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            // Use the existing export logic defined in ForumPage
            new ForumPage().exportPage();
        }
    }
}