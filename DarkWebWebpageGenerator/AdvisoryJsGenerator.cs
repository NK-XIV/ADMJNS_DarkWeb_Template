namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// JavaScript generator specifically for Advisory pages
    /// </summary>
    public static class AdvisoryJsGenerator
    {
        /// <summary>
        /// Generates JavaScript content for the Advisory page
        /// </summary>
        /// <returns>JavaScript content as string</returns>
        public static string GenerateJs()
        {
            return @"window.onload = function() {
    alert('Welcome to the Advisory ASCII Art page!');
};";
        }
    }
}