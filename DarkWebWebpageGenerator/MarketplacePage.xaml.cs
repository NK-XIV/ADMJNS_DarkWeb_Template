using Ionic.Zip;
using System;
using System.IO;
using System.Text;
using System.Windows.Controls;
using System.Windows.Forms;
using Microsoft.VisualBasic; // For Interaction.InputBox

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
            // ASCII art (marketplace themed)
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

            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Marketplace ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>
<pre>" + asciiArt + @"</pre>
</body>
</html>";

            var dialog = new SaveFileDialog
            {
                Title = "Export Marketplace Page",
                Filter = "Zip Archive (*.zip)|*.zip",
                FileName = "MarketplaceExport.zip"
            };

            if (dialog.ShowDialog() != DialogResult.OK)
                return;

            string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
            Directory.CreateDirectory(tempDir);

            string htmlPath = Path.Combine(tempDir, "marketplace.html");
            string cssPath = Path.Combine(tempDir, "style.css");

            File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
            File.WriteAllText(cssPath, string.Empty, Encoding.UTF8);

            string password = Interaction.InputBox(
                "Enter a password for the ZIP file:", "ZIP Password", "");

            using (var zip = new ZipFile())
            {
                zip.Password = password;
                zip.Encryption = EncryptionAlgorithm.WinZipAes256;
                zip.AddFile(htmlPath, "");
                zip.AddFile(cssPath, "");
                zip.Save(dialog.FileName);
            }

            File.Delete(htmlPath);
            File.Delete(cssPath);
            Directory.Delete(tempDir);

            System.Windows.MessageBox.Show("Exported successfully!", "Export",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }

        // Uses this page's own export logic.
        private void ExportButton_Click(object sender, System.Windows.RoutedEventArgs e)
        {
            exportPage();
        }
    }
}