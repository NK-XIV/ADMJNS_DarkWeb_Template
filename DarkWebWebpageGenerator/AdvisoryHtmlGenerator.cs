using System;
using System.Net;
using System.Collections.ObjectModel;
using System.Text;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// HTML generator specifically for Advisory pages
    /// </summary>
    public static class AdvisoryHtmlGenerator
    {
        /// <summary>
        /// Generates HTML content for the Advisory page with ASCII art and custom title
        /// </summary>
        /// <param name="advisoryName">The title to display as H1 element</param>
        /// <param name="sections">Array of sections to display as H2 elements</param>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtml(string advisoryName, string[] sections = null)
        {
            // Convert string array to tuple array for backward compatibility
            var sectionData = new (string Title, string Content)[sections?.Length ?? 0];
            for (int i = 0; i < (sections?.Length ?? 0); i++)
            {
                sectionData[i] = (sections[i], "");
            }
            
            return GenerateHtmlWithContent(advisoryName, sectionData);
        }

        /// <summary>
        /// Generates HTML content for the Advisory page with full AdvisorySection objects (recommended method)
        /// </summary>
        /// <param name="advisoryName">The title to display as H1 element</param>
        /// <param name="sections">Collection of AdvisorySection objects with full content structure</param>
        /// <param name="includeBanner">Whether to include the exercise banner at the top</param>
        /// <param name="severityLevel">The severity level of the advisory</param>
        /// <param name="status">The status of the advisory</param>
        /// <param name="publishedDate">The published date of the advisory</param>
        /// <param name="summary">The summary of the advisory</param>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtmlWithSections(string advisoryName, ObservableCollection<AdvisorySection> sections, bool includeBanner = false, string severityLevel = "Critical", string status = "Active", DateTime? publishedDate = null, string summary = null)
        {
            System.Diagnostics.Debug.WriteLine("=== GenerateHtmlWithSections START ===");
            System.Diagnostics.Debug.WriteLine($"Processing {sections?.Count ?? 0} sections");
            
            // Convert AdvisorySection objects to content data for processing
            var sectionData = new (string Title, string Content)[sections?.Count ?? 0];
            for (int i = 0; i < (sections?.Count ?? 0); i++)
            {
                var section = sections[i];
                System.Diagnostics.Debug.WriteLine($"Processing section: {section.Title}");
                string sectionContent = GenerateSectionContentHtml(section);
                System.Diagnostics.Debug.WriteLine($"Generated section content: {sectionContent.Substring(0, Math.Min(100, sectionContent.Length))}...");
                sectionData[i] = (section.Title ?? "", sectionContent);
            }
            
            System.Diagnostics.Debug.WriteLine("=== GenerateHtmlWithSections END ===");
            return GenerateHtmlWithContent(advisoryName, sectionData, includeBanner, severityLevel, status, publishedDate, summary);
        }

        /// <summary>
        /// Generates HTML content for a specific advisory section, including tables, sub-headings, and rich content
        /// </summary>
        /// <param name="section">The AdvisorySection to generate HTML for</param>
        /// <returns>HTML content for the section</returns>
        private static string GenerateSectionContentHtml(AdvisorySection section)
        {
            System.Diagnostics.Debug.WriteLine($"=== GenerateSectionContentHtml START for section: {section.Title} ===");
            System.Diagnostics.Debug.WriteLine($"Section has {section.ContentItems?.Count ?? 0} content items");
            
            if (section.ContentItems == null || section.ContentItems.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("No content items found, returning empty string");
                return "";
            }

            var html = new StringBuilder();

            foreach (var item in section.ContentItems)
            {
                System.Diagnostics.Debug.WriteLine($"Processing content item - IsTable: {item.IsTable}, IsSubHeading: {item.IsSubHeading}");
                
                if (item.IsSubHeading && !string.IsNullOrWhiteSpace(item.SubHeading))
                {
                    System.Diagnostics.Debug.WriteLine($"Adding sub-heading: {item.SubHeading}");
                    // Generate sub-heading HTML
                    html.AppendLine($"<h3>{WebUtility.HtmlEncode(item.SubHeading)}</h3>");
                }
                else if (item.IsTable && item.TableData != null && item.TableData.Count > 0)
                {
                    System.Diagnostics.Debug.WriteLine($"Processing table with {item.TableData.Count} rows, Header: {item.IncludeTableHeader}");
                    // Generate HTML table with proper header support
                    string tableHtml = GenerateTableHtml(item);
                    System.Diagnostics.Debug.WriteLine($"Generated table HTML: {tableHtml}");
                    html.AppendLine(tableHtml);
                }
                else if (!string.IsNullOrWhiteSpace(item.Content))
                {
                    System.Diagnostics.Debug.WriteLine($"Adding regular content: {item.Content.Substring(0, Math.Min(50, item.Content.Length))}...");
                    // Handle rich content (already contains HTML formatting)
                    if (item.Content.Contains("<") && item.Content.Contains(">"))
                    {
                        // Content is already HTML formatted
                        html.AppendLine($"<div class='section-content'>{item.Content}</div>");
                    }
                    else
                    {
                        // Plain text content - encode and preserve line breaks
                        string encodedContent = WebUtility.HtmlEncode(item.Content);
                        encodedContent = encodedContent.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>");
                        html.AppendLine($"<div class='section-content'>{encodedContent}</div>");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Content item has no content to process");
                }
            }

            string result = html.ToString();
            System.Diagnostics.Debug.WriteLine($"=== GenerateSectionContentHtml END - Generated: {result} ===");
            return result;
        }

        /// <summary>
        /// Generates HTML table from ContentItem table data with proper header support
        /// </summary>
        /// <param name="tableItem">ContentItem containing table data</param>
        /// <returns>HTML table string</returns>
        private static string GenerateTableHtml(ContentItem tableItem)
        {
            System.Diagnostics.Debug.WriteLine($"=== GenerateTableHtml START ===");
            System.Diagnostics.Debug.WriteLine($"TableData is null: {tableItem.TableData == null}");
            System.Diagnostics.Debug.WriteLine($"TableData count: {tableItem.TableData?.Count ?? 0}");
            
            if (tableItem.TableData == null || tableItem.TableData.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine("No table data found, returning empty string");
                return "";
            }

            var html = new StringBuilder();
            html.AppendLine("<table>");

            for (int rowIndex = 0; rowIndex < tableItem.TableData.Count; rowIndex++)
            {
                var row = tableItem.TableData[rowIndex];
                System.Diagnostics.Debug.WriteLine($"Processing row {rowIndex} with {row.Count} columns");
                html.AppendLine("<tr>");

                for (int colIndex = 0; colIndex < row.Count; colIndex++)
                {
                    // Determine if this should be a header cell
                    bool isHeaderCell = tableItem.IncludeTableHeader && rowIndex == 0;
                    string cellTag = isHeaderCell ? "th" : "td";
                    
                    // Get cell content and encode it for HTML safety
                    string cellContent = WebUtility.HtmlEncode(row[colIndex]?.Value ?? ""); // Updated to use .Value
                    
                    // Handle empty cells with a non-breaking space to maintain table structure
                    if (string.IsNullOrWhiteSpace(cellContent))
                    {
                        cellContent = "&nbsp;";
                    }

                    System.Diagnostics.Debug.WriteLine($"  Cell [{rowIndex},{colIndex}]: '{row[colIndex]?.Value}' -> <{cellTag}>{cellContent}</{cellTag}>");
                    html.AppendLine($"<{cellTag}>{cellContent}</{cellTag}>");
                }

                html.AppendLine("</tr>");
            }

            html.AppendLine("</table>");
            string result = html.ToString();
            System.Diagnostics.Debug.WriteLine($"=== GenerateTableHtml END - Generated: {result} ===");
            return result;
        }

        /// <summary>
        /// Generates HTML content for the Advisory page with ASCII art, custom title, and section content
        /// </summary>
        /// <param name="advisoryName">The title to display as H1 element</param>
        /// <param name="sectionData">Array of tuples containing section titles and content</param>
        /// <param name="includeBanner">Whether to include the exercise banner at the top</param>
        /// <param name="severityLevel">The severity level of the advisory</param>
        /// <param name="status">The status of the advisory</param>
        /// <param name="publishedDate">The published date of the advisory</param>
        /// <param name="summary">The summary of the advisory</param>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtmlWithContent(string advisoryName, (string Title, string Content)[] sectionData = null, bool includeBanner = false, string severityLevel = "Critical", string status = "Active", DateTime? publishedDate = null, string summary = null)
        {
            System.Diagnostics.Debug.WriteLine("=== GenerateHtmlWithContent START ===");
            System.Diagnostics.Debug.WriteLine($"Processing {sectionData?.Length ?? 0} section data items");
            
            // Validate input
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
.  . .-~              __________________              ~-.  .    /
.   ..`~~/~~~~~~~~~~~~TTTTTTTTTTTTTTTTTTTT~~~~~~~~~~~~\~~'    . ) .
. .| | | #### #### || | | | [] | | | || #### #### | | | .
(   ;__\|___________|++++++++++++++++++|___________|/__;.   .
 .  (~~====___________________________________====~~~)
( .  .. \------_____________[ POLICE ]__________-------/ ..  .     )
     .  |      ||         ~~~~~~~~       ||      |
         \_____/                          \_____/
";

            // Build banner HTML if requested - matches ForumPage styling exactly
            string bannerHtml = "";
            string bodyClass = "";
            if (includeBanner)
            {
                bannerHtml = @"
<!-- Exercise Banner - Top -->
<div id='exercise-banner-top'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";
                bodyClass = " class='with-banner'";
            }

            // Build advisory metadata (severity and status, and published date)
            string metadataHtml = @"
<div class='advisory-metadata'>
    <div class='metadata-item'>
        <span class='metadata-label'>Severity Level:</span>
        <span class='metadata-value severity-" + severityLevel.ToLower() + @"'>" + WebUtility.HtmlEncode(severityLevel) + @"</span>
    </div>
    <div class='metadata-item'>
        <span class='metadata-label'>Status:</span>
        <span class='metadata-value status-" + status.ToLower() + @"'>" + WebUtility.HtmlEncode(status) + @"</span>
    </div>";
            // Add published date if provided
                        if (publishedDate.HasValue)
                        {
                            metadataHtml += @"
                <div class='metadata-item'>
                    <span class='metadata-label'>Published:</span>
                    <span class='metadata-value published-date'>" + WebUtility.HtmlEncode(publishedDate.Value.ToString("MMMM d, yyyy")) + @"</span>
                </div>";
                        }

                        metadataHtml += @"
</div>";

            // Build summary HTML if provided
            string summaryHtml = "";
            if (!string.IsNullOrWhiteSpace(summary))
            {
                // Process summary to handle line breaks
                string processedSummary = WebUtility.HtmlEncode(summary.Trim());
                processedSummary = processedSummary.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>");

                summaryHtml = @"
<div class='advisory-summary'>
    <h2>Summary</h2>
    <div class='summary-content'>" + processedSummary + @"</div>
</div>";
            }

            // Build sections HTML with titles and content
            string sectionsHtml = "";
            if (sectionData != null && sectionData.Length > 0)
            {
                foreach (var section in sectionData)
                {
                    System.Diagnostics.Debug.WriteLine($"Processing section data: Title='{section.Title}', Content length={section.Content?.Length ?? 0}");
                    
                    // **FIX: Process sections even if they have empty titles**
                    // Add section title only if it's not empty
                    if (!string.IsNullOrWhiteSpace(section.Title))
                    {
                        sectionsHtml += @"<h2>" + WebUtility.HtmlEncode(section.Title) + @"</h2>";
                    }
                    
                    // Always process content if it exists, regardless of title
                    if (!string.IsNullOrWhiteSpace(section.Content))
                    {
                        System.Diagnostics.Debug.WriteLine($"Adding section content with tables check: Contains '<': {section.Content.Contains("<")}, Contains '>': {section.Content.Contains(">")}");
                        
                        // Check if content contains HTML tags (indicating rich content)
                        if (section.Content.Contains("<") && section.Content.Contains(">"))
                        {
                            // Content is already HTML, use it directly but wrap in section-content div if not already wrapped
                            if (section.Content.Contains("class='section-content'"))
                            {
                                // Already properly wrapped
                                sectionsHtml += section.Content;
                            }
                            else
                            {
                                // Wrap in section-content div
                                sectionsHtml += @"<div class='section-content'>" + section.Content + @"</div>";
                            }
                        }
                        else
                        {
                            // Content is plain text, encode and convert line breaks
                            string encodedContent = WebUtility.HtmlEncode(section.Content);
                            encodedContent = encodedContent.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>");
                            
                            sectionsHtml += @"<div class='section-content'>" + encodedContent + @"</div>";
                        }
                    }
                }
            }

            // Build bottom banner HTML if requested - matches ForumPage styling exactly
            string bottomBannerHtml = "";
            if (includeBanner)
            {
                bottomBannerHtml = @"
<!-- Exercise Banner - Bottom -->
<div id='exercise-banner-bottom'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";
            }

            // Build HTML content with advisory name as H1, metadata, summary, sections as H2, ASCII art, link to CSS, and include JS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<title>" + WebUtility.HtmlEncode(advisoryName) + @"</title>
<link rel='stylesheet' type='text/css' href='css/style.css'>
<script src='js/script.js'></script>
</head>
<body" + bodyClass + @">" + bannerHtml + @"
<h1>" + WebUtility.HtmlEncode(advisoryName) + @"</h1>" + metadataHtml + summaryHtml + @"
" + sectionsHtml + @"
<pre>" + asciiArt + @"</pre>" + bottomBannerHtml + @"
</body>
</html>";

            System.Diagnostics.Debug.WriteLine($"Final HTML contains <table>: {htmlContent.Contains("<table>")}");
            System.Diagnostics.Debug.WriteLine("=== GenerateHtmlWithContent END ===");
            return htmlContent;
        }
    }
}