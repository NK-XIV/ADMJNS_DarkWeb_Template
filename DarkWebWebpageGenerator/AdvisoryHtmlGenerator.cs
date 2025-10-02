using System;
using System.Net;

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
        /// Generates HTML content for the Advisory page with ASCII art, custom title, and section content
        /// </summary>
        /// <param name="advisoryName">The title to display as H1 element</param>
        /// <param name="sectionData">Array of tuples containing section titles and content</param>
        /// <param name="includeBanner">Whether to include the exercise banner at the top</param>
        /// <param name="severityLevel">The severity level of the advisory</param>
        /// <param name="status">The status of the advisory</param>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtmlWithContent(string advisoryName, (string Title, string Content)[] sectionData = null, bool includeBanner = false, string severityLevel = "Critical", string status = "Active")
        {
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
.  . . .-~              __________________              ~-.  .    /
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

            // Build advisory metadata (severity and status)
            string metadataHtml = @"
<div class='advisory-metadata'>
    <div class='metadata-item'>
        <span class='metadata-label'>Severity Level:</span>
        <span class='metadata-value severity-" + severityLevel.ToLower() + @"'>" + WebUtility.HtmlEncode(severityLevel) + @"</span>
    </div>
    <div class='metadata-item'>
        <span class='metadata-label'>Status:</span>
        <span class='metadata-value status-" + status.ToLower() + @"'>" + WebUtility.HtmlEncode(status) + @"</span>
    </div>
</div>";

            // Build sections HTML with titles and content
            string sectionsHtml = "";
            if (sectionData != null && sectionData.Length > 0)
            {
                foreach (var section in sectionData)
                {
                    if (!string.IsNullOrWhiteSpace(section.Title))
                    {
                        sectionsHtml += @"<h2>" + WebUtility.HtmlEncode(section.Title) + @"</h2>";
                        
                        if (!string.IsNullOrWhiteSpace(section.Content))
                        {
                            // Check if content contains HTML tags (indicating rich content)
                            if (section.Content.Contains("<") && section.Content.Contains(">"))
                            {
                                // Content is already HTML, use it directly
                                sectionsHtml += @"<div class='section-content'>" + section.Content + @"</div>";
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

            // Build HTML content with advisory name as H1, metadata, sections as H2, ASCII art, link to CSS, and include JS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<title>" + WebUtility.HtmlEncode(advisoryName) + @"</title>
<link rel='stylesheet' type='text/css' href='css/style.css'>
<script src='js/script.js'></script>
</head>
<body" + bodyClass + @">" + bannerHtml + @"
<h1>" + WebUtility.HtmlEncode(advisoryName) + @"</h1>" + metadataHtml + @"
" + sectionsHtml + @"
<pre>" + asciiArt + @"</pre>" + bottomBannerHtml + @"
</body>
</html>";

            return htmlContent;
        }
    }
}