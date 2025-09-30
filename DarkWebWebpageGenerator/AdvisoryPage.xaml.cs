using System;                       // Base types
using System.IO;                    // File and directory handling
using System.IO.Compression;        // Zip file handling
using System.Text;                  // Encoding
using System.Windows.Controls;      // WPF Page
using System.Windows;               // WPF MessageBox
using System.Windows.Forms;         // WinForms SaveFileDialog
using Ionic.Zip;                    // DotNetZip library (NuGet: DotNetZip)
using Microsoft.VisualBasic;        // For Interaction.InputBox
using System.Collections.ObjectModel; // For ObservableCollection
using System.ComponentModel;        // For INotifyPropertyChanged

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for AdvisoryPage.xaml
    /// </summary>
    public partial class AdvisoryPage : Page
    {
        private ObservableCollection<HeadingItem> _headings;

        public AdvisoryPage()
        {
            InitializeComponent();
            _headings = new ObservableCollection<HeadingItem>();
            SectionsPanel.ItemsSource = _headings;
        }

        /// <summary>
        /// Exports the advisory page as HTML, CSS, and JavaScript files inside a ZIP archive.
        /// The HTML file contains Lightning McQueen police ASCII art, links to a CSS file that makes all text bold,
        /// and includes a JavaScript file that shows an alert when the page loads.
        /// </summary>
        public void exportPage()
        {
            try
            {
                // Get the advisory name from the text box
                string advisoryName = AdvisoryNameTextBox.Text;

                // Get headings from the collection
                var headings = new string[_headings.Count];
                for (int i = 0; i < _headings.Count; i++)
                {
                    headings[i] = _headings[i].Text ?? "";
                }

                // Generate HTML, CSS, and JS content using dedicated generators
                string htmlContent = AdvisoryHtmlGenerator.GenerateHtml(advisoryName, headings);
                string cssContent = AdvisoryCssGenerator.GenerateCss();
                string jsContent = AdvisoryJsGenerator.GenerateJs();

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
                        password = Microsoft.VisualBasic.Interaction.InputBox(
                            "Enter a password for the ZIP file:", "ZIP Password", "");
                        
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

                // Delete the temporary files and directory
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

        // Now uses this page's own exportPage instead of ForumPage.
        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            exportPage();
        }

        // Add heading button click handler
        private void AddSectionButton_Click(object sender, RoutedEventArgs e)
        {
            var newHeading = new HeadingItem { Text = "" };
            _headings.Add(newHeading);
        }

        // Move heading up button click handler
        private void MoveSectionUpButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var heading = (HeadingItem)button.DataContext;
            var index = _headings.IndexOf(heading);
            if (index > 0)
            {
                _headings.Move(index, index - 1);
            }
        }

        // Move heading down button click handler
        private void MoveSectionDownButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var heading = (HeadingItem)button.DataContext;
            var index = _headings.IndexOf(heading);
            if (index < _headings.Count - 1)
            {
                _headings.Move(index, index + 1);
            }
        }

        // Delete heading button click handler
        private void DeleteSectionButton_Click(object sender, RoutedEventArgs e)
        {
            var button = (System.Windows.Controls.Button)sender;
            var heading = (HeadingItem)button.DataContext;
            _headings.Remove(heading);
        }
    }

    /// <summary>
    /// Represents a heading item with text that can be bound to UI elements
    /// </summary>
    public class HeadingItem : INotifyPropertyChanged
    {
        private string _text;

        public string Text
        {
            get { return _text; }
            set
            {
                if (_text != value)
                {
                    _text = value;
                    OnPropertyChanged(nameof(Text));
                }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}