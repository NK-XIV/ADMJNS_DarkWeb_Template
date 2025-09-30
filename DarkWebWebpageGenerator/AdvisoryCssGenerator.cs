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

/* Section content style */
.section-content {
    color: #ccc;
    font-family: monospace;
    margin: 10px 0 20px 20px;
    line-height: 1.5;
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

            // Add banner-specific CSS if needed
            string bannerCss = "";
            if (includeBanner)
            {
                bannerCss = @"

/* Exercise Banner Styles */
#exercise-banner {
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
}

/* Body padding adjustment when banner is present */
body.with-banner {
    padding-top: 70px !important;
}";
            }

            return baseCss + bannerCss;
        }
    }
}