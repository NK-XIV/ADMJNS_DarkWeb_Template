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
        /// <returns>CSS content as string</returns>
        public static string GenerateCss()
        {
            return @"body, pre {
    font-weight: bold;
}

h1 {
    font-weight: bold;
    margin-bottom: 30px;
}

h2 {
    font-weight: bold;
    margin: 20px 0;
    font-size: 1.5em;
}";
        }
    }
}