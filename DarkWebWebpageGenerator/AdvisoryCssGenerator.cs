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
}";

            // Add banner-specific CSS if needed
            string bannerCss = "";
            if (includeBanner)
            {
                bannerCss = @"/***************************************************************************\
* Exercise Banner Styles
\***************************************************************************/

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