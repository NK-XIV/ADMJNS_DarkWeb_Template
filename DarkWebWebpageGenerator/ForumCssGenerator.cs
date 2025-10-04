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
        /// <param name="includeBanner">Whether to include exercise banner CSS styles</param>
        /// <returns>CSS content as string</returns>
        public static string GenerateCss(bool includeBanner = true)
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
                
                // Add image styles
                string imageStyles = GetImageStyles();
                cssTemplate += imageStyles;
                
                // Add profile picture styles
                string profilePictureStyles = GetProfilePictureStyles();
                cssTemplate += profilePictureStyles;
                
                // Add the Advisory-style exercise banner CSS only if includeBanner is true
                if (includeBanner)
                {
                    string exerciseBannerCss = GetExerciseBannerCss();
                    return cssTemplate + exerciseBannerCss;
                }
                
                return cssTemplate;
            }
            catch (Exception ex)
            {
                // Fallback CSS if template loading fails
                return GenerateFallbackCss($"/* Error loading CSS template: {ex.Message} */", includeBanner);
            }
        }
        
        /// <summary>
        /// Gets the image styles for posts and comments
        /// </summary>
        /// <returns>Image CSS styles as string</returns>
        private static string GetImageStyles()
        {
            return @"/** Image Styles for Posts and Comments **/
.post-image {
    max-width: 100%;
    height: auto;
    border-radius: 8px;
    margin-top: 10px;
    margin-bottom: 10px;
    box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    display: block;
}

.comment-image {
    max-width: 300px;
    height: auto;
    border-radius: 6px;
    margin-top: 8px;
    margin-bottom: 8px;
    box-shadow: 0 1px 3px rgba(0,0,0,0.1);
    display: block;
}

/* Responsive image behavior */
@media (max-width: 768px) {
    .post-image,
    .comment-image {
        max-width: 100%;
    }
}

/* Image hover effects */
.post-image:hover,
.comment-image:hover {
    transform: scale(1.02);
    transition: transform 0.2s ease;
    cursor: pointer;
}";
        }

        /// <summary>
        /// Gets the profile picture styles for posts and comments - unified structure
        /// </summary>
        /// <returns>Profile picture CSS styles as string</returns>
        private static string GetProfilePictureStyles()
        {
            return @"/** Profile Picture Styles - Unified for Posts and Comments */
.profile-picture {
    width: 40px;
    height: 40px;
    border-radius: 50%;
    object-fit: cover;
    border: 2px solid #ddd;
    margin-right: 10px;
    flex-shrink: 0;
    background-color: #f0f0f0;
}

.profile-picture-comment {
    width: 32px;
    height: 32px;
    margin-right: 8px;
}

.profile-picture-post {
    width: 40px;
    height: 40px;
    margin-right: 10px;
}

/* Profile picture placeholder for users without uploaded images */
.profile-picture-placeholder {
    width: 40px;
    height: 40px;
    border-radius: 50%;
    /* Background color is now set inline via random generation */
    color: white;
    display: flex;
    align-items: center;
    justify-content: center;
    font-weight: bold;
    font-size: 14px;
    border: 2px solid #ddd;
    margin-right: 10px;
    flex-shrink: 0;
    text-transform: uppercase;
    line-height: 1;
}

.profile-picture-placeholder.profile-picture-comment {
    width: 32px;
    height: 32px;
    font-size: 12px;
    margin-right: 8px;
}

.profile-picture-placeholder.profile-picture-post {
    width: 40px;
    height: 40px;
    font-size: 14px;
    margin-right: 10px;
}

/* Unified header layout for posts and comments */
.post-header,
.comment-header {
    display: flex;
    align-items: center;
    margin-bottom: 8px;
}

.post-info,
.comment-info {
    display: flex;
    flex-direction: column;
    line-height: 1.2;
}

.post-author,
.comment-author {
    font-size: 0.9rem;
    color: #333;
    margin-bottom: 2px;
}

.post-timestamp,
.comment-timestamp {
    font-size: 0.8rem;
    color: #777;
}

/* Content alignment for consistent structure */
.post-content {
    margin: 0;
    line-height: 1.5;
}

.comment-content {
    margin: 0;
    margin-left: 40px; /* Align with profile picture */
    line-height: 1.5;
}

/* Enhanced styling for profile images */
.profile-picture-image {
    width: 40px;
    height: 40px;
    border-radius: 50%;
    object-fit: cover;
    border: 2px solid #ddd;
    margin-right: 10px;
    flex-shrink: 0;
    background-color: #f0f0f0;
    transition: all 0.2s ease;
}

.profile-picture-image.profile-picture-comment {
    width: 32px;
    height: 32px;
    margin-right: 8px;
}

.profile-picture-image.profile-picture-post {
    width: 40px;
    height: 40px;
    margin-right: 10px;
}

/* Responsive adjustments for all profile picture types */
@media (max-width: 768px) {
    .profile-picture,
    .profile-picture-image {
        width: 36px;
        height: 36px;
    }
    
    .profile-picture-placeholder {
        width: 36px;
        height: 36px;
        font-size: 13px;
    }
    
    .profile-picture-comment,
    .profile-picture-image.profile-picture-comment,
    .profile-picture-placeholder.profile-picture-comment {
        width: 28px;
        height: 28px;
        font-size: 11px;
    }
    
    .profile-picture-post,
    .profile-picture-image.profile-picture-post,
    .profile-picture-placeholder.profile-picture-post {
        width: 36px;
        height: 36px;
        font-size: 13px;
    }
    
    .comment-content {
        margin-left: 36px;
    }
}

/* Enhanced hover effects for profile pictures */
.profile-picture:hover,
.profile-picture-image:hover {
    transform: scale(1.05);
    transition: transform 0.2s ease;
    cursor: pointer;
    border-color: #007bff;
}

.profile-picture-placeholder:hover {
    opacity: 0.8;
    transition: opacity 0.2s ease;
    cursor: pointer;
    border-color: #007bff;
}

/* Border styling for profile pictures with images */
.profile-picture-image.has-image {
    border-color: #28a745;
    box-shadow: 0 0 0 1px rgba(40, 167, 69, 0.25);
}

/* Loading state for profile pictures */
.profile-picture-loading {
    background: linear-gradient(90deg, #f0f0f0 25%, #e0e0e0 50%, #f0f0f0 75%);
    background-size: 200% 100%;
    animation: profileLoading 1.5s infinite;
}

@keyframes profileLoading {
    0% {
        background-position: 200% 0;
    }
    100% {
        background-position: -200% 0;
    }
}

/* Profile picture error state */
.profile-picture-error {
    background-color: #f8d7da;
    border-color: #dc3545;
    color: #721c24;
}

/* Accessibility improvements */
.profile-picture-image:focus,
.profile-picture-placeholder:focus {
    outline: 2px solid #007bff;
    outline-offset: 2px;
}

/* High contrast mode support */
@media (prefers-contrast: high) {
    .profile-picture,
    .profile-picture-image,
    .profile-picture-placeholder {
        border-width: 3px;
        border-color: #000;
    }
}

/* Reduced motion support */
@media (prefers-reduced-motion: reduce) {
    .profile-picture:hover,
    .profile-picture-image:hover,
    .profile-picture-placeholder:hover {
        transform: none;
        transition: none;
    }
    
    .profile-picture-loading {
        animation: none;
        background: #f0f0f0;
    }
}";
        }
        
        /// <summary>
        /// Gets the exercise banner CSS styles with sticky positioning
        /// </summary>
        /// <returns>Exercise banner CSS as string</returns>
        private static string GetExerciseBannerCss()
        {
            return @"/** Exercise Banner CSS - Sticky Positioning */

/* Exercise Banner Styles - Top Banner (Fixed to Top) */
#exercise-banner-top {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    background-color: #cc0000;
    color: white;
    text-align: center;
    font-family: monospace;
    font-size: 18px;
    font-weight: bold;
    padding: 10px 0;
    z-index: 9999;
    border-bottom: 2px solid #ffffff;
    margin: 0;
    box-shadow: 0 2px 4px rgba(0, 0, 0, 0.3);
}

/* Exercise Banner Styles - Bottom Banner (Fixed to Bottom) */
#exercise-banner-bottom {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    background-color: #cc0000;
    color: white;
    text-align: center;
    font-family: monospace;
    font-size: 18px;
    font-weight: bold;
    padding: 10px 0;
    z-index: 9999;
    border-top: 2px solid #ffffff;
    margin: 0;
    box-shadow: 0 -2px 4px rgba(0, 0, 0, 0.3);
}

