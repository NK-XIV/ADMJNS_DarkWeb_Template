using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// HTML generator specifically for Forum pages
    /// </summary>
    public static class ForumHtmlGenerator
    {
        private static readonly Random _random = new Random();

        /// <summary>
        /// Generates HTML content for the Forum page using the template file and UI inputs
        /// </summary>
        /// <param name="includeBanner">Whether to include the exercise banner in the HTML</param>
        /// <returns>Complete HTML content as string</returns>
        public static string GenerateHtml(bool includeBanner = true)
        {
            try
            {
                // Load the forum template - fix path resolution for built application
                string appBaseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string templatePath = Path.Combine(appBaseDirectory, "Templates", "forumtemplate.html");
        
                // If not found in base directory, try relative path as fallback
                if (!File.Exists(templatePath))
                {
                    templatePath = Path.Combine("Templates", "forumtemplate.html");
                }
   
                string htmlTemplate = File.ReadAllText(templatePath, Encoding.UTF8);

                // Protect placeholder sections by temporarily replacing them with markers
                var (htmlWithProtectedPlaceholders, placeholderMap) = ProtectPlaceholderSections(htmlTemplate);

                // Replace navigation items
                htmlWithProtectedPlaceholders = ReplaceNavigationItems(htmlWithProtectedPlaceholders);

                // Replace the main post content
                htmlWithProtectedPlaceholders = ReplacePostContent(htmlWithProtectedPlaceholders);

                // Replace comments/replies
                htmlWithProtectedPlaceholders = ReplaceComments(htmlWithProtectedPlaceholders);

                // Add Advisory-style exercise banners (top and bottom) only if includeBanner is true
                if (includeBanner)
                {
                    htmlWithProtectedPlaceholders = AddAdvisoryStyleExerciseBanners(htmlWithProtectedPlaceholders);
                }

                // Restore placeholder sections
                string finalHtml = RestorePlaceholderSections(htmlWithProtectedPlaceholders, placeholderMap);

                return finalHtml;
            }
            catch (Exception ex)
            {
                // Fallback to ASCII art if template loading fails
                return GenerateFallbackHtml($"Error loading template: {ex.Message}", includeBanner);
            }
        }

        /// <summary>
        /// Protects {PLACEHOLDER} sections by temporarily replacing them with unique markers,
        /// so they are ignored during regex operations but preserved in the final output
        /// </summary>
        /// <param name="html">HTML content with {PLACEHOLDER} sections</param>
        /// <returns>Tuple of HTML with protected placeholders and the mapping for restoration</returns>
        private static (string html, Dictionary<string, string> placeholderMap) ProtectPlaceholderSections(string html)
        {
            var placeholderMap = new Dictionary<string, string>();
            int placeholderIndex = 0;

            // Pattern to match content between {PLACEHOLDER} tags (including the tags and everything between them)
            string pattern = @"<!---\s*\{PLACEHOLDER\}.*?\{PLACEHOLDER\}\s*--->";
            
            string result = Regex.Replace(html, pattern, match =>
            {
                string marker = $"__PROTECTED_PLACEHOLDER_{placeholderIndex++}__";
                placeholderMap[marker] = match.Value;
                return marker;
            }, RegexOptions.Singleline | RegexOptions.IgnoreCase);

            // Also handle cases where the placeholder tags might not be in comments
            pattern = @"\{PLACEHOLDER\}.*?\{PLACEHOLDER\}";
            result = Regex.Replace(result, pattern, match =>
            {
                string marker = $"__PROTECTED_PLACEHOLDER_{placeholderIndex++}__";
                placeholderMap[marker] = match.Value;
                return marker;
            }, RegexOptions.Singleline | RegexOptions.IgnoreCase);

            return (result, placeholderMap);
        }

        /// <summary>
        /// Restores the original placeholder sections from the protection markers
        /// </summary>
        /// <param name="html">HTML content with protection markers</param>
        /// <param name="placeholderMap">Mapping of markers to original placeholder content</param>
        /// <returns>HTML with original placeholder sections restored</returns>
        private static string RestorePlaceholderSections(string html, Dictionary<string, string> placeholderMap)
        {
            string result = html;
            foreach (var kvp in placeholderMap)
            {
                result = result.Replace(kvp.Key, kvp.Value);
            }
            return result;
        }

        /// <summary>
        /// Generates a random color based on username for consistent coloring
        /// </summary>
        /// <param name="username">The username to generate color for</param>
        /// <returns>Hex color string (e.g., "#FF5733")</returns>
        private static string GenerateRandomColor(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                username = "default";

            // Use username hash for consistent color per user
            int hash = username.GetHashCode();
            var seededRandom = new Random(Math.Abs(hash));

            // Generate a vibrant color by ensuring good saturation and brightness
            int hue = seededRandom.Next(0, 360);
            int saturation = seededRandom.Next(60, 100); // 60-100% saturation for vibrant colors
            int lightness = seededRandom.Next(35, 65);   // 35-65% lightness for good contrast with white text

            // Convert HSL to RGB
            var rgb = HslToRgb(hue, saturation, lightness);
            
            return $"#{rgb.r:X2}{rgb.g:X2}{rgb.b:X2}";
        }

        /// <summary>
        /// Converts HSL color values to RGB
        /// </summary>
        private static (byte r, byte g, byte b) HslToRgb(int h, int s, int l)
        {
            double hue = h / 360.0;
            double saturation = s / 100.0;
            double lightness = l / 100.0;

            double c = (1 - Math.Abs(2 * lightness - 1)) * saturation;
            double x = c * (1 - Math.Abs((hue * 6) % 2 - 1));
            double m = lightness - c / 2;

            double r, g, b;

            if (hue < 1.0 / 6)
            {
                r = c; g = x; b = 0;
            }
            else if (hue < 2.0 / 6)
            {
                r = x; g = c; b = 0;
            }
            else if (hue < 3.0 / 6)
            {
                r = 0; g = c; b = x;
            }
            else if (hue < 4.0 / 6)
            {
                r = 0; g = x; b = c;
            }
            else if (hue < 5.0 / 6)
            {
                r = x; g = 0; b = c;
            }
            else
            {
                r = c; g = 0; b = x;
            }

            return (
                (byte)Math.Round((r + m) * 255),
                (byte)Math.Round((g + m) * 255),
                (byte)Math.Round((b + m) * 255)
            );
        }

        /// <summary>
        /// Adds Advisory-style exercise banners at the top and bottom of the HTML template
        /// </summary>
        private static string AddAdvisoryStyleExerciseBanners(string htmlTemplate)
        {
            // Define Advisory-style exercise banner HTML for top (fixed position)
            string topExerciseBanner = @"
<!-- Exercise Banner - Top -->
<div id='exercise-banner-top'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";

            // Define Advisory-style exercise banner HTML for bottom (static position)
            string bottomExerciseBanner = @"
<!-- Exercise Banner - Bottom -->
<div id='exercise-banner-bottom'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";

            // Add 'with-banner' class to body tag for proper CSS styling
            string bodyPattern = @"(<body[^>]*)(>)";
            string bodyReplacement = "$1 class='with-banner'$2";
            htmlTemplate = Regex.Replace(htmlTemplate, bodyPattern, bodyReplacement, RegexOptions.IgnoreCase);

            // Add top banner after opening body tag
            string bodyOpenPattern = @"(<body[^>]*>)";
            string bodyOpenReplacement = "$1" + topExerciseBanner;
            htmlTemplate = Regex.Replace(htmlTemplate, bodyOpenPattern, bodyOpenReplacement, RegexOptions.IgnoreCase);

            // Add bottom banner before closing body tag
            string bodyClosePattern = @"(</body>)";
            string bodyCloseReplacement = bottomExerciseBanner + "$1";
            htmlTemplate = Regex.Replace(htmlTemplate, bodyClosePattern, bodyCloseReplacement, RegexOptions.IgnoreCase);

            return htmlTemplate;
        }

        /// <summary>
        /// Replaces navigation items in the template with UI inputs
        /// </summary>
        private static string ReplaceNavigationItems(string htmlTemplate)
        {
            var navigationItems = ForumDataManager.NavigationItems;
            
            if (navigationItems.Count == 0)
            {
                // Keep default navigation if no custom items
                return htmlTemplate;
            }

            // Build navigation HTML from UI inputs
            var navBuilder = new StringBuilder();
            foreach (var navItem in navigationItems)
            {
                if (!string.IsNullOrWhiteSpace(navItem.Title))
                {
                    // For now, make all links point to the same page since it's a single page export
                    // In the future, this could be expanded to generate multiple pages
                    navBuilder.AppendLine($"            <a href=\"#\">{navItem.Title.Trim()}</a>");
                }
            }

            // Replace the navigation section
            // Look for the nav element and replace its content
            string navPattern = @"(<nav>\s*)(.*?)(\s*</nav>)";
            string navReplacement = "$1" + navBuilder.ToString() + "$3";

            return Regex.Replace(htmlTemplate, navPattern, navReplacement, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Replaces the main post content with the first post from UI
        /// </summary>
        private static string ReplacePostContent(string htmlTemplate)
        {
            var posts = ForumDataManager.Posts;
            
            if (posts.Count == 0)
            {
                return htmlTemplate;
            }

            var mainPost = posts[0]; // Use the first post as the main post

            // Replace post title
            htmlTemplate = ReplacePostTitle(htmlTemplate, mainPost.Subject);

            // Replace post author and timestamp with profile picture (using unified structure)
            htmlTemplate = ReplacePostAuthorAndTimestamp(htmlTemplate, mainPost.Username, mainPost.Timestamp, mainPost.ProfilePicture, mainPost.ProfilePictureFileName);

            // Replace post content with image support
            htmlTemplate = ReplacePostText(htmlTemplate, mainPost.Content, mainPost.Image, mainPost.ImageFileName);

            // Replace tags
            htmlTemplate = ReplacePostTags(htmlTemplate, mainPost);

            return htmlTemplate;
        }

        /// <summary>
        /// Replaces the post title in the template
        /// </summary>
        private static string ReplacePostTitle(string htmlTemplate, string title)
        {
            if (string.IsNullOrWhiteSpace(title))
                return htmlTemplate;

            // Look for h1 inside post-box section and replace its content
            string pattern = @"(<section\s+class=[""']post-box[""'][^>]*>.*?<h1[^>]*>)(.*?)(</h1>)";
            string replacement = "$1" + title.Trim() + "$3";
            
            return Regex.Replace(htmlTemplate, pattern, replacement, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Replaces the post author and timestamp in the template with profile picture support (unified with comment structure)
        /// </summary>
        private static string ReplacePostAuthorAndTimestamp(string htmlTemplate, string username, DateTime timestamp, System.Windows.Media.ImageSource profilePicture, string profilePictureFileName)
        {
            if (string.IsNullOrWhiteSpace(username))
                return htmlTemplate;

            // Format the timestamp for display
            string formattedTimestamp = FormatTimestamp(timestamp, "Posted");

            // Build profile picture HTML using the same structure as comments
            string profilePictureHtml = "";
            if (profilePicture != null && !string.IsNullOrEmpty(profilePictureFileName))
            {
                profilePictureHtml = $"<img src=\"images/{profilePictureFileName}\" alt=\"{username} profile\" class=\"profile-picture profile-picture-post\">";
            }
            else
            {
                // Use default profile picture image for the original poster instead of initials
                profilePictureHtml = $"<img src=\"images/default-profile.png\" alt=\"{username} profile\" class=\"profile-picture profile-picture-post\">";
            }

            // Create unified post header structure similar to comments
            string postHeaderHtml = $@"
                <div class=""post-header"">
                    {profilePictureHtml}
                    <div class=""post-info"">
                        <strong class=""post-author"">{username.Trim()}</strong>
                        <span class=""post-timestamp"">{formattedTimestamp}</span>
                    </div>
                </div>";

            // Look for the existing post-header structure and replace it
            string pattern = @"<div\s+class=[""']post-header[""']>.*?</div>\s*</div>";
            
            return Regex.Replace(htmlTemplate, pattern, postHeaderHtml, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Replaces the post content text in the template with image support
        /// </summary>
        private static string ReplacePostText(string htmlTemplate, string content, System.Windows.Media.ImageSource image, string imageFileName)
        {
            if (string.IsNullOrWhiteSpace(content))
                return htmlTemplate;

            // Build content with image if available
            var contentBuilder = new StringBuilder();
            contentBuilder.Append($"{content.Trim()}");
  
            string contentHtml = contentBuilder.ToString();

 // Look for the post-content paragraph and replace its content
            string pattern = @"(<p\s+class=[""']post-content[""'][^>]*>)(.*?)(</p>)";
        string replacement = "$1" + contentHtml + "$3";
            
     htmlTemplate = Regex.Replace(htmlTemplate, pattern, replacement, RegexOptions.Singleline | RegexOptions.IgnoreCase);

     // Add image after the post content if available
            if (image != null && !string.IsNullOrEmpty(imageFileName))
            {
    string imageHtml = $"\n     <img src=\"images/{imageFileName}\" alt=\"Post Image\" class=\"post-image\">";
       // Insert the image after the post-content paragraph and before the tags div
            // Fixed pattern to match actual template structure: </p> followed directly by <div class="tags">
        string imagePattern = @"(</p>\s*)(<div\s+class=[""']tags[""'])";
         string imageReplacement = "$1" + imageHtml + "\n\n        $2";
                htmlTemplate = Regex.Replace(htmlTemplate, imagePattern, imageReplacement, RegexOptions.Singleline | RegexOptions.IgnoreCase);
   }
        
            return htmlTemplate;
        }

        /// <summary>
        /// Replaces the post tags in the template
        /// </summary>
        private static string ReplacePostTags(string htmlTemplate, ForumPost post)
        {
            // Always replace tags section, even if there are no custom tags
            var tagsBuilder = new StringBuilder();
            
            if (post.Tags.Count > 0)
            {
                // Build tags HTML only if there are custom tags
                foreach (var tag in post.Tags)
                {
                    if (!string.IsNullOrWhiteSpace(tag.Text))
                    {
                        // Ensure tag starts with # if it doesn't already
                        string tagText = tag.Text.Trim();
                        if (!tagText.StartsWith("#"))
                        {
                            tagText = "#" + tagText;
                        }
                        tagsBuilder.AppendLine($"                    <span>{tagText}</span>");
                    }
                }
            }
            // If no custom tags or all tags are empty, tagsBuilder will be empty

            // Replace the tags div content (this will empty it if no custom tags)
            string tagsPattern = @"(<div\s+class=[""']tags[""']\s*>\s*)(.*?)(\s*</div>)";
            string tagsReplacement = "$1" + tagsBuilder.ToString() + "$3";

            return Regex.Replace(htmlTemplate, tagsPattern, tagsReplacement, RegexOptions.Singleline | RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Replaces comments/replies in the template with profile picture support
        /// </summary>
        private static string ReplaceComments(string htmlTemplate)
        {
            var comments = ForumDataManager.Comments;
            
            if (comments.Count == 0)
            {
                // Remove the existing reply-box section if no comments
                string pattern = @"\s*<section\s+class=[""']reply-box[""'][^>]*>.*?</section>";
                return Regex.Replace(htmlTemplate, pattern, "", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            }

            // Build comments HTML
            var commentsBuilder = new StringBuilder();
            foreach (var comment in comments)
            {
                if (!string.IsNullOrWhiteSpace(comment.Username) && !string.IsNullOrWhiteSpace(comment.Content))
                {
                    // Format the timestamp for display
                    string formattedTimestamp = FormatTimestamp(comment.Timestamp, "Replied");

                    // Build profile picture HTML for comment
                    string profilePictureHtml = "";
                    if (comment.ProfilePicture != null && !string.IsNullOrEmpty(comment.ProfilePictureFileName))
                    {
                        profilePictureHtml = $"<img src=\"images/{comment.ProfilePictureFileName}\" alt=\"{comment.Username} profile\" class=\"profile-picture profile-picture-comment\">";
                    }
                    else
                    {
                        // Use default profile picture or initials with random color
                        string initials = GetUserInitials(comment.Username);
                        string randomColor = GenerateRandomColor(comment.Username);
                        profilePictureHtml = $"<div class=\"profile-picture-placeholder profile-picture-comment\" style=\"background-color: {randomColor};\">{initials}</div>";
                    }

                    // Build comment content with image support and profile picture
                    var commentContentBuilder = new StringBuilder();
                    commentContentBuilder.AppendLine($"                <div class=\"comment-header\">");
                    commentContentBuilder.AppendLine($"                    {profilePictureHtml}");
                    commentContentBuilder.AppendLine($"                    <div class=\"comment-info\">");
                    commentContentBuilder.AppendLine($"                        <strong class=\"comment-author\">{comment.Username.Trim()}:</strong>");
                    commentContentBuilder.AppendLine($"                        <span class=\"comment-timestamp\">{formattedTimestamp}</span>");
                    commentContentBuilder.AppendLine($"                    </div>");
                    commentContentBuilder.AppendLine($"                </div>");
                    commentContentBuilder.AppendLine($"                <p class=\"comment-content\">{comment.Content.Trim()}</p>");
                    
                    if (comment.Image != null && !string.IsNullOrEmpty(comment.ImageFileName))
                    {
                        commentContentBuilder.AppendLine($"                <img src=\"images/{comment.ImageFileName}\" alt=\"Comment Image\" class=\"comment-image\">");
                    }

                    commentsBuilder.AppendLine($@"
                <section class=""reply-box"">
{commentContentBuilder}                </section>");
                }
            }

            // Replace the existing reply-box section(s)
            string replyPattern = @"(\s*<section\s+class=[""']reply-box[""'][^>]*>.*?</section>)";
            return Regex.Replace(htmlTemplate, replyPattern, commentsBuilder.ToString(), RegexOptions.Singleline | RegexOptions.IgnoreCase);
        }

        /// <summary>
        /// Gets user initials from username for placeholder profile pictures
        /// </summary>
        /// <param name="username">The username to extract initials from</param>
        /// <returns>User initials (1-2 characters)</returns>
        private static string GetUserInitials(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "?";

            // Split by common delimiters and take first letter of each part (max 2)
            var parts = username.Split(new char[] { ' ', '_', '-', '.', '@' }, StringSplitOptions.RemoveEmptyEntries);
            
            if (parts.Length >= 2)
            {
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
            }
            else if (parts.Length == 1 && parts[0].Length >= 2)
            {
                return parts[0].Substring(0, 2).ToUpper();
            }
            else if (parts.Length == 1 && parts[0].Length == 1)
            {
                return parts[0].ToUpper();
            }
            
            return username.Substring(0, Math.Min(2, username.Length)).ToUpper();
        }

        /// <summary>
        /// Formats a timestamp for display in the forum
        /// </summary>
        /// <param name="timestamp">The timestamp to format</param>
        /// <param name="action">The action text (e.g., "Posted" or "Replied")</param>
        /// <returns>Formatted timestamp string</returns>
        private static string FormatTimestamp(DateTime timestamp, string action)
        {
            // Format: "Posted on Aug 5th, 2025 15:32" or "Replied on Aug 5th, 2025 17:47"
            string month = timestamp.ToString("MMM");
            string day = GetDayWithSuffix(timestamp.Day);
            string year = timestamp.Year.ToString();
            string time = timestamp.ToString("HH:mm");

            return $"{action} on {month} {day}, {year} {time}";
        }

        /// <summary>
        /// Gets the day number with appropriate suffix (1st, 2nd, 3rd, 4th, etc.)
        /// </summary>
        /// <param name="day">The day number</param>
        /// <returns>Day with suffix</returns>
        private static string GetDayWithSuffix(int day)
        {
            if (day >= 11 && day <= 13)
            {
                return day + "th";
            }
            
            switch (day % 10)
            {
                case 1: return day + "st";
                case 2: return day + "nd";
                case 3: return day + "rd";
                default: return day + "th";
            }
        }

        /// <summary>
        /// Generates fallback HTML with ASCII art if template loading fails
        /// </summary>
        /// <param name="errorMessage">Error message to display</param>
        /// <param name="includeBanner">Whether to include the exercise banner</param>
        private static string GenerateFallbackHtml(string errorMessage, bool includeBanner = true)
        {
            // Simple ASCII art to avoid string escaping issues
            string asciiArt = @"
+---------------------------+
|        FORUM PAGE    |
|   TEMPLATE ERROR     |
| |
|       [ ASCII ART ]       |
+---------------------------+
";

  string bodyClass = includeBanner ? "with-banner" : "";
   string exerciseBanner = "";
string bottomBanner = "";

            if (includeBanner)
     {
// Define Advisory-style exercise banner HTML with additional warning line
                exerciseBanner = @"
<div id='exercise-banner-top'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
    <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";

         bottomBanner = @"
<div id='exercise-banner-bottom'>
    <div class='banner-main'>EXERCISE EXERCISE EXERCISE</div>
  <div class='banner-subtitle'>THIS IS NOT A REAL WEBSITE</div>
</div>";
   }

 // Create HTML document with conditional exercise banners, ASCII art, CSS link, and JS include
            string htmlContent = @"<!DOCTYPE html>
<html>
<head>
 <meta charset='utf-8'>
    <title>Forum ASCII Art</title>
    <link rel='stylesheet' type='text/css' href='css/forumtemplate.css'>
    <script src='js/forumtemplate.js'></script>
</head>
<body class='" + bodyClass + @"' style='background:#111;color:#ddd;font-family:monospace;padding:20px;'>" + 
    exerciseBanner + @"
<div style='color:#ff0000;'>" + errorMessage + @"</div>
<pre>" + asciiArt + @"</pre>" +
    bottomBanner + @"
</body>
</html>";

            return htmlContent;
        }
    }
}