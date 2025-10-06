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
            return @"// Advisory Page JavaScript

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', function() {
  // Mobile menu toggle logic
  const menuButton = document.getElementById('menuButton');
  const mobileMenu = document.getElementById('mobileMenu');
  const iconMenu = document.getElementById('iconMenu');
  const iconClose = document.getElementById('iconClose');

  if (menuButton && mobileMenu && iconMenu && iconClose) {
    menuButton.addEventListener('click', () => {
      const isOpen = !mobileMenu.classList.contains('hidden');
      mobileMenu.classList.toggle('hidden');
      iconMenu.classList.toggle('hidden', !isOpen ? true : false);
      iconClose.classList.toggle('hidden', !isOpen ? false : true);
      menuButton.setAttribute('aria-expanded', String(!isOpen));
    });
  }
});";
        }
    }
}