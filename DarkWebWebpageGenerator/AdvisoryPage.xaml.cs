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
using System.Globalization;
using System.Windows.Data;
using System.Linq; // Add this using directive at the top of the file
using WpfRichTextBox = System.Windows.Controls.RichTextBox; // Alias for WPF RichTextBox
using WpfToolBar = System.Windows.Controls.ToolBar; // Add an explicit using directive for WPF ToolBar

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Boolean to Visibility converter for data binding
    /// </summary>
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public static readonly BooleanToVisibilityConverter Instance = new BooleanToVisibilityConverter();
        public static readonly BooleanToVisibilityConverter InverseInstance = new BooleanToVisibilityConverter { Inverse = true };

        public bool Inverse { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                bool result = Inverse ? !boolValue : boolValue;
                return result ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                bool result = visibility == Visibility.Visible;
                return Inverse ? !result : result;
            }
            return false;
        }
    }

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
                Title = $""
            });
        }

        private void AddContentButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is AdvisorySection section)
            {
                section.ContentItems.Add(new ContentItem
                {
                    Content = "",
                    IsSubHeading = false
                });
            }
        }

        private void AddSubHeadingButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is AdvisorySection section)
            {
                section.ContentItems.Add(new ContentItem
                {
                    SubHeading = "",
                    IsSubHeading = true
                });
            }
        }

        private void MoveContentUpButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is ContentItem contentItem)
            {
                // Find the parent section
                var section = FindParentSection(contentItem);
                if (section != null)
                {
                    int index = section.ContentItems.IndexOf(contentItem);
                    if (index > 0)
                    {
                        section.ContentItems.Move(index, index - 1);
                    }
                }
            }
        }

        private void MoveContentDownButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is ContentItem contentItem)
            {
                // Find the parent section
                var section = FindParentSection(contentItem);
                if (section != null)
                {
                    int index = section.ContentItems.IndexOf(contentItem);
                    if (index < section.ContentItems.Count - 1)
                    {
                        section.ContentItems.Move(index, index + 1);
                    }
                }
            }
        }

        private void DeleteContentButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.Button button && button.DataContext is ContentItem contentItem)
            {
                // Find the parent section
                var section = FindParentSection(contentItem);
                if (section != null)
                {
                    section.ContentItems.Remove(contentItem);
                }
            }
        }

        private AdvisorySection FindParentSection(ContentItem contentItem)
        {
            foreach (var section in Sections)
            {
                if (section.ContentItems.Contains(contentItem))
                {
                    return section;
                }
            }
            return null;
        }

        private void ContentRichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.RichTextBox richTextBox && richTextBox.DataContext is ContentItem contentItem)
            {
                // Extract HTML content from the RichTextBox and store it in the content item
                contentItem.Content = ExtractHtmlContentFromRichTextBox(richTextBox);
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
                                bool isUnderlined = run.TextDecorations != null && run.TextDecorations.Contains(TextDecorations.Underline[0]);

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
                                        else if (inline is Run run)
                                        {
                                            string text = run.Text;

                                            // Check for formatting in list items
                                            bool isBold = run.FontWeight == FontWeights.Bold;
                                            bool isItalic = run.FontStyle == FontStyles.Italic;
                                            bool isUnderlined = run.TextDecorations != null && run.TextDecorations.Contains(TextDecorations.Underline[0]);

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
            // Collect all validation errors
            var validationErrors = new List<string>();
            
            // Validate all fields and collect errors
            ValidateAllFields(validationErrors);
            
            // If there are validation errors, show them all in one message box
            if (validationErrors.Count > 0)
            {
                string errorMessage = "Please fix the following issues before exporting:\n\n";
                for (int i = 0; i < validationErrors.Count; i++)
                {
                    errorMessage += $"• {validationErrors[i]}";
                    if (i < validationErrors.Count - 1)
                        errorMessage += "\n";
                }
                
                System.Windows.MessageBox.Show(
                    errorMessage,
                    "Validation Errors",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                
                // Focus the first field that has an error to help the user
                FocusFirstErrorField(validationErrors);
                return; // Don't proceed with export if validation fails
            }

            exportPage();
        }

        /// <summary>
        /// Validates all required fields and collects error messages
        /// </summary>
        /// <param name="errors">List to collect validation error messages</param>
        private void ValidateAllFields(List<string> errors)
        {
            // Validate Advisory Name
            if (string.IsNullOrWhiteSpace(AdvisoryNameTextBox.Text))
            {
                errors.Add("Advisory Name is required and cannot be empty.");
            }
            
            // Validate Summary
            string summaryText = SummaryTextBox.Text?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(summaryText))
            {
                errors.Add("Summary is required and cannot be empty.");
            }
            else if (summaryText.Length > 1000)
            {
                errors.Add($"Summary is too long ({summaryText.Length} characters). Maximum allowed is 1000 characters.");
            }
            
            // Validate Sections
            ValidateSections(errors);
        }

        /// <summary>
        /// Validates all sections and their content items
        /// </summary>
        /// <param name="errors">List to collect validation error messages</param>
        private void ValidateSections(List<string> errors)
        {
            if (Sections == null || Sections.Count == 0)
            {
                errors.Add("At least one section is required. Please add a section with content.");
                return;
            }
            
            for (int sectionIndex = 0; sectionIndex < Sections.Count; sectionIndex++)
            {
                var section = Sections[sectionIndex];
                int sectionNumber = sectionIndex + 1;
                
                // Validate section title
                if (string.IsNullOrWhiteSpace(section.Title))
                {
                    errors.Add($"Section {sectionNumber}: Section title is required and cannot be empty.");
                }
                
                // Validate section content
                if (section.ContentItems == null || section.ContentItems.Count == 0)
                {
                    errors.Add($"Section {sectionNumber} ('{section.Title?.Trim()}'): Section must contain at least one content item (content, sub-heading, or table).");
                }
                else
                {
                    ValidateContentItems(section, sectionNumber, errors);
                }
            }
        }

        /// <summary>
        /// Validates content items within a section
        /// </summary>
        /// <param name="section">The section to validate</param>
        /// <param name="sectionNumber">The section number for error messages</param>
        /// <param name="errors">List to collect validation error messages</param>
        private void ValidateContentItems(AdvisorySection section, int sectionNumber, List<string> errors)
        {
            bool hasValidContent = false;
            
            for (int contentIndex = 0; contentIndex < section.ContentItems.Count; contentIndex++)
            {
                var contentItem = section.ContentItems[contentIndex];
                int contentNumber = contentIndex + 1;
                string sectionIdentifier = $"Section {sectionNumber} ('{section.Title?.Trim()}'), Item {contentNumber}";
                
                if (contentItem.IsSubHeading)
                {
                    // Validate sub-heading
                    if (string.IsNullOrWhiteSpace(contentItem.SubHeading))
                    {
                        errors.Add($"{sectionIdentifier}: Sub-heading cannot be empty.");
                    }
                    else
                    {
                        hasValidContent = true;
                    }
                }
                else if (contentItem.IsTable)
                {
                    // Validate table
                    if (ValidateTable(contentItem, sectionIdentifier, errors))
                    {
                        hasValidContent = true;
                    }
                }
                else
                {
                    // Validate regular content
                    if (string.IsNullOrWhiteSpace(contentItem.Content) || 
                        IsContentEffectivelyEmpty(contentItem.Content))
                    {
                        errors.Add($"{sectionIdentifier}: Content cannot be empty.");
                    }
                    else
                    {
                        hasValidContent = true;
                    }
                }
            }
            
            // Check if section has any valid content at all
            if (!hasValidContent)
            {
                errors.Add($"Section {sectionNumber} ('{section.Title?.Trim()}'): Section contains only empty content items. Please add meaningful content.");
            }
        }

        /// <summary>
        /// Validates a table content item
        /// </summary>
        /// <param name="contentItem">The table content item to validate</param>
        /// <param name="sectionIdentifier">Identifier for error messages</param>
        /// <param name="errors">List to collect validation error messages</param>
        /// <returns>True if table has valid content, false otherwise</returns>
        private bool ValidateTable(ContentItem contentItem, string sectionIdentifier, List<string> errors)
        {
            if (contentItem.TableData == null || contentItem.TableData.Count == 0)
            {
                errors.Add($"{sectionIdentifier}: Table is empty and must contain data.");
                return false;
            }
            
            bool hasValidData = false;
            int totalEmptyCells = 0;
            int totalCells = 0;
            
            for (int rowIndex = 0; rowIndex < contentItem.TableData.Count; rowIndex++)
            {
                var row = contentItem.TableData[rowIndex];
                if (row == null || row.Count == 0)
                {
                    errors.Add($"{sectionIdentifier}: Table row {rowIndex + 1} is empty.");
                    continue;
                }
                
                for (int colIndex = 0; colIndex < row.Count; colIndex++)
                {
                    totalCells++;
                    var cell = row[colIndex];
                    string cellValue = cell?.Value?.Trim() ?? "";
                    
                    if (string.IsNullOrWhiteSpace(cellValue))
                    {
                        totalEmptyCells++;
                    }
                    else
                    {
                        hasValidData = true;
                    }
                }
            }
            
            // Check if table is completely empty
            if (!hasValidData)
            {
                errors.Add($"{sectionIdentifier}: Table contains no data. Please add content to the table cells.");
                return false;
            }
            
            // Check if table is mostly empty (more than 80% empty cells)
            if (totalCells > 0 && (double)totalEmptyCells / totalCells > 0.8)
            {
                errors.Add($"{sectionIdentifier}: Table appears to be mostly empty ({totalEmptyCells} out of {totalCells} cells are empty). Please complete the table data.");
            }
            
            return true;
        }

        /// <summary>
        /// Checks if content is effectively empty (only contains HTML tags with no meaningful text)
        /// </summary>
        /// <param name="content">The content to check</param>
        /// <returns>True if content is effectively empty</returns>
        private bool IsContentEffectivelyEmpty(string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return true;
            
            // Remove HTML tags and check if there's any meaningful content left
            string plainText = System.Text.RegularExpressions.Regex.Replace(content, "<.*?>", "");
            plainText = plainText.Replace("&nbsp;", " ").Trim();
            
            return string.IsNullOrWhiteSpace(plainText);
        }

        /// <summary>
        /// Converts AdvisorySection objects to AdvisoryItem objects for the home page generator
        /// </summary>
        /// <param name="advisoryName">The advisory name</param>
        /// <param name="severityLevel">The severity level</param>
        /// <param name="status">The status</param>
        /// <param name="publishedDate">The published date</param>
        /// <param name="summary">The summary</param>
        /// <returns>List of AdvisoryItem objects</returns>
        private List<SimpleAdvisoryItem> ConvertToAdvisoryItems(string advisoryName, string severityLevel, string status, DateTime publishedDate, string summary)
        {
            var advisoryItems = new List<SimpleAdvisoryItem>();

            // Create the main advisory item from current form data
            var mainAdvisory = new SimpleAdvisoryItem
            {
                Title = advisoryName,
                Severity = severityLevel.ToLower(),
                Status = status.ToLower(),
                Summary = summary ?? "Security advisory providing detailed information about threats and vulnerabilities.",
                PublishedDate = publishedDate
            };

            advisoryItems.Add(mainAdvisory);

            // Add some sample advisories to demonstrate the list functionality
            advisoryItems.AddRange(AdvisoryHomePageHtmlGenerator.GetDefaultSampleData().Skip(1));

            return advisoryItems;
        }

        /// <summary>
        /// Converts current advisory data to SimpleAdvisoryItem for the home page generator
        /// </summary>
        /// <param name="advisoryName">The advisory name</param>
        /// <param name="severityLevel">The severity level</param>
        /// <param name="status">The status</param>
        /// <param name="publishedDate">The published date</param>
        /// <param name="summary">The summary</param>
        /// <returns>SimpleAdvisoryItem object</returns>
        private SimpleAdvisoryItem ConvertToSimpleAdvisoryItem(string advisoryName, string severityLevel, string status, DateTime publishedDate, string summary)
        {
            return new SimpleAdvisoryItem
            {
                Title = advisoryName,
                Summary = summary ?? "Security advisory providing detailed information about threats and vulnerabilities.",
                Severity = severityLevel.ToLower(),
                Status = status.ToLower(),
                PublishedDate = publishedDate
            };
        }

        /// <summary>
        /// Converts all sections to plain text content
        /// </summary>
        /// <returns>Combined section content as text</returns>
        private string ConvertSectionsToText()
        {
            var content = new StringBuilder();
            foreach (var section in Sections)
            {
                if (!string.IsNullOrWhiteSpace(section.Title))
                {
                    content.AppendLine(section.Title);
                    content.AppendLine();
                }

                foreach (var item in section.ContentItems)
                {
                    if (item.IsSubHeading && !string.IsNullOrWhiteSpace(item.SubHeading))
                    {
                        content.AppendLine(item.SubHeading);
                        content.AppendLine();
                    }
                    else if (!string.IsNullOrWhiteSpace(item.Content))
                    {
                        // Strip HTML tags for plain text content
                        string plainContent = System.Text.RegularExpressions.Regex.Replace(item.Content, "<.*?>", "");
                        content.AppendLine(plainContent);
                        content.AppendLine();
                    }
                }
            }
            return content.ToString();
        }

        /// <summary>
        /// Extracts affected products from section content
        /// </summary>
        /// <returns>List of affected products</returns>
        private List<string> ExtractAffectedProducts()
        {
            var products = new List<string>();
            foreach (var section in Sections)
            {
                if (section.Title?.ToLower().Contains("affected") == true || 
                    section.Title?.ToLower().Contains("product") == true)
                {
                    foreach (var item in section.ContentItems)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Content))
                        {
                            var lines = item.Content.Split('\n', '\r');
                            foreach (var line in lines)
                            {
                                var cleanLine = System.Text.RegularExpressions.Regex.Replace(line, "<.*?>", "").Trim();
                                if (!string.IsNullOrWhiteSpace(cleanLine))
                                {
                                    products.Add(cleanLine);
                                }
                            }
                        }
                    }
                }
            }
            return products.Take(5).ToList(); // Limit to 5 products
        }

        /// <summary>
        /// Extracts CVE IDs from section content
        /// </summary>
        /// <returns>List of CVE IDs</returns>
        private List<string> ExtractCveIds()
        {
            var cveIds = new List<string>();
            var cvePattern = @"CVE-\d{4}-\d{4,}";

            foreach (var section in Sections)
            {
                foreach (var item in section.ContentItems)
                {
                    if (!string.IsNullOrWhiteSpace(item.Content))
                    {
                        var matches = System.Text.RegularExpressions.Regex.Matches(item.Content, cvePattern);
                        foreach (System.Text.RegularExpressions.Match match in matches)
                        {
                            if (!cveIds.Contains(match.Value))
                            {
                                cveIds.Add(match.Value);
                            }
                        }
                    }
                }
            }
            return cveIds;
        }

        /// <summary>
        /// Extracts mitigation steps from section content
        /// </summary>
        /// <returns>Mitigation steps as string</returns>
        private string ExtractMitigationSteps()
        {
            foreach (var section in Sections)
            {
                if (section.Title?.ToLower().Contains("mitigation") == true ||
                    section.Title?.ToLower().Contains("recommendation") == true ||
                    section.Title?.ToLower().Contains("action") == true)
                {
                    var content = new StringBuilder();
                    foreach (var item in section.ContentItems)
                    {
                        if (!string.IsNullOrWhiteSpace(item.Content))
                        {
                            string plainContent = System.Text.RegularExpressions.Regex.Replace(item.Content, "<.*?>", "");
                            content.AppendLine(plainContent.Trim());
                        }
                    }
                    if (content.Length > 0)
                    {
                        return content.ToString().Trim();
                    }
                }
            }
            return "Follow vendor guidance and apply security patches as they become available.";
        }

        /// <summary>
        /// Extracts tags from section titles and content
        /// </summary>
        /// <returns>List of tags</returns>
        private List<string> ExtractTags()
        {
            var tags = new List<string>();
            var commonTags = new[] { "security", "advisory", "patch", "vulnerability", "threat" };

            // Add common tags
            tags.AddRange(commonTags);

            // Add tags based on section titles
            foreach (var section in Sections)
            {
                if (!string.IsNullOrWhiteSpace(section.Title))
                {
                    var titleWords = section.Title.ToLower().Split(' ', '-', '_');
                    foreach (var word in titleWords)
                    {
                        if (word.Length > 3 && !tags.Contains(word))
                        {
                            tags.Add(word);
                        }
                    }
                }
            }

            return tags.Take(10).ToList(); // Limit to 10 tags
        }

        /// <summary>
        /// Sanitizes a string to be safe for use as a filename
        /// </summary>
        /// <param name="input">The input string to sanitize</param>
        /// <returns>A sanitized filename-safe string</returns>
        private static string SanitizeFileName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "advisory";

            // Remove or replace invalid filename characters
            char[] invalidChars = Path.GetInvalidFileNameChars();
            string sanitized = input;

            foreach (char invalidChar in invalidChars)
            {
                sanitized = sanitized.Replace(invalidChar, '_');
            }

            // Also replace some additional problematic characters
            sanitized = sanitized.Replace(' ', '_')
                                 .Replace('#', '_')
                                 .Replace('%', '_')
                                 .Replace('&', '_')
                                 .Replace('{', '_')
                                 .Replace('}', '_')
                                 .Replace('\\', '_')
                                 .Replace('<', '_')
                                 .Replace('>', '_')
                                 .Replace('*', '_')
                                 .Replace('?', '_')
                                 .Replace('/', '_')
                                 .Replace('$', '_')
                                 .Replace('!', '_')
                                 .Replace('\'', '_')
                                 .Replace('"', '_')
                                 .Replace(':', '_')
                                 .Replace('@', '_')
                                 .Replace('+', '_')
                                 .Replace('`', '_')
                                 .Replace('|', '_')
                                 .Replace('=', '_');

            // Remove multiple consecutive underscores
            while (sanitized.Contains("__"))
            {
                sanitized = sanitized.Replace("__", "_");
            }

            // Trim underscores from start and end
            sanitized = sanitized.Trim('_');

            // Ensure the filename isn't too long (Windows has a 255 character limit)
            if (sanitized.Length > 100) // Leave room for extension and path
            {
                sanitized = sanitized.Substring(0, 100).TrimEnd('_');
            }

            // Ensure it's not empty after sanitization
            if (string.IsNullOrWhiteSpace(sanitized))
                return "advisory";

            return sanitized;
        }

        /// <summary>
        /// Exports the advisory page content as HTML, CSS, and JavaScript files inside a ZIP archive.
        /// Uses the advisory template files and converts sections into HTML content.
        /// Creates proper folder structure: css/ for stylesheets, js/ for scripts.
        /// Now includes both individual advisory page and advisory home page with their respective CSS files.
        /// Individual advisory filename is based on the user-provided advisory name.
        /// CSS files are "advisory.css" for individual pages and "style.css" for home page.
        /// </summary>
        public void exportPage()
        {
            try
            {                
                // Get advisory data
                string advisoryName = !string.IsNullOrWhiteSpace(AdvisoryNameTextBox.Text)
                    ? AdvisoryNameTextBox.Text
                    : "Security Advisory";
                DateTime publishedDate = PublishedDatePicker.SelectedDate ?? DateTime.Today;
                string severityLevel = ((ComboBoxItem)SeverityLevelComboBox.SelectedItem)?.Content?.ToString() ?? "Critical";
                string status = ((ComboBoxItem)StatusComboBox.SelectedItem)?.Content?.ToString() ?? "Active";
                string summary = SummaryTextBox.Text?.Trim();
                bool includeBanner = AddBannerCheckBox.IsChecked == true;

                // Update section content from RichTextBoxes and tables before export
                UpdateAllSectionContent();

                // Generate HTML content for individual advisory
                string htmlContent = AdvisoryHtmlGenerator.GenerateHtmlWithSections(advisoryName, Sections, includeBanner, severityLevel, status, publishedDate, summary);

                // Generate simplified Advisory Home Page HTML content
                var mainAdvisory = ConvertToSimpleAdvisoryItem(advisoryName, severityLevel, status, publishedDate, summary);
                var advisoryList = new List<SimpleAdvisoryItem> { mainAdvisory };
                advisoryList.AddRange(AdvisoryHomePageHtmlGenerator.GetDefaultSampleData().Skip(1));
                
                string homePageHtmlContent = AdvisoryHomePageHtmlGenerator.GenerateHtml(advisoryList, includeBanner, "Cyber Security Alerts and Advisories");

                // Generate CSS content using the CSS generators with banner option
                string cssContent = AdvisoryCssGenerator.GenerateCss(includeBanner);        // For individual advisory pages
                string styleCssContent = StyleCssGenerator.GenerateCss(includeBanner);      // For home page

                // Generate JS content
                string jsContent = AdvisoryJsGenerator.GenerateJs();              // For individual advisory pages
                string homeJsContent = HomeJsGenerator.GenerateJs();             // For home page

                // Sanitize the advisory name for use as filename
                string sanitizedAdvisoryName = SanitizeFileName(advisoryName);

                // Configure and show save dialog for the ZIP file
                var dialog = new System.Windows.Forms.SaveFileDialog
                {
                    Title = "Export Advisory Page",
                    Filter = "Zip Archive (*.zip)|*.zip",
                    FileName = $"{sanitizedAdvisoryName}_Export.zip" // Use sanitized advisory name in ZIP filename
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
                string htmlPath = Path.Combine(tempDir, $"{sanitizedAdvisoryName}.html");    // Individual advisory HTML
                string homePageHtmlPath = Path.Combine(tempDir, "index.html");              // Home page HTML
                string cssPath = Path.Combine(cssDir, "advisory.css");                      // CSS for individual advisory pages
                string styleCssPath = Path.Combine(cssDir, "style.css");                   // CSS for home page
                string jsPath = Path.Combine(jsDir, "script.js");                          // JS for individual advisory pages
                string homeJsPath = Path.Combine(jsDir, "home.js");                        // JS for home page

                // Write HTML, CSS, and JS files
                File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
                File.WriteAllText(homePageHtmlPath, homePageHtmlContent, Encoding.UTF8);
                File.WriteAllText(cssPath, cssContent, Encoding.UTF8);
                File.WriteAllText(styleCssPath, styleCssContent, Encoding.UTF8);
                File.WriteAllText(jsPath, jsContent, Encoding.UTF8);
                File.WriteAllText(homeJsPath, homeJsContent, Encoding.UTF8);              // Write home page JS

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

                        // Validating password complexity: at least 8 characters, includes uppercase, lowercase, digit, and special char
                        if (password.Length < 8 ||
                            !password.Any(char.IsUpper) ||
                            !password.Any(char.IsLower) ||
                            !password.Any(char.IsDigit) ||
                            !password.Any(ch => "!@#$%^&*()_+[]{}|;':\",./<>?".Contains(ch)))
                        {
                            var retryResult = System.Windows.MessageBox.Show(
                                "Password must be at least 8 characters long and include upper/lowercase letters, digits, and special characters.\n\nWould you like to try again?",
                                "Invalid Password",
                                MessageBoxButton.YesNo,
                                MessageBoxImage.Warning);

                            if (retryResult == MessageBoxResult.No)
                            {
                                password = ""; // No password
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
                    zip.AddFile(htmlPath, "");                    // Individual advisory HTML in root
                    zip.AddFile(homePageHtmlPath, "");           // Home page HTML in root as index.html
                    zip.AddFile(cssPath, "css");                 // CSS for individual advisory pages
                    zip.AddFile(styleCssPath, "css");           // CSS for home page
                    zip.AddFile(jsPath, "js");                   // JS for individual advisory pages
                    zip.AddFile(homeJsPath, "js");               // JS for home page

                    zip.Save(dialog.FileName);
                }

                // Clean up temporary files and directories
                File.Delete(htmlPath);
                File.Delete(homePageHtmlPath);
                File.Delete(cssPath);
                File.Delete(styleCssPath);
                File.Delete(jsPath);
                File.Delete(homeJsPath);                     // Clean up home page JS
                Directory.Delete(cssDir);
                Directory.Delete(jsDir);
                Directory.Delete(tempDir);

                // Show success message with updated filenames
                string successMessage = !string.IsNullOrWhiteSpace(password) ?
                    $"Exported successfully with password protection!\n\nFiles included:\n- index.html (Advisory Home Page)\n- {sanitizedAdvisoryName}.html (Individual Advisory)\n- css/advisory.css (Individual Page Styles)\n- css/style.css (Home Page Styles)\n- js/script.js" :
                    $"Exported successfully!\n\nFiles included:\n- index.html (Advisory Home Page)\n- {sanitizedAdvisoryName}.html (Individual Advisory)\n- css/advisory.css (Individual Page Styles)\n- css/style.css (Home Page Styles)\n- js/script.js";

                System.Windows.MessageBox.Show(successMessage, "Export",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Export failed: {ex.Message}", "Export Error",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        // Enhanced formatting button event handlers with toggle functionality
        private void BoldButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb && sender is System.Windows.Controls.Button button)
            {
                // Check current formatting state
                var currentValue = rtb.Selection.GetPropertyValue(TextElement.FontWeightProperty);
                bool isBold = currentValue != DependencyProperty.UnsetValue &&
                             (FontWeight)currentValue == FontWeights.Bold;

                // Toggle bold formatting
                if (isBold)
                {
                    rtb.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Normal);
                    // Update button appearance to show it's off
                    button.Background = new SolidColorBrush(Color.FromRgb(72, 75, 81)); // #484B51
                }
                else
                {
                    rtb.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
                    // Update button appearance to show it's on
                    button.Background = new SolidColorBrush(Color.FromRgb(114, 137, 218)); // #7289DA
                }
            }
        }

        private void ItalicButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb && sender is System.Windows.Controls.Button button)
            {
                // Check current formatting state
                var currentValue = rtb.Selection.GetPropertyValue(TextElement.FontStyleProperty);
                bool isItalic = currentValue != DependencyProperty.UnsetValue &&
                               (FontStyle)currentValue == FontStyles.Italic;

                // Toggle italic formatting
                if (isItalic)
                {
                    rtb.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Normal);
                    // Update button appearance to show it's off
                    button.Background = new SolidColorBrush(Color.FromRgb(72, 75, 81)); // #484B51
                }
                else
                {
                    rtb.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Italic);
                    // Update button appearance to show it's on
                    button.Background = new SolidColorBrush(Color.FromRgb(114, 137, 218)); // #7289DA
                }
            }
        }

        private void UnderlineButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb && sender is System.Windows.Controls.Button button)
            {
                // Check current formatting state
                var currentValue = rtb.Selection.GetPropertyValue(Inline.TextDecorationsProperty);
                bool isUnderlined = currentValue != DependencyProperty.UnsetValue &&
                                   currentValue is TextDecorationCollection decorations &&
                                   decorations.Contains(TextDecorations.Underline[0]);

                // Toggle underline formatting
                if (isUnderlined)
                {
                    rtb.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
                    // Update button appearance to show it's off
                    button.Background = new SolidColorBrush(Color.FromRgb(72, 75, 81)); // #484B51
                }
                else
                {
                    rtb.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
                    // Update button appearance to show it's on
                    button.Background = new SolidColorBrush(Color.FromRgb(114, 137, 218)); // #7289DA
                }
            }
        }

        private void BulletListButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                // Create a bullet list
                var list = new List(new ListItem(new Paragraph(new Run(""))));
                rtb.Document.Blocks.Add(list);
            }
        }

        private void NumberListButton_Click(object sender, RoutedEventArgs e)
        {
            if (FindFocusedRichTextBox() is WpfRichTextBox rtb)
            {
                // Create a numbered list
                var list = new List(new ListItem(new Paragraph(new Run(""))))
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
        /// Updates all section content by extracting HTML content from their corresponding RichTextBoxes and table data
        /// </summary>
        private void UpdateAllSectionContent()
        {
            try
            {
                // Find all RichTextBox controls in the SectionsPanel
                var richTextBoxes = FindVisualChildren<System.Windows.Controls.RichTextBox>(SectionsPanel);

                foreach (var rtb in richTextBoxes)
                {
                    if (rtb.DataContext is ContentItem contentItem && !contentItem.IsTable && !contentItem.IsSubHeading)
                    {
                        contentItem.Content = ExtractHtmlContentFromRichTextBox(rtb);
                    }
                }

                // Update table data by ensuring all table cells are captured
                UpdateAllTableData();
            }
            catch (Exception ex)
            {
                // Log error but don't fail the export
                System.Diagnostics.Debug.WriteLine($"Error updating section content: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates all table data by ensuring changes are captured from TextBox controls
        /// </summary>
        private void UpdateAllTableData()
        {
            try
            {
                // Find all ContentItems that are tables
                var tableContentItems = new List<ContentItem>();
                foreach (var section in Sections)
                {
                    foreach (var contentItem in section.ContentItems)
                    {
                        if (contentItem.IsTable)
                        {
                            tableContentItems.Add(contentItem);
                        }
                    }
                }

                // Force update any focused TextBox first
                var focusedElement = System.Windows.Input.Keyboard.FocusedElement as FrameworkElement;
                if (focusedElement is System.Windows.Controls.TextBox focusedTextBox)
                {
                    var binding = focusedTextBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty);
                    binding?.UpdateSource();
                }

                // Find all table TextBoxes and force their binding updates
                var allTextBoxes = FindVisualChildren<System.Windows.Controls.TextBox>(SectionsPanel);
                var tableTextBoxes = allTextBoxes.Where(tb => IsInTableContext(tb)).ToList();
                
                foreach (var textBox in tableTextBoxes)
                {
                    var binding = textBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty);
                    binding?.UpdateSource();
                }

                // Log table content for debugging and force property change notifications
                foreach (var tableItem in tableContentItems)
                {
                    if (tableItem.TableData != null)
                    {
                        for (int i = 0; i < tableItem.TableData.Count; i++)
                        {
                            var row = tableItem.TableData[i];
                        }
                        
                        // Force property change notification to ensure export recognizes the data
                        tableItem.OnPropertyChanged(nameof(ContentItem.TableData));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating table data: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Helper method to determine if a TextBox is within a table context
        /// </summary>
        private bool IsInTableContext(System.Windows.Controls.TextBox textBox)
        {
            try
            {
                // Walk up the visual tree to find if this TextBox is within a table structure
                DependencyObject current = textBox;
                while (current != null)
                {
                    current = VisualTreeHelper.GetParent(current);
                    
                    // Look for the Border that contains table items (based on XAML structure)
                    if (current is Border border && border.DataContext is ContentItem contentItem)
                    {
                        return contentItem.IsTable;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        private void TableCell_LostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.TextBox textBox)
            {                
                // Force the binding to update immediately
                var binding = textBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty);
                binding?.UpdateSource();
                
                // Find the parent ContentItem to trigger property change notification
                var contentItem = FindVisualParent<Border>(textBox)?.DataContext as ContentItem;
                if (contentItem != null && contentItem.IsTable)
                {
                    // Force the Content property to recalculate by triggering property change
                    contentItem.OnPropertyChanged(nameof(ContentItem.TableData));
                }
            }
        }

        /// <summary>
        /// Manually updates the table cell value when binding fails
        /// </summary>
        private void UpdateTableCellValue(System.Windows.Controls.TextBox textBox)
        {
            try
            {
                // Find the parent table structure
                var contentItem = FindVisualParent<Border>(textBox)?.DataContext as ContentItem;
                if (contentItem == null || !contentItem.IsTable || contentItem.TableData == null)
                    return;

                // Find which row this TextBox belongs to by walking up the visual tree
                var rowItemsControl = FindVisualParent<ItemsControl>(textBox);
                if (rowItemsControl == null) return;

                // Get the row data context (ObservableCollection<string>)
                var rowData = rowItemsControl.DataContext as ObservableCollection<TableCellValue>;
                if (rowData == null) return;

                // Find the row index
                int rowIndex = contentItem.TableData.IndexOf(rowData);
                if (rowIndex == -1) return;

                // Find which column this TextBox belongs to
                var parentPanel = FindVisualParent<StackPanel>(textBox);
                if (parentPanel == null) return;

                // Get all TextBoxes in this row
                var textBoxesInRow = FindVisualChildren<System.Windows.Controls.TextBox>(parentPanel).ToList();
                int colIndex = textBoxesInRow.IndexOf(textBox);

                if (colIndex >= 0 && colIndex < rowData.Count)
                {
                    // Update the cell value directly
                    rowData[colIndex] = textBox.Text;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error in UpdateTableCellValue: {ex.Message}");
            }
        }

        /// <summary>
        /// Enhanced TextChanged handler with manual update fallback
        /// </summary>
        private void TableCell_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (sender is System.Windows.Controls.TextBox textBox)
            {
                
                // The DataContext should now be a TableCellValue object
                if (textBox.DataContext is TableCellValue cellValue)
                {
                }
                
                // Update the binding source immediately on text change
                var binding = textBox.GetBindingExpression(System.Windows.Controls.TextBox.TextProperty);
                if (binding != null)
                {
                    binding.UpdateSource();
                }
                
                // Find the parent ContentItem and trigger change notification
                var contentItem = FindVisualParent<Border>(textBox)?.DataContext as ContentItem;
                if (contentItem != null && contentItem.IsTable)
                {
                    contentItem.OnPropertyChanged(nameof(ContentItem.TableData));
                }
            }
        }

        // Add this helper method to your AdvisoryPage class
        private void FocusFirstErrorField(List<string> validationErrors)
        {
            if (validationErrors == null || validationErrors.Count == 0)
                return;

            // Example: focus AdvisoryNameTextBox if its error is present
            if (validationErrors.Any(e => e.Contains("Advisory Name")))
            {
                AdvisoryNameTextBox.Focus();
                return;
            }
            // Example: focus SummaryTextBox if its error is present
            if (validationErrors.Any(e => e.Contains("Summary")))
            {
                SummaryTextBox.Focus();
                return;
            }
            // Example: focus first section title if its error is present
            if (validationErrors.Any(e => e.Contains("Section 1: Section title")))
            {
                // Try to focus the first section title TextBox if available
                var sectionTitleBox = FindVisualChildren<System.Windows.Controls.TextBox>(SectionsPanel)
                    .FirstOrDefault(tb => tb.Name == "SectionTitleTextBox");
                sectionTitleBox?.Focus();
                return;
            }
            // Add more logic as needed for other fields
        }

        // Add this helper method to your AdvisoryPage class
        private static IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = VisualTreeHelper.GetChild(depObj, i);
                    if (child is T t)
                    {
                        yield return t;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        // Add this helper method to your AdvisoryPage class (or as a static utility if preferred)
        private static T FindVisualParent<T>(DependencyObject child) where T : DependencyObject
        {
            DependencyObject parentObject = VisualTreeHelper.GetParent(child);
            while (parentObject != null)
            {
                if (parentObject is T parent)
                    return parent;
                parentObject = VisualTreeHelper.GetParent(parentObject);
            }
            return null;
        }

        private void AddTableButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var section = button?.DataContext as AdvisorySection;
            if (section != null)
            {
                // Show dialog to get table dimensions
                var tableDialog = new TableCreationDialog();
                if (tableDialog.ShowDialog() == true)
                {
                    int rows = tableDialog.Rows;
                    int columns = tableDialog.Columns;
                    bool includeHeader = tableDialog.IncludeHeader;

                    // Create table data with specified dimensions using TableCellValue
                    var tableData = new ObservableCollection<ObservableCollection<TableCellValue>>();

                    for (int i = 0; i < rows; i++)
                    {
                        var row = new ObservableCollection<TableCellValue>();
                        for (int j = 0; j < columns; j++)
                        {
                            // Create empty TableCellValue objects
                            row.Add(new TableCellValue(""));
                        }
                        tableData.Add(row);
                    }

                    section.ContentItems.Add(new ContentItem
                    {
                        IsTable = true,
                        TableData = tableData,
                        TableRows = rows,
                        TableColumns = columns,
                        IncludeTableHeader = includeHeader
                    });
                }
            }
        }

        private void ContentRichTextBox_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.RichTextBox richTextBox)
            {
                // Ensure the RichTextBox has a proper document structure
                if (richTextBox.Document == null)
                {
                    richTextBox.Document = new FlowDocument();
                }

                // Clear any existing content and add a single paragraph
                richTextBox.Document.Blocks.Clear();
                richTextBox.Document.Blocks.Add(new Paragraph(new Run("")));

                // Set proper line spacing
                richTextBox.Document.LineHeight = double.NaN; // Auto line height

                // Ensure proper text wrapping
                richTextBox.Document.PageWidth = richTextBox.ActualWidth > 0 ? richTextBox.ActualWidth - 20 : 400;
            }
        }
    }

    /// <summary>
    /// Converter to determine if a table row is a header row
    /// </summary>
    public class IsHeaderRowConverter : IMultiValueConverter
    {
        public static readonly IsHeaderRowConverter Instance = new IsHeaderRowConverter();

        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2 &&
                values[0] is ObservableCollection<ObservableCollection<TableCellValue>> tableData &&
                values[1] is ObservableCollection<TableCellValue> currentRow)
            {
                // Check if current row is the first row in the table data
                return tableData.Count > 0 && tableData[0] == currentRow;
            }
            return false;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}