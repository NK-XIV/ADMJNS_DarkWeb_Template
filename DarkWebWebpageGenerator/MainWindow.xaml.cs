using System;
using System.Windows;
using System.IO;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly string _outputDir;

        public MainWindow()
        {
            InitializeComponent();
            //this needs to ask where to save the files & there should be an option to output a zip file
            _outputDir = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Output");
            if (!Directory.Exists(_outputDir))
                Directory.CreateDirectory(_outputDir);
        }

        private void GenerateMarketplace_Click(object sender, RoutedEventArgs e)
        {
            //navigate to marketplace page when button is clicked
            MainFrame.Navigate(new MarketplacePage());
        }


        private void GenerateForum_Click(object sender, RoutedEventArgs e)
        {
            //navigate to marketplace page when button is clicked
            MainFrame.Navigate(new ForumPage());
        }
        private void GenerateAdvisory_Click(object sender, RoutedEventArgs e)
        {
            //navigate to marketplace page when button is clicked
            MainFrame.Navigate(new AdvisoryPage());
        }

        private void GeneratePage(string type)
        {
            try
            {
                var fileName = $"{type.ToLowerInvariant()}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.html";
                var fullPath = Path.Combine(_outputDir, fileName);
                var html = BuildHtml(type);
                File.WriteAllText(fullPath, html);
                MessageBox.Show($"Generated:\n{fullPath}", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Generation failed:\n" + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string BuildHtml(string type)
        {
            string bodyCore;
            switch (type)
            {
                case "Marketplace":
                    bodyCore = "<h1>Marketplace Listing</h1><p>Sample product/service entries.</p>";
                    break;
                case "Forum":
                    bodyCore = "<h1>Forum Thread</h1><p>Simulated discussion content.</p>";
                    break;
                case "Advisory":
                    bodyCore = "<h1>Security Advisory</h1><p>Advisory summary placeholder.</p>";
                    break;
                default:
                    bodyCore = "<h1>Generated Page</h1><p>Generic content.</p>";
                    break;
            }

            return "<!DOCTYPE html><html><head><meta charset='utf-8'>" +
                   $"<title>{type} Page</title>" +
                   "<style>body{font-family:Arial,Helvetica,sans-serif;background:#111;color:#ddd;padding:20px;}h1{color:#7ab4ff;}</style>" +
                   "</head><body>" +
                   $"<small>Generated UTC: {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}</small>" +
                   bodyCore +
                   "</body></html>";
        }

        private void OpenFolderButton_Click(object sender, RoutedEventArgs e)
        {
            if (Directory.Exists(_outputDir))
                System.Diagnostics.Process.Start("explorer.exe", _outputDir);
            else
                MessageBox.Show("Output folder not found.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e) => Close();
    }
}
