using System;
using System.Net;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// Simplified advisory item for the home page list with essential fields only
    /// </summary>
    public class SimpleAdvisoryItem
    {
        public string Title { get; set; } = "";
        public string Summary { get; set; } = "";
        public string Severity { get; set; } = "medium";
        public string Status { get; set; } = "active";
        public DateTime PublishedDate { get; set; } = DateTime.Now;
        
        // Generated properties for display
        public string ReferenceNumber => $"ADMJNS-{PublishedDate.Year}-{Math.Abs(Title.GetHashCode()) % 1000:D3}";
        public string FileName => SanitizeFileName(Title) + ".html";
        
        /// <summary>
        /// Sanitizes a string to be safe for use as a filename
        /// </summary>
        private static string SanitizeFileName(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return "advisory";

            // Remove or replace invalid filename characters
            char[] invalidChars = System.IO.Path.GetInvalidFileNameChars();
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

            // Ensure the filename isn't too long
            if (sanitized.Length > 100)
            {
                sanitized = sanitized.Substring(0, 100).TrimEnd('_');
            }

            // Ensure it's not empty after sanitization
            if (string.IsNullOrWhiteSpace(sanitized))
                return "advisory";

            return sanitized;
        }
    }

    /// <summary>
    /// HTML generator for Advisory home page with list view and filtering
    /// </summary>
    public static class AdvisoryHomePageHtmlGenerator
    {
        /// <summary>
        /// Generates HTML content for the Advisory home page with simplified advisory data
        /// </summary>
        /// <param name="advisories">List of simple advisory items to display</param>
        /// <param name="includeBanner">Whether to include the exercise banner at the top and bottom</param>
        /// <param name="pageTitle">Custom page title (defaults to standard title)</param>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtml(List<SimpleAdvisoryItem> advisories = null, bool includeBanner = false, string pageTitle = null)
        {
            // Use default sample data if none provided
            if (advisories == null || advisories.Count == 0)
            {
                advisories = GetDefaultSampleData();
            }

            // Use default title if none provided
            if (string.IsNullOrWhiteSpace(pageTitle))
            {
                pageTitle = "Cyber Security Alerts and Advisories";
            }

            // Build exercise banners if requested - fixed to top and bottom
            string topExerciseBanner = "";
            string bottomExerciseBanner = "";
            string bodyClass = "";
            
            if (includeBanner)
            {
                bodyClass = " class=\"with-banner\"";
                topExerciseBanner = @"
<!-- Exercise Banner - Fixed Top -->
<div class=""exercise-banner top"">
    <div class=""container"">
        EXERCISE EXERCISE EXERCISE - THIS IS NOT A REAL WEBSITE
    </div>
</div>";

                bottomExerciseBanner = @"
<!-- Exercise Banner - Fixed Bottom -->
<div class=""exercise-banner bottom"">
    <div class=""container"">
        EXERCISE EXERCISE EXERCISE - THIS IS NOT A REAL WEBSITE
    </div>
</div>";
            }

            // Generate JSON data for the JavaScript
            string jsonData = GenerateJsonData(advisories);

            // Build complete HTML with fixed banners
            string htmlContent = $@"<!doctype html>
<html lang=""en"">
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"" />
  <title>ADMJNS - {WebUtility.HtmlEncode(pageTitle)}</title>
  <link rel=""stylesheet"" type=""text/css"" href=""css/style.css"" />
</head>
<body{bodyClass}>{topExerciseBanner}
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
            <div class=""nav-title"">ADMJNS</div>
            <div class=""nav-subtitle"">Protecting Critical Infrastructure</div>
          </div>
        </div>

        <div class=""nav-links"">
          <a href=""#"">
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
        <a href=""#"">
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
      <div class=""hero-main"">
        <div class=""hero-icon"">
          <!-- AlertTriangle icon (Lucide) -->
          <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
            <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M10.29 3.86 1.82 18a2 2 0 0 0 1.71 3h16.94a2 2 0 0 0 1.71-3L13.71 3.86a2 2 0 0 0-3.42 0z""/>
            <line x1=""12"" y1=""9"" x2=""12"" y2=""13""/>
            <line x1=""12"" y1=""17"" x2=""12.01"" y2=""17""/>
          </svg>
        </div>
        <div>
          <h1 class=""hero-title"">
            {WebUtility.HtmlEncode(pageTitle)}
          </h1>
          <p class=""hero-description"">
            Stay informed about the latest cyber threats, vulnerabilities, and security incidents
            affecting organizations. This page provides timely alerts and detailed advisories to help
            protect your systems and data.
          </p>
        </div>
      </div>
    </div>
  </section>

  <!-- Container (List & Filters) -->
  <div class=""main-content"">
    <div class=""container content-wrapper"">
      <div class=""content-grid"">
        <!-- Sidebar Filters -->
        <aside class=""sidebar"">
          <h2 class=""sidebar-title"">Filter Advisories</h2>

          <div class=""filter-group"">
            <label for=""severityFilter"" class=""filter-label"">
              Severity Level
            </label>
            <select id=""severityFilter"" class=""filter-select"">
              <option value=""all"">All Severities</option>
              <option value=""critical"">Critical</option>
              <option value=""high"">High</option>
              <option value=""medium"">Medium</option>
              <option value=""low"">Low</option>
            </select>
          </div>

          <div class=""filter-group"">
            <label for=""statusFilter"" class=""filter-label"">
              Status
            </label>
            <select id=""statusFilter"" class=""filter-select"">
              <option value=""all"">All Statuses</option>
              <option value=""active"">Active</option>
              <option value=""monitoring"">Monitoring</option>
              <option value=""resolved"">Resolved</option>
            </select>
          </div>

          <div class=""total-section"">
            <h3 class=""total-label"">Total Advisories</h3>
            <div id=""totalCount"" class=""total-count"">{advisories.Count}</div>
          </div>
        </aside>

        <!-- Main List -->
        <main>
          <!-- Loading -->
          <div id=""loading"" class=""loading hidden"">
            <div class=""spinner""></div>
            <p class=""loading-text"">Loading advisories...</p>
          </div>

          <!-- Empty State -->
          <div id=""emptyState"" class=""empty-state hidden"">
            <!-- AlertCircle icon -->
            <svg xmlns=""http://www.w3.org/2000/svg"" class=""empty-icon"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
              <circle cx=""12"" cy=""12"" r=""10""></circle>
              <line x1=""12"" y1=""8"" x2=""12"" y2=""12""></line>
              <line x1=""12"" y1=""16"" x2=""12.01"" y2=""16""></line>
            </svg>
            <p class=""empty-text"">No advisories found matching your filters.</p>
          </div>

          <!-- Cards -->
          <div id=""cards"" class=""advisory-list""></div>
        </main>
      </div>
    </div>
  </div>

  <!-- Sample data (replace with your data source) -->
  <script id=""seed-data"" type=""application/json"">{jsonData}</script>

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
            <span class=""footer-brand-text"">ADMJNS</span>
          </div>
          <p class=""footer-description"">
            ADMJNS - Protecting critical infrastructure and providing
            expert guidance on cyber threats.
          </p>
        </div>

        <div class=""footer-section"">
          <h3 class=""footer-title"">Quick Links</h3>
          <ul class=""footer-links"">
            <li><a href=""#"">Alerts &amp; Advisories</a></li>
            <li><a href=""#"">Threat Reports</a></li>
            <li><a href=""#"">Security Guidance</a></li>
            <li><a href=""#"">Best Practices</a></li>
          </ul>
        </div>

        <div class=""footer-section"">
          <h3 class=""footer-title"">Resources</h3>
          <ul class=""footer-links"">
            <li><a href=""#"">Incident Reporting</a></li>
            <li><a href=""#"">Security Tools</a></li>
            <li><a href=""#"">Training Materials</a></li>
            <li><a href=""#"">Publications</a></li>
          </ul>
        </div>

        <div class=""footer-section"">
          <h3 class=""footer-title"">Contact</h3>
          <ul class=""footer-links"">
            <li><a href=""#"">Report an Incident</a></li>
            <li><a href=""#"">General Inquiries</a></li>
            <li><a href=""#"">Media Relations</a></li>
            <li><a href=""#"">Freedom of Information</a></li>
          </ul>
        </div>
      </div>

      <div class=""footer-bottom"">
        <div class=""footer-bottom-content"">
          <p class=""footer-copyright"">
            © 2024 ADMJNS. All rights reserved.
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

  <script src=""js/home.js""></script>{bottomExerciseBanner}
</body>
</html>";

            return htmlContent;
        }

        /// <summary>
        /// Generates JSON data for the simple advisory items
        /// </summary>
        /// <param name="advisories">List of simple advisory items</param>
        /// <returns>JSON string for use in JavaScript</returns>
        private static string GenerateJsonData(List<SimpleAdvisoryItem> advisories)
        {
            var jsonItems = new List<string>();

            foreach (var advisory in advisories)
            {
                var jsonItem = $@"{{
    ""title"": ""{WebUtility.HtmlEncode(advisory.Title)}"",
    ""summary"": ""{WebUtility.HtmlEncode(advisory.Summary)}"",
    ""severity"": ""{WebUtility.HtmlEncode(advisory.Severity)}"",
    ""status"": ""{WebUtility.HtmlEncode(advisory.Status)}"",
    ""reference_number"": ""{WebUtility.HtmlEncode(advisory.ReferenceNumber)}"",
    ""filename"": ""{WebUtility.HtmlEncode(advisory.FileName)}"",
    ""published_date"": ""{advisory.PublishedDate:yyyy-MM-ddTHH:mm:ssZ}""
  }}";

                jsonItems.Add(jsonItem);
            }

            return $"[{string.Join(",", jsonItems)}]";
        }

        /// <summary>
        /// Provides default sample data for demonstration purposes
        /// </summary>
        /// <returns>List of simple sample advisory items</returns>
        public static List<SimpleAdvisoryItem> GetDefaultSampleData()
        {
            return new List<SimpleAdvisoryItem>
            {
                new SimpleAdvisoryItem
                {
                    Title = "Active exploitation of XYZ service vulnerability",
                    Summary = "Threat actors are exploiting a recently disclosed vulnerability in XYZ service.",
                    Severity = "high",
                    Status = "active",
                    PublishedDate = new DateTime(2025, 9, 20, 10, 0, 0)
                },
                new SimpleAdvisoryItem
                {
                    Title = "Credential harvesting campaign targeting SMEs",
                    Summary = "A widespread phishing campaign is directing users to lookalike login portals.",
                    Severity = "medium",
                    Status = "monitoring",
                    PublishedDate = new DateTime(2025, 9, 18, 6, 0, 0)
                },
                new SimpleAdvisoryItem
                {
                    Title = "Emergency patch released for ABC platform zero‑day",
                    Summary = "Vendor has released an out-of-band patch addressing active exploitation.",
                    Severity = "critical",
                    Status = "resolved",
                    PublishedDate = new DateTime(2025, 9, 10, 2, 30, 0)
                }
            };
        }
    }
}