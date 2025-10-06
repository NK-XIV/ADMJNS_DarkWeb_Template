using System;
using System.Net;
using System.Collections.ObjectModel;
using System.Text;
using System.Linq;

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
                    // Generate sub-heading HTML with semantic class
                    html.AppendLine($"<h3 class=\"sub-heading\">{WebUtility.HtmlEncode(item.SubHeading)}</h3>");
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
            html.AppendLine("<div class=\"table-container\">");
            html.AppendLine("<table>");

            for (int rowIndex = 0; rowIndex < tableItem.TableData.Count; rowIndex++)
            {
                var row = tableItem.TableData[rowIndex];
                System.Diagnostics.Debug.WriteLine($"Processing row {rowIndex} with {row.Count} columns");
                
                // Determine if this should be a header row
                bool isHeaderRow = tableItem.IncludeTableHeader && rowIndex == 0;
                string rowClass = isHeaderRow ? "bg-slate-50" : (rowIndex % 2 == 0 ? "bg-white" : "bg-slate-50");
                
                html.AppendLine($"<tr class=\"{rowClass}\">");

                for (int colIndex = 0; colIndex < row.Count; colIndex++)
                {
                    // Determine if this should be a header cell
                    bool isHeaderCell = tableItem.IncludeTableHeader && rowIndex == 0;
                    string cellTag = isHeaderCell ? "th" : "td";
                    
                    // Get cell content and encode it for HTML safety
                    string cellContent = WebUtility.HtmlEncode(row[colIndex]?.Value ?? "");
                    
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
            html.AppendLine("</div>");
            string result = html.ToString();
            System.Diagnostics.Debug.WriteLine($"=== GenerateTableHtml END - Generated: {result} ===");
            return result;
        }

        /// <summary>
        /// Gets the appropriate CSS classes for severity level badges
        /// </summary>
        /// <param name="severity">The severity level</param>
        /// <returns>CSS classes for the severity badge</returns>
        private static string GetSeverityClasses(string severity)
        {
            switch (severity?.ToLower())
            {
                case "critical":
                    return "severity-critical";
                case "high":
                    return "severity-high";
                case "medium":
                    return "severity-medium";
                case "low":
                    return "severity-low";
                default:
                    return "severity-default";
            }
        }

        /// <summary>
        /// Gets the appropriate CSS classes for status badges
        /// </summary>
        /// <param name="status">The status</param>
        /// <returns>CSS classes for the status badge</returns>
        private static string GetStatusClasses(string status)
        {
            switch (status?.ToLower())
            {
                case "active":
                    return "status-active";
                case "monitoring":
                    return "status-monitoring";
                case "resolved":
                    return "status-resolved";
                default:
                    return "status-default";
            }
        }

        /// <summary>
        /// Formats a date for display
        /// </summary>
        /// <param name="date">The date to format</param>
        /// <returns>Formatted date string</returns>
        private static string FormatDate(DateTime date)
        {
            return date.ToString("MMMM d, yyyy");
        }

        /// <summary>
        /// Generates HTML content for the Advisory page with modern design and fixed exercise banners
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

            // Use current date if not provided
            var displayDate = publishedDate ?? DateTime.Now;

            // Generate reference number based on date and title
            string referenceNumber = $"NCSC-{displayDate.Year}-{Math.Abs(advisoryName.GetHashCode()) % 1000:D3}";

            // Build exercise banners if requested with proper IDs for fixed positioning
            string topExerciseBanner = "";
            string bottomExerciseBanner = "";
            if (includeBanner)
            {
                topExerciseBanner = @"
<!-- Exercise Banner - Top (Fixed Position) -->
<div id=""exercise-banner-top"">
    <div class=""exercise-banner-content"">
        EXERCISE EXERCISE EXERCISE - THIS IS NOT A REAL WEBSITE
    </div>
</div>";

                bottomExerciseBanner = @"
<!-- Exercise Banner - Bottom (Fixed Position) -->
<div id=""exercise-banner-bottom"">
    <div class=""exercise-banner-content"">
        EXERCISE EXERCISE EXERCISE - THIS IS NOT A REAL WEBSITE
    </div>
</div>";
            }

            // Build sections content
            string sectionsContent = "";
            if (sectionData != null && sectionData.Length > 0)
            {
                foreach (var section in sectionData)
                {
                    System.Diagnostics.Debug.WriteLine($"Processing section data: Title='{section.Title}', Content length={section.Content?.Length ?? 0}");
                    
                    if (!string.IsNullOrWhiteSpace(section.Title))
                    {
                        sectionsContent += $@"
        <div class=""section"">
          <h2 class=""section-title"">{WebUtility.HtmlEncode(section.Title)}</h2>";
                    }
                    
                    if (!string.IsNullOrWhiteSpace(section.Content))
                    {
                        // Check if content contains HTML tags (indicating rich content)
                        if (section.Content.Contains("<") && section.Content.Contains(">"))
                        {
                            sectionsContent += $@"
          <div class=""section-content"">{section.Content}</div>";
                        }
                        else
                        {
                            // Content is plain text, encode and convert line breaks
                            string encodedContent = WebUtility.HtmlEncode(section.Content);
                            encodedContent = encodedContent.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>");
                            
                            sectionsContent += $@"
          <div class=""section-content whitespace-pre-line"">{encodedContent}</div>";
                        }
                    }
                    
                    if (!string.IsNullOrWhiteSpace(section.Title))
                    {
                        sectionsContent += @"
        </div>";
                    }
                }
            }

            // Determine body class based on banner inclusion
            string bodyClass = includeBanner ? "with-banner" : "";

            // Build complete HTML using semantic classes and proper body class for banner handling
            string htmlContent = $@"<!doctype html>
<html lang=""en"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"" />
  <title>National Cyber Security Centre - {WebUtility.HtmlEncode(advisoryName)}</title>
  <link rel=""stylesheet"" type=""text/css"" href=""css/advisory.css"" />
</head>
<body class=""{bodyClass}"">{topExerciseBanner}
  <header class=""header"">
    <div class=""header-top"">
      <div class=""container header-top-content"">
        <div class=""header-top-left"">An official government website</div>
        <div class=""header-top-links"">
          <a href=""#"">Contact</a>
          <a href=""#"">About</a>
        </div>
      </div>
    </div>

    <nav class=""container nav"">
      <div class=""nav-content"">
        <div class=""nav-brand"">
          <div class=""nav-logo"">
            <!-- Shield icon (Lucide) -->
            <svg xmlns=""http://www.w3.org/2000/svg"" fill=""none"" viewBox=""0 0 24 24"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"" role=""img"" aria-label=""Shield"">
              <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M12 22s8-4 8-10V6l-8-4-8 4v6c0 6 8 10 8 10z"" />
            </svg>
          </div>
          <div>
            <div class=""nav-title"">National Cyber Security Centre</div>
            <div class=""nav-subtitle"">Protecting Critical Infrastructure</div>
          </div>
        </div>

        <div class=""nav-links"">
          <a href=""index.html"">
            Alerts &amp; Advisories
          </a>
          <a href=""#"">
            Resources
          </a>
          <a href=""#"">
            Guidance
          </a>
          <button class=""nav-search"" aria-label=""Search"">
            <!-- Search icon (Lucide) -->
            <svg xmlns=""http://www.w3.org/2000/svg"" fill=""none"" viewBox=""0 0 24 24"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
              <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""m21 21-4.35-4.35m1.85-5.15a7 7 0 1 1-14 0 7 7 0 0 1 14 0z"" />
            </svg>
          </button>
        </div>

        <button id=""menuButton"" class=""mobile-menu-button"" aria-label=""Toggle menu"" aria-expanded=""false"" aria-controls=""mobileMenu"">
          <!-- Menu (hamburger) icon -->
          <svg id=""iconMenu"" xmlns=""http://www.w3.org/2000/svg"" fill=""none"" viewBox=""0 0 24 24"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
            <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M4 6h16M4 12h16M4 18h16""/>
          </svg>
          <!-- X (close) icon -->
          <svg id=""iconClose"" xmlns=""http://www.w3.org/2000/svg"" class=""hidden"" fill=""none"" viewBox=""0 0 24 24"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
            <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M6 18 18 6M6 6l12 12""/>
          </svg>
        </button>
      </div>

      <div id=""mobileMenu"" class=""mobile-menu hidden"">
        <a href=""index.html"">
          Alerts &amp; Advisories
        </a>
        <a href=""#"">
          Resources
        </a>
        <a href=""#"">
          Guidance
        </a>
      </div>
    </nav>
  </header>

  <section class=""hero-section"">
    <div class=""container hero-content"">
      <!-- Back to Home Navigation -->
      <div>
        <a href=""index.html"" class=""back-link"">
          <!-- Arrow left icon -->
          <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
            <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M19 12H5m0 0 7 7m-7-7 7-7""/>
          </svg>
          Back to Alerts & Advisories
        </a>
      </div>
      
      <div class=""hero-main"">
        <div class=""hero-icon"">
          <!-- AlertTriangle icon (Lucide) -->
          <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
            <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z""/>
            <line x1=""12"" y1=""9"" x2=""12"" y2=""13""/>
            <line x1=""12"" y1=""17"" x2=""12.01"" y2=""17""/>
          </svg>
        </div>
        <div class=""hero-text"">
          <h1>
            {WebUtility.HtmlEncode(advisoryName)}
          </h1>
          <p>
            Security advisory providing timely alerts and detailed information to help
            protect your systems and data from cyber threats and vulnerabilities.
          </p>
        </div>
      </div>
    </div>
  </section>

  <!-- Advisory Details -->
  <div class=""advisory-details"">
    <div class=""container advisory-details-content"">
      <div class=""advisory-card"">
        <div class=""advisory-header"">
          <div class=""advisory-badges"">
            <span class=""severity-badge {GetSeverityClasses(severityLevel)}"">{WebUtility.HtmlEncode(severityLevel)}</span>
            <span class=""status-badge {GetStatusClasses(status)}"">{WebUtility.HtmlEncode(status)}</span>
            <span class=""reference-number"">{WebUtility.HtmlEncode(referenceNumber)}</span>
          </div>
          <h2 class=""advisory-title"">{WebUtility.HtmlEncode(advisoryName)}</h2>
          <div class=""advisory-meta"">
            <div class=""advisory-meta-item"">
              <!-- Calendar icon -->
              <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
                <rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""></rect>
                <line x1=""16"" y1=""2"" x2=""16"" y2=""6""></line>
                <line x1=""8"" y1=""2"" x2=""8"" y2=""6""></line>
                <line x1=""3"" y1=""10"" x2=""21"" y2=""10""></line>
              </svg>
              <span>Published: {FormatDate(displayDate)}</span>
            </div>
          </div>
        </div>

        <div class=""advisory-content"">";

            // Add summary section if provided
            if (!string.IsNullOrWhiteSpace(summary))
            {
                string processedSummary = WebUtility.HtmlEncode(summary.Trim());
                processedSummary = processedSummary.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>");

                htmlContent += $@"
        <div class=""section"">
          <h2 class=""section-title"">Summary</h2>
          <p class=""section-content summary"">{processedSummary}</p>
        </div>";
            }

            // Add sections content
            htmlContent += sectionsContent;

            // Close the content areas and add footer
            htmlContent += @"
        </div>
      </div>
    </div>
  </div>

  <footer class=""footer"">
    <div class=""container footer-content"">
      <div class=""footer-grid"">
        <div class=""footer-section"">
          <div class=""footer-brand"">
            <div class=""footer-logo"">
              <!-- Shield icon (Lucide) -->
              <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
                <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M12 22s8-4 8-10V6l-8-4-8 4v6c0 6 8 10 8 10z""/>
              </svg>
            </div>
            <span class=""footer-brand-text"">NCSC</span>
          </div>
          <p class=""footer-description"">
            National Cyber Security Centre - Protecting critical infrastructure and providing
            expert guidance on cyber threats.
          </p>
        </div>

        <div class=""footer-section"">
          <h3 class=""footer-title"">Quick Links</h3>
          <div class=""footer-links"">
            <a href=""index.html"">Alerts &amp; Advisories</a>
            <a href=""#"">Threat Reports</a>
            <a href=""#"">Security Guidance</a>
            <a href=""#"">Best Practices</a>
          </div>
        </div>

        <div class=""footer-section"">
          <h3 class=""footer-title"">Resources</h3>
          <div class=""footer-links"">
            <a href=""#"">Incident Reporting</a>
            <a href=""#"">Security Tools</a>
            <a href=""#"">Training Materials</a>
            <a href=""#"">Publications</a>
          </div>
        </div>

        <div class=""footer-section"">
          <h3 class=""footer-title"">Contact</h3>
          <div class=""footer-links"">
            <a href=""#"">Report an Incident</a>
            <a href=""#"">General Inquiries</a>
            <a href=""#"">Media Relations</a>
            <a href=""#"">Freedom of Information</a>
          </div>
        </div>
      </div>

      <div class=""footer-bottom"">
        <div class=""footer-bottom-content"">
          <p class=""footer-copyright"">
            © 2024 National Cyber Security Centre. All rights reserved.
          </p>
          <div class=""footer-bottom-links"">
            <a href=""#"">Privacy Policy</a>
            <a href=""#"">Terms of Use</a>
            <a href=""#"">Accessibility</a>
          </div>
        </div>
      </div>
    </div>
  </footer>

  <script src=""js/script.js""></script>" + bottomExerciseBanner + @"
</body>
</html>";
            System.Diagnostics.Debug.WriteLine($"Final HTML contains <table>: {htmlContent.Contains("<table>")}");
            System.Diagnostics.Debug.WriteLine("=== GenerateHtmlWithContent END ===");
            return htmlContent;
        }
    }
}