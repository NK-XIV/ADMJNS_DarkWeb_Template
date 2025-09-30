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
using System.Windows.Documents;     // For FlowDocument and text formatting
using System.Collections.Generic;      // Add this using directive at the top
using System.Windows.Media;         // Add this using directive for VisualTreeHelper
using WpfRichTextBox = System.Windows.Controls.RichTextBox; // Alias for WPF RichTextBox

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Interaction logic for AdvisoryPage.xaml
    /// </summary>
    public partial class AdvisoryPage : Page
    {
        public ObservableCollection<AdvisorySection> Sections { get; set; }

        public AdvisoryPage()
        {
            InitializeComponent();
            Sections = new ObservableCollection<AdvisorySection>();
            SectionsPanel.ItemsSource = Sections;
        }

        private void AddSectionButton_Click(object sender, RoutedEventArgs e)
        {
            Sections.Add(new AdvisorySection
            {
                Title = $"Section {Sections.Count + 1}",
                Content = "Enter your content here..."
            });
        }

        private void ContentRichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.RichTextBox richTextBox && richTextBox.DataContext is AdvisorySection section)
            {
                // Extract HTML content from the RichTextBox and store it in the section
                section.Content = ExtractHtmlContentFromRichTextBox(richTextBox);
            }
        }

        /// <summary>
        /// Extracts plain text content from a RichTextBox control
        /// </summary>
        /// <param name="richTextBox">The RichTextBox to extract text from</param>
        /// <returns>Plain text content as string</returns>
        private string ExtractPlainTextFromRichTextBox(System.Windows.Controls.RichTextBox richTextBox)
        {
            try
            {
                var textRange = new TextRange(richTextBox.Document.ContentStart, richTextBox.Document.ContentEnd);
                return textRange.Text?.Trim() ?? "";
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// Extracts HTML content from a RichTextBox control, preserving hyperlinks and basic formatting
        /// </summary>
        /// <param name="richTextBox">The RichTextBox to extract content from</param>
        /// <returns>HTML content as string</returns>
        private string ExtractHtmlContentFromRichTextBox(System.Windows.Controls.RichTextBox richTextBox)
        {
            try
            {
                var document = richTextBox.Document;
                var htmlContent = new StringBuilder();
                
                foreach (Block block in document.Blocks)
                {
                    if (block is Paragraph paragraph)
                    {
                        htmlContent.Append("<p>");
                        
                        foreach (Inline inline in paragraph.Inlines)
                        {
                            if (inline is Hyperlink hyperlink)
                            {
                                string linkText = new TextRange(hyperlink.ContentStart, hyperlink.ContentEnd).Text;
                                string url = hyperlink.NavigateUri?.ToString() ?? "#";
                                htmlContent.Append($"<a href=\"{System.Net.WebUtility.HtmlEncode(url)}\" target=\"_blank\">{System.Net.WebUtility.HtmlEncode(linkText)}</a>");
                            }
                            else if (inline is Run run)
                            {
                                string text = run.Text;
                                
                                // Check for formatting
                                bool isBold = run.FontWeight == FontWeights.Bold;
                                bool isItalic = run.FontStyle == FontStyles.Italic;
                                bool isUnderlined = run.TextDecorations.Contains(TextDecorations.Underline[0]);
                                
                                if (isBold) htmlContent.Append("<strong>");
                                if (isItalic) htmlContent.Append("<em>");
                                if (isUnderlined) htmlContent.Append("<u>");
                                
                                htmlContent.Append(System.Net.WebUtility.HtmlEncode(text));
                                
                                if (isUnderlined) htmlContent.Append("</u>");
                                if (isItalic) htmlContent.Append("</em>");
                                if (isBold) htmlContent.Append("</strong>");
                            }
                            else
                            {
                                // Handle other inline elements as plain text
                                string text = new TextRange(inline.ContentStart, inline.ContentEnd).Text;
                                htmlContent.Append(System.Net.WebUtility.HtmlEncode(text));
                            }
                        }
                        
                        htmlContent.Append("</p>");
                    }
                    else if (block is List list)
                    {
                        bool isOrdered = list.MarkerStyle == TextMarkerStyle.Decimal;
                        htmlContent.Append(isOrdered ? "<ol>" : "<ul>");
                        
                        foreach (ListItem item in list.ListItems)
                        {
                            htmlContent.Append("<li>");
                            foreach (Block itemBlock in item.Blocks)
                            {
                                if (itemBlock is Paragraph itemParagraph)
                                {
                                    foreach (Inline inline in itemParagraph.Inlines)
                                    {
                                        if (inline is Hyperlink hyperlink)
                                        {
                                            string linkText = new TextRange(hyperlink.ContentStart, hyperlink.ContentEnd).Text;
                                            string url = hyperlink.NavigateUri?.ToString() ?? "#";
                                            htmlContent.Append($"<a href=\"{System.Net.WebUtility.HtmlEncode(url)}\" target=\"_blank\">{System.Net.WebUtility.HtmlEncode(linkText)}</a>");
                                        }
                                        else
                                        {
                                            string text = new TextRange(inline.ContentStart, inline.ContentEnd).Text;
                                            htmlContent.Append(System.Net.WebUtility.HtmlEncode(text));
                                        }
                                    }
                                }
                            }
                            htmlContent.Append("</li>");
                        }
                        
                        htmlContent.Append(isOrdered ? "</ol>" : "</ul>");
                    }
                }
                
                return htmlContent.ToString();
            }
            catch
            {
                // Fallback to plain text if HTML extraction fails
                return ExtractPlainTextFromRichTextBox(richTextBox);
            }
        }

        private void MoveSectionUpButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is AdvisorySection section)
            {
                int index = Sections.IndexOf(section);
                if (index > 0)
                {
                    Sections.Move(index, index - 1);
                }
            }
        }

        private void MoveSectionDownButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is AdvisorySection section)
            {
                int index = Sections.IndexOf(section);
                if (index < Sections.Count - 1)
                {
                    Sections.Move(index, index + 1);
                }
            }
        }

        private void DeleteSectionButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is AdvisorySection section)
            {
                Sections.Remove(section);
            }
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            exportPage();
        }

        /// <summary>
        /// Exports the advisory page content as HTML, CSS, and JavaScript files inside a ZIP archive.
        /// Uses the advisory template files and converts sections into HTML content.
        /// Creates proper folder structure: css/ for stylesheets, js/ for scripts.
        /// </summary>
        public void exportPage()
        {
            try
            {
                // Get advisory name from the advisory name textbox or use default
                string advisoryName = !string.IsNullOrWhiteSpace(AdvisoryNameTextBox.Text) 
                    ? AdvisoryNameTextBox.Text 
                    : "Security Advisory";
                
                // Get severity level and status from comboboxes
                string severityLevel = ((ComboBoxItem)SeverityLevelComboBox.SelectedItem)?.Content?.ToString() ?? "Critical";
                string status = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content?.ToString() ?? "Active";
                
                // Check if banner should be included
                bool includeBanner = AddBannerCheckBox.IsChecked == true;
                
                // Update section content from RichTextBoxes before export
                UpdateAllSectionContent();
                
                // Create section data with titles and content
                var sectionData = new List<(string Title, string Content)>(); // FIX: List<T> requires System.Collections.Generic

                foreach (var section in Sections)
                {
                    sectionData.Add((section.Title ?? "", section.Content ?? ""));
                }

                // Generate HTML content using the advisory generators with full content, banner option, severity, and status
                string htmlContent = AdvisoryHtmlGenerator.GenerateHtmlWithContent(advisoryName, sectionData.ToArray(), includeBanner, severityLevel, status);
                
                // Generate CSS content using the CSS generator with banner option
                string cssContent = AdvisoryCssGenerator.GenerateCss(includeBanner);

                // Generate JS content
                string jsContent = AdvisoryJsGenerator.GenerateJs();

                // Configure and show save dialog for the ZIP file
                var dialog = new System.Windows.Forms.SaveFileDialog
                {
                    Title = "Export Advisory Page",
                    Filter = "Zip Archive (*.zip)|*.zip",
                    FileName = "AdvisoryExport.zip"
                };

                // Exit if user cancels the save dialog
                if (dialog.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                    return;

                // Create temporary directory for files before zipping
                string tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
                Directory.CreateDirectory(tempDir);

                // Create subdirectories for proper folder structure
                string cssDir = Path.Combine(tempDir, "css");
                string jsDir = Path.Combine(tempDir, "js");
                Directory.CreateDirectory(cssDir);
                Directory.CreateDirectory(jsDir);

                // Define paths for HTML, CSS, and JS files with proper folder structure
                string htmlPath = Path.Combine(tempDir, "advisory.html");
                string cssPath = Path.Combine(cssDir, "style.css");   // CSS goes in css/ folder
                string jsPath = Path.Combine(jsDir, "script.js");      // JS goes in js/ folder

                // Write HTML, CSS, and JS files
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
                        password = Interaction.InputBox(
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
                    
                    // Add files to ZIP with proper folder structure
                    zip.AddFile(htmlPath, "");                    // HTML in root
                    zip.AddFile(cssPath, "css");                  // CSS in css/ folder
                    zip.AddFile(jsPath, "js");                    // JS in js/ folder
                    
                    zip.Save(dialog.FileName);
                }

                // Clean up temporary files and directories
                File.Delete(htmlPath);
                File.Delete(cssPath);
                File.Delete(jsPath);
                Directory.Delete(cssDir);
                Directory.Delete(jsDir);
                Directory.Delete(tempDir);

                // Show success message
                string successMessage = !string.IsNullOrWhiteSpace(password) ? 
                    "Exported successfully with password protection!" : 
                    "Exported successfully!";
                
                System.Windows.MessageBox.Show(successMessage, "Export",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Export failed: {ex.Message}", "Export Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        // Formatting button event handlers
        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            // Find the focused RichTextBox and apply bold formatting
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                rtb.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
            }
        }

        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                rtb.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Italic);
            }
        }

        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                rtb.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
            }
        }

        private void BulletListButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                // Create a bullet list
                var list = new List(new ListItem(new Paragraph(new Run("Bullet point"))));
                rtb.Document.Blocks.Add(list);
            }
        }

        private void NumberListButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                // Create a numbered list
                var list = new List(new ListItem(new Paragraph(new Run("Numbered point"))))
                {
                    MarkerStyle = TextMarkerStyle.Decimal
                };
                rtb.Document.Blocks.Add(list);
            }
        }

        private void HyperlinkButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                // Prompt user for the URL
                string url = Interaction.InputBox(
                    "Enter the website URL:", 
                    "Create Hyperlink", 
                    "https://example.com");
                    
                if (!string.IsNullOrWhiteSpace(url))
                {
                    // Prompt user for the link text (what will be displayed)
                    string linkText = Interaction.InputBox(
                        "Enter the text to display for the link:", 
                        "Link Display Text", 
                        "Click here");
                        
                    if (!string.IsNullOrWhiteSpace(linkText))
                    {
                        try
                        {
                            // Create the hyperlink with user's URL and text
                            var hyperlink = new Hyperlink(new Run(linkText.Trim()))
                            {
                                NavigateUri = new System.Uri(url.Trim())
                            };
                            
                            // Add click event to open the link in browser
                            hyperlink.RequestNavigate += (s, args) => 
                            {
                                System.Diagnostics.Process.Start(args.Uri.ToString());
                                args.Handled = true;
                            };
                            
                            // Clear any selected text and insert the hyperlink
                            rtb.Selection.Text = "";
                            if (rtb.CaretPosition.Paragraph != null)
                            {
                                rtb.CaretPosition.Paragraph.Inlines.Add(hyperlink);
                            }
                        }
                        catch (UriFormatException)
                        {
                            System.Windows.MessageBox.Show(
                                "Invalid URL format. Please enter a valid URL starting with http:// or https://", 
                                "Error", 
                                MessageBoxButton.OK, 
                                MessageBoxImage.Warning);
                        }
                    }
                }
            }
        }

        private WpfRichTextBox FindFocusedRichTextBox()
        {
            return System.Windows.Input.Keyboard.FocusedElement as WpfRichTextBox;
        }

        /// <summary>
        /// Updates all section content by extracting HTML content from their corresponding RichTextBoxes
        /// </summary>
        private void UpdateAllSectionContent()
        {
            try
            {
                // Find all RichTextBox controls in the SectionsPanel
                var richTextBoxes = FindVisualChildren<System.Windows.Controls.RichTextBox>(SectionsPanel);
                
                foreach (var rtb in richTextBoxes)
                {
                    if (rtb.DataContext is AdvisorySection section)
                    {
                        section.Content = ExtractHtmlContentFromRichTextBox(rtb);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error but don't fail the export
                System.Diagnostics.Debug.WriteLine($"Error updating section content: {ex.Message}");
            }
        }

        /// <summary>
        /// Helper method to find all child controls of a specific type
        /// </summary>
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }
    }
}