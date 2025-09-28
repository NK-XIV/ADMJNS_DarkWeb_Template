using System;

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

            // Build sections HTML
            string sectionsHtml = "";
            if (sections != null && sections.Length > 0)
            {
                foreach (var section in sections)
                {
                    if (!string.IsNullOrWhiteSpace(section))
                    {
                        sectionsHtml += @"<h2 style='color:#ddd;text-align:left;font-family:monospace;margin:20px 0;'>" + section + @"</h2>";
                    }
                }
            }

            // Build HTML content with advisory name as H1, sections as H2, ASCII art, link to CSS, and include JS
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>" + advisoryName + @"</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
    <script src='script.js'></script>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>
<h1 style='color:#fff;text-align:center;font-family:monospace;'>" + advisoryName + @"</h1>
" + sectionsHtml + @"
<pre>" + asciiArt + @"</pre>
</body>
</html>";

            return htmlContent;
        }
    }
}