/* Main banner text styling for both banners */
#exercise-banner-top .banner-main,
#exercise-banner-bottom .banner-main {
    font-size: 18px;
    font-weight: bold;
    line-height: 1.2;
}

/* Subtitle text styling for both banners */
#exercise-banner-top .banner-subtitle,
#exercise-banner-bottom .banner-subtitle {
    font-size: 12px;
    font-weight: normal;
    margin-top: 2px;
    line-height: 1.2;
}

/* Body padding adjustment when banners are present */
body.with-banner {
    padding-top: 80px !important;
    padding-bottom: 80px !important;
    margin: 0 !important;
    min-height: 100vh;
    box-sizing: border-box;
}

/* Ensure no gaps between top banner and header */
body.with-banner header {
    margin-top: 0 !important;
    margin-bottom: 0 !important;
}

/* Remove any default margins from the first element after body */
body.with-banner > *:first-child:not(#exercise-banner-top) {
    margin-top: 0 !important;
}

/* Ensure main content doesn't overlap with fixed banners */
body.with-banner main {
    margin-bottom: 0 !important;
    padding-bottom: 0 !important;
}

/* Prevent content from being hidden behind bottom banner */
body.with-banner > *:last-child:not(#exercise-banner-bottom) {
    margin-bottom: 0 !important;
}

/* Ensure proper spacing for the content area */
body.with-banner .content-col,
body.with-banner main,
body.with-banner .exp_post {
    margin-bottom: 0 !important;
    padding-bottom: 20px !important;
}

/* Handle scrollbar adjustments if needed */
html {
    overflow-x: hidden;
}

/* Ensure banners are always visible above other fixed elements */
#exercise-banner-top,
#exercise-banner-bottom {
    pointer-events: auto;
}";
        }
        
        /// <summary>
        /// Generates fallback CSS if template loading fails
        /// </summary>
        /// <param name="errorComment">Error comment to include in CSS</param>
        /// <param name="includeBanner">Whether to include exercise banner CSS styles</param>
        private static string GenerateFallbackCss(string errorComment, bool includeBanner)
        {
            string baseCss = $@"{errorComment}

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
}}";

            // Add banner CSS if requested
            string bannerCss = "";
            if (includeBanner)
            {
                bannerCss = GetExerciseBannerCss();
            }

            // Add image styles
            string imageStyles = GetImageStyles();

            // Add profile picture styles
            string profilePictureStyles = GetProfilePictureStyles();

            string forumStyles = @"/** Basic forum styles */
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

            return baseCss + bannerCss + imageStyles + profilePictureStyles + forumStyles;
        }
    }
}