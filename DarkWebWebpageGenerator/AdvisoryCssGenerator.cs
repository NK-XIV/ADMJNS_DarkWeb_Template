namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// CSS generator specifically for Advisory pages
    /// </summary>
    public static class AdvisoryCssGenerator
    {
        /// <summary>
        /// Generates CSS content for the Advisory page
        /// </summary>
        /// <param name="includeBanner">Whether to include banner-related CSS styles</param>
        /// <returns>CSS content as string</returns>
        public static string GenerateCss(bool includeBanner = false)
        {
            string baseCss = @"/* Base body and pre styles */
body, pre {
    font-weight: bold;
}

/* Main body styling */
body {
    background: #111;
    color: #ddd;
    font-family: monospace;
    padding: 20px;
}

/* Main heading style */
h1 {
    color: #fff;
    text-align: center;
    font-family: monospace;
    font-weight: bold;
    margin-bottom: 30px;
}

/* Section heading style */
h2 {
    color: #ddd;
    text-align: left;
    font-family: monospace;
    font-weight: bold;
    margin: 20px 0;
    font-size: 1.5em;
}

/* Sub-heading style (h3) */
h3 {
    color: #ccc;
    text-align: left;
    font-family: monospace;
    font-weight: bold;
    margin: 15px 0 10px 0;
    font-size: 1.3em;
}

/* Section content style */
.section-content {
    color: #ccc;
    font-family: monospace;
    margin: 10px 0 20px 20px;
    line-height: 1.5;
}

/* Enhanced formatting styles for rich text content */
.section-content p {
    margin: 10px 0;
    line-height: 1.6;
}

/* Bold text styling - ensuring visibility */
.section-content strong,
.section-content b,
strong,
b {
    font-weight: bold;
    color: #fff;
    text-shadow: 0 0 1px rgba(255, 255, 255, 0.3);
}

/* Italic text styling */
.section-content em,
.section-content i,
em,
i {
    font-style: italic;
    color: #f0f0f0;
}

/* Underlined text styling */
.section-content u,
u {
    text-decoration: underline;
    text-decoration-color: #7289DA;
}

/* Link styling within content */
.section-content a,
a {
    color: #7289DA;
    text-decoration: underline;
    font-weight: bold;
}

.section-content a:hover,
a:hover {
    color: #5B6EAE;
    text-shadow: 0 0 2px rgba(114, 137, 218, 0.5);
}

/* List styling */
.section-content ul,
.section-content ol,
ul,
ol {
    margin: 15px 0;
    padding-left: 30px;
    color: #ccc;
}

.section-content li,
li {
    margin: 5px 0;
    line-height: 1.5;
}

/* Ensure nested formatting is preserved */
.section-content li strong,
.section-content li b,
li strong,
li b {
    font-weight: bold;
    color: #fff;
}

.section-content li em,
.section-content li i,
li em,
li i {
    font-style: italic;
    color: #f0f0f0;
}

.section-content li u,
li u {
    text-decoration: underline;
    text-decoration-color: #7289DA;
}

/* Advisory metadata styling */
.advisory-metadata {
    margin: 20px 0 30px 0;
    padding: 15px;
    background: #222;
    border: 1px solid #444;
    border-radius: 5px;
}

.metadata-item {
    margin: 8px 0;
    font-family: monospace;
    font-size: 16px;
}

.metadata-label {
    color: #aaa;
    font-weight: bold;
    margin-right: 10px;
}

.metadata-value {
    font-weight: bold;
    padding: 4px 8px;
    border-radius: 3px;
}

/* Severity level colors */
.severity-critical {
    background-color: #dc3545;
    color: white;
}

.severity-high {
    background-color: #fd7e14;
    color: white;
}

.severity-medium {
    background-color: #ffc107;
    color: black;
}

.severity-low {
    background-color: #28a745;
    color: white;
}

/* Status colors */
.status-active {
    background-color: #dc3545;
    color: white;
}

.status-monitoring {
    background-color: #ffc107;
    color: black;
}

.status-resolved {
    background-color: #28a745;
    color: white;
}";

            // Add banner-specific CSS if needed - matches ForumPage styling exactly
            string bannerCss = "";
            if (includeBanner)
            {
                bannerCss = GetExerciseBannerCss();
            }

            string tableCss = @"
/* Table styling */
table {
    border-collapse: collapse;
    width: 100%;
    margin: 15px 0;
    background: #2C2F33;
    border: 1px solid #7289DA;
    border-radius: 4px;
    overflow: hidden;
}

table th,
table td {
    border: 1px solid #484B51;
    padding: 12px 15px;
    text-align: left;
    font-family: monospace;
    color: #ccc;
    vertical-align: top;
}

table th {
    background: #484B51;
    color: #fff;
    font-weight: bold;
    text-align: center;
    border-bottom: 2px solid #7289DA;
}

table tr:nth-child(even) {
    background: rgba(114, 137, 218, 0.1);
}

table tr:hover {
    background: rgba(114, 137, 218, 0.2);
}

/* Ensure table text formatting is preserved */
table th strong,
table td strong,
table th b,
table td b {
    font-weight: bold;
    color: #fff;
}

table th em,
table td em,
table th i,
table td i {
    font-style: italic;
    color: #f0f0f0;
}

table th u,
table td u {
    text-decoration: underline;
    text-decoration-color: #7289DA;
}

table th a,
table td a {
    color: #7289DA;
    text-decoration: underline;
    font-weight: bold;
}

table th a:hover,
table td a:hover {
    color: #5B6EAE;
    text-shadow: 0 0 2px rgba(114, 137, 218, 0.5);
}";

            return baseCss + tableCss + bannerCss;
        }

        /// <summary>
        /// Gets the exercise banner CSS styles with sticky positioning - matches ForumPage exactly
        /// </summary>
        /// <returns>Exercise banner CSS as string</returns>
        private static string GetExerciseBannerCss()
        {
            return @"/** Exercise Banner CSS - Sticky Positioning **/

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
    }
}