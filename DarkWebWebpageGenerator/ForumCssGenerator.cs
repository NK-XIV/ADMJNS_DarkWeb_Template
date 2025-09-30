using System;
using System.IO;
using System.Text;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// CSS generator specifically for Forum pages
    /// </summary>
    public static class ForumCssGenerator
    {
        /// <summary>
        /// Generates CSS content for the Forum page using the template file
        /// </summary>
        /// <returns>CSS content as string</returns>
        public static string GenerateCss()
        {
            try
            {
                // Load the forum CSS template
                string cssTemplatePath = Path.Combine("Templates", "css", "forumtemplate.css");
                
                // If not found in output directory, try the project source directory
                if (!File.Exists(cssTemplatePath))
                {
                    // Get the project root directory (go up from bin\Debug)
                    string projectRoot = Path.GetDirectoryName(Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory));
                    cssTemplatePath = Path.Combine(projectRoot, "Templates", "css", "forumtemplate.css");
                }
                
                string cssTemplate = File.ReadAllText(cssTemplatePath, Encoding.UTF8);
                
                // Add the exercise banner animation styles to the template CSS
                string exerciseBannerCss = @"

/* Exercise banner styles - indicates this is not a real website */
div[style*='background-color:#ff0000'] {
    animation: pulse 2s infinite;
    box-shadow: 0 0 20px #ff0000;
    border-radius: 10px;
}

@keyframes pulse {
    0% { opacity: 1; }
    50% { opacity: 0.7; }
    100% { opacity: 1; }
}";
                
                return cssTemplate + exerciseBannerCss;
            }
            catch (Exception ex)
            {
                // Fallback CSS if template loading fails
                return GenerateFallbackCss($"/* Error loading CSS template: {ex.Message} */");
            }
        }
        
        /// <summary>
        /// Generates fallback CSS if template loading fails
        /// </summary>
        private static string GenerateFallbackCss(string errorComment)
        {
            return $@"{errorComment}

body {{
    margin: 0;
    font-family: 'Inter', sans-serif;
    background-color: #111;
    color: #ddd;
    line-height: 1.6;
    padding: 20px;
}}

pre {{
    font-weight: bold;
}}

/* Exercise banner styles - indicates this is not a real website */
div[style*='background-color:#ff0000'] {{
    animation: pulse 2s infinite;
    box-shadow: 0 0 20px #ff0000;
    border-radius: 10px;
}}

@keyframes pulse {{
    0% {{ opacity: 1; }}
    50% {{ opacity: 0.7; }}
    100% {{ opacity: 1; }}
}}

/* Basic forum styles */
header {{
    background-color: #f46f6f;
    border-bottom: 1px solid #e0e0e0;
    padding: 1.5rem 1rem;
    text-align: center;
}}

header h1 {{
    margin: 0;
    font-size: 1.8rem;
    color: #222;
}}

nav {{
    margin-top: 1rem;
    display: flex;
    justify-content: center;
    gap: 1.5rem;
    flex-wrap: wrap;
}}

nav a {{
    text-decoration: none;
    color: #555;
    font-weight: 500;
    padding: 0.4rem 0.8rem;
    border-radius: 6px;
    transition: background-color 0.2s ease;
}}

nav a.active,
nav a:hover {{
    background-color: #ffb7b7;
    color: #000;
}}

.post-box {{
    background-color: #fadddd;
    border: 1px solid #ddd;
    border-radius: 12px;
    padding: 1.5rem;
    box-shadow: 0 2px 4px rgba(0,0,0,0.03);
    margin-bottom: 2rem;
}}

.reply-box {{
    background-color: #f8f8f8;
    border-left: 4px solid #ccc;
    border-radius: 10px;
    padding: 1rem;
    margin-top: 2rem;
}}";
        }
    }
}