namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// HTML generator specifically for Forum pages
    /// </summary>
    public static class ForumHtmlGenerator
    {
        /// <summary>
        /// Generates HTML content for the Forum page with ASCII art and exercise banners
        /// </summary>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtml()
        {
            // Define ASCII art for the forum page - represents a computer/server rack
            string asciiArt = @"
   ---------------------------.
 `/""""/""""/|""|'|""||""|   ' \.
 /    /    / |__| |__||__|      |
/----------=====================|
| \  /V\  /    _.               |
|()\ \W/ /()   _            _   |
|   \   /     / \          / \  |-( )
=C========C==_| ) |--------| ) _/==] _-{_}_)
 \_\_/__..  \_\_/_ \_\_/ \_\_/__.__.
";

            // Define exercise banner HTML - big red text to indicate this is not a real website
            string exerciseBanner = @"
<div style='background-color:#ff0000;color:#ffffff;text-align:center;padding:20px;margin:10px 0;border:5px solid #cc0000;font-size:48px;font-weight:bold;font-family:Arial,sans-serif;text-shadow:2px 2px 4px #000000;'>
    EXERCISE EXERCISE EXERCISE
    <div style='font-size:24px;margin-top:10px;'>THIS IS NOT A REAL WEBSITE</div>
</div>";

            // Create HTML document with exercise banners at top and bottom, ASCII art, CSS link, and JS include
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Forum ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='style.css'>
    <script src='script.js'></script>
</head>
<body style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>" + 
    exerciseBanner + @"
<pre>" + asciiArt + @"</pre>" + 
    exerciseBanner + @"
</body>
</html>";

            return htmlContent;
        }
    }
}