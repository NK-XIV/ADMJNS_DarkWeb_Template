namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// CSS generator specifically for Forum pages
    /// </summary>
    public static class ForumCssGenerator
    {
        /// <summary>
        /// Generates CSS content for the Forum page
        /// </summary>
        /// <returns>CSS content as string</returns>
        public static string GenerateCss()
        {
            return @"body, pre {
    font-weight: bold;
}

/* Ensure exercise banner is always visible and prominent */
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
        }
    }
}