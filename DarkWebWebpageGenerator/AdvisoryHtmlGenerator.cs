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
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtmlWithContent(string advisoryName, (string Title, string Content)[] sectionData = null, bool includeBanner = false)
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

            // Build banner HTML if requested
            string bannerHtml = "";
            string bodyClass = "";
            if (includeBanner)
            {
                bannerHtml = @"
    <!-- Exercise Banner -->
    <div id='exercise-banner'>
        EXERCISE EXERCISE EXERCISE
    </div>";
                bodyClass = " class='with-banner'";
            }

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
                            // Convert line breaks to HTML and encode content
                            string encodedContent = WebUtility.HtmlEncode(section.Content);
                            encodedContent = encodedContent.Replace("\r\n", "<br>").Replace("\n", "<br>").Replace("\r", "<br>");
                            
                            sectionsHtml += @"<div class='section-content'>" + encodedContent + @"</div>";
                        }
                    }
                }
            }

            // Build HTML content with advisory name as H1, sections as H2, ASCII art, link to CSS, and include JS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>" + WebUtility.HtmlEncode(advisoryName) + @"</title>
    <link rel='stylesheet' type='text/css' href='css/style.css'>
    <script src='js/script.js'></script>
</head>
<body" + bodyClass + @">" + bannerHtml + @"
<h1>" + WebUtility.HtmlEncode(advisoryName) + @"</h1>
" + sectionsHtml + @"
<pre>" + asciiArt + @"</pre>
</body>
</html>";

            return htmlContent;
        }
    }
}