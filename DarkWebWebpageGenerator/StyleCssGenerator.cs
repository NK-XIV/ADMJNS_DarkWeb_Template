using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// CSS generator specifically for Advisory home pages (style.css)
    /// </summary>
    public static class StyleCssGenerator
    {
        /// <summary>
        /// Generates CSS content for the Advisory home page
        /// </summary>
        /// <param name="includeBanner">Whether to include styles for exercise banner</param>
        /// <returns>CSS content as string</returns>
        public static string GenerateCss(bool includeBanner = false)
        {
            string bannerStyles = includeBanner ? @"
/* Exercise Banner Styles - Fixed Positioning for Home Page */
.exercise-banner {
  position: fixed;
  left: 0;
  width: 100%;
  background-color: #dc2626;
  color: white;
  text-align: center;
  padding: 0.5rem 0;
  font-weight: bold;
  font-size: 0.875rem;
  z-index: 9999;
  border: 2px solid #ffffff;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.3);
}

/* Top banner specific styling */
.exercise-banner.top {
  top: 0;
  border-bottom: 2px solid #ffffff;
  border-top: none;
}

/* Bottom banner specific styling */
.exercise-banner.bottom {
  bottom: 0;
  border-top: 2px solid #ffffff;
  border-bottom: none;
  box-shadow: 0 -2px 4px rgba(0, 0, 0, 0.3);
}

.exercise-banner .container {
  max-width: 80rem;
  margin: 0 auto;
  padding: 0 1.5rem;
}

/* Body padding adjustment when banners are present */
body.with-banner {
  padding-top: 60px !important;
  padding-bottom: 60px !important;
  margin: 0 !important;
  min-height: 100vh;
  box-sizing: border-box;
}

/* Ensure no gaps between top banner and header */
body.with-banner .header {
  margin-top: 0 !important;
  margin-bottom: 0 !important;
}

/* Remove any default margins from the first element after body */
body.with-banner > *:first-child:not(.exercise-banner) {
  margin-top: 0 !important;
}

/* Ensure main content doesn't overlap with fixed banners */
body.with-banner .main-content,
body.with-banner .hero-section {
  margin-bottom: 0 !important;
  padding-bottom: 0 !important;
}

/* Prevent content from being hidden behind bottom banner */
body.with-banner > *:last-child:not(.exercise-banner) {
  margin-bottom: 0 !important;
}

/* Ensure proper spacing for the footer */
body.with-banner .footer {
  margin-bottom: 0 !important;
  padding-bottom: 1.5rem !important;
}

/* Handle scrollbar adjustments if needed */
html {
  overflow-x: hidden;
}

/* Ensure banners are always visible above other fixed elements */
.exercise-banner {
  pointer-events: auto;
}

/* Responsive adjustments for smaller screens */
@media (max-width: 768px) {
  body.with-banner {
    padding-top: 50px !important;
    padding-bottom: 50px !important;
  }
  
  .exercise-banner {
    font-size: 0.75rem;
    padding: 0.375rem 0;
  }
}

/* High contrast mode support */
@media (prefers-contrast: high) {
  .exercise-banner {
    border-width: 3px;
    border-color: #ffffff;
  }
}

/* Reduced motion support */
@media (prefers-reduced-motion: reduce) {
  .exercise-banner {
    transition: none;
  }
}" : "";

            return $@"/* Advisory Home Page Styles */

/* Base Styles */
* {{
  box-sizing: border-box;
}}

body {{
  margin: 0;
  font-family: mreavesxl, Helvetica, Arial, sans-serif;
  background-color: #0f172a;
  color: #1e293b;
}}

/* Paragraph styles - ensure normal weight */
p {{
  font-weight: normal;
}}

/* H2 heading styles */
h2 {{
  margin-top: 1.25rem;
  margin-bottom: 1.25rem;
  font-size: 2.25rem;
  font-weight: 800;
  line-height: 2.5rem;
}}

.container {{
  max-width: 80rem;
  margin: 0 auto;
  padding: 0 1.5rem;
}}

/* Header Styles */
.header {{
  background-color: #0f172a;
  border-bottom: 4px solid #2563eb;
}}

.header-top {{
  background-color: #020617;
  padding: 0.5rem 1.5rem;
}}

.header-top-content {{
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 0.75rem;
}}

.header-top-left {{
  color: #94a3b8;
}}

.header-top-links {{
  display: flex;
  align-items: center;
  gap: 1rem;
  color: #94a3b8;
}}

.header-top-links a {{
  color: #94a3b8;
  text-decoration: none;
  transition: color 0.2s;
}}

.header-top-links a:hover {{
  color: white;
}}

.nav {{
  padding: 1rem 1.5rem;
}}

.nav-content {{
  display: flex;
  align-items: center;
  justify-content: space-between;
}}

.nav-brand {{
  display: flex;
  align-items: center;
  gap: 1rem;
}}

.nav-logo {{
  background-color: #2563eb;
  padding: 0.625rem;
  border-radius: 0.375rem;
}}

.nav-logo svg {{
  width: 2rem;
  height: 2rem;
  color: white;
}}

.nav-title {{
  color: white;
  font-weight: bold;
  font-size: 1.25rem;
}}

.nav-subtitle {{
  color: #94a3b8;
  font-size: 0.875rem;
}}

.nav-links {{
  display: flex;
  align-items: center;
  gap: 1.5rem;
}}

.nav-links a {{
  color: white;
  text-decoration: none;
  font-weight: 500;
  transition: color 0.2s;
}}

.nav-links a:hover {{
  color: #60a5fa;
}}

.nav-search {{
  background: none;
  border: none;
  color: white;
  cursor: pointer;
  padding: 0;
  transition: color 0.2s;
}}

.nav-search:hover {{
  color: #60a5fa;
}}

.nav-search svg {{
  width: 1.25rem;
  height: 1.25rem;
}}

.mobile-menu-button {{
  background: none;
  border: none;
  color: white;
  cursor: pointer;
  padding: 0;
  display: none;
}}

.mobile-menu-button svg {{
  width: 1.5rem;
  height: 1.5rem;
}}

.mobile-menu {{
  margin-top: 1rem;
  padding-bottom: 1rem;
  padding-top: 1rem;
  border-top: 1px solid #1e293b;
  display: none;
}}

.mobile-menu.show {{
  display: block;
}}

.mobile-menu a {{
  display: block;
  color: white;
  text-decoration: none;
  font-weight: 500;
  margin-bottom: 0.75rem;
  transition: color 0.2s;
}}

.mobile-menu a:hover {{
  color: #60a5fa;
}}

/* Hero Section */
.hero-section {{
  background-color: #f1f5f9;
  border-bottom: 1px solid #cbd5e1;
}}

.hero-content {{
  padding: 2rem 0;
}}

.hero-main {{
  display: flex;
  align-items: flex-start;
  gap: 1rem;
}}

.hero-icon {{
  background-color: #dc2626;
  padding: 0.75rem;
  border-radius: 0.375rem;
  flex-shrink: 0;
}}

.hero-icon svg {{
  width: 2rem;
  height: 2rem;
  color: white;
}}

.hero-title {{
  font-size: 1.875rem;
  font-weight: bold;
  color: #0f172a;
  margin: 0 0 0.5rem 0;
}}

.hero-description {{
  font-size: 1.125rem;
  color: #334155;
  line-height: 1.6;
  max-width: 64rem;
  margin: 0;
}}

/* Main Content */
.main-content {{
  background-color: white;
}}

.content-wrapper {{
  padding: 2rem 0;
}}

.content-grid {{
  display: grid;
  gap: 2rem;
  grid-template-columns: 1fr;
}}

@media (min-width: 1024px) {{
  .content-grid {{
    grid-template-columns: 1fr 3fr;
  }}
}}

/* Sidebar */
.sidebar {{
  position: sticky;
  top: 1.5rem;
  background-color: #f8fafc;
  border: 1px solid #cbd5e1;
  border-radius: 0.5rem;
  padding: 1.5rem;
}}

.sidebar-title {{
  font-size: 1.125rem;
  font-weight: bold;
  color: #0f172a;
  margin: 0 0 1rem 0;
}}

.filter-group {{
  margin-bottom: 1.5rem;
}}

.filter-group:last-child {{
  margin-bottom: 0;
}}

.filter-label {{
  display: block;
  font-size: 0.875rem;
  font-weight: 600;
  color: #334155;
  margin-bottom: 0.5rem;
}}

.filter-select {{
  width: 100%;
  padding: 0.5rem 0.75rem;
  border: 1px solid #cbd5e1;
  border-radius: 0.375rem;
  background: white;
  color: #0f172a;
  font-size: 0.875rem;
}}

.filter-select:focus {{
  outline: none;
  border-color: #2563eb;
  box-shadow: 0 0 0 2px rgba(37, 99, 235, 0.2);
}}

.total-section {{
  margin-top: 1.5rem;
  padding-top: 1.5rem;
  border-top: 1px solid #cbd5e1;
}}

.total-label {{
  font-size: 0.875rem;
  font-weight: bold;
  color: #0f172a;
  margin: 0 0 0.5rem 0;
}}

.total-count {{
  font-size: 1.875rem;
  font-weight: bold;
  color: #2563eb;
}}

/* Advisory Cards */
.advisory-list {{
  display: flex;
  flex-direction: column;
  gap: 1rem;
}}

.advisory-card {{
  background: white;
  border: 1px solid #cbd5e1;
  border-radius: 0.5rem;
  transition: box-shadow 0.2s;
  cursor: pointer;
}}

.advisory-card:hover {{
  box-shadow: 0 10px 15px -3px rgba(0, 0, 0, 0.1);
}}

.advisory-card-link {{
  display: block;
  padding: 1.5rem;
  text-decoration: none;
  color: inherit;
}}

.advisory-badges {{
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.5rem;
  margin-bottom: 0.75rem;
}}

.severity-badge {{
  padding: 0.25rem 0.625rem;
  border-radius: 0.375rem;
  font-size: 0.75rem;
  font-weight: bold;
  text-transform: uppercase;
}}

.severity-critical {{
  background-color: #dc2626;
  color: white;
}}

.severity-high {{
  background-color: #ea580c;
  color: white;
}}

.severity-medium {{
  background-color: #ca8a04;
  color: white;
}}

.severity-low {{
  background-color: #16a34a;
  color: white;
}}

.status-badge {{
  padding: 0.25rem 0.625rem;
  border-radius: 0.375rem;
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
}}

.status-active {{
  background-color: #fef2f2;
  color: #991b1b;
  border: 1px solid #fecaca;
}}

.status-monitoring {{
  background-color: #fefce8;
  color: #a16207;
  border: 1px solid #fde68a;
}}

.status-resolved {{
  background-color: #f0fdf4;
  color: #166534;
  border: 1px solid #bbf7d0;
}}

.reference-number {{
  color: #64748b;
  font-size: 0.75rem;
  font-family: 'Courier New', monospace;
}}

.category-badge {{
  padding: 0.25rem 0.625rem;
  background-color: #f1f5f9;
  border-radius: 0.375rem;
  font-size: 0.75rem;
  font-weight: 500;
  color: #334155;
}}

.advisory-title {{
  font-size: 1.25rem;
  font-weight: bold;
  color: #0f172a;
  margin: 0 0 0.5rem 0;
  transition: color 0.2s;
}}

.advisory-card:hover .advisory-title {{
  color: #2563eb;
}}

.advisory-summary {{
  color: #334155;
  line-height: 1.6;
  margin: 0 0 1rem 0;
}}

.advisory-footer {{
  display: flex;
  align-items: center;
  justify-content: space-between;
  font-size: 0.875rem;
  color: #64748b;
}}

.advisory-date {{
  display: flex;
  align-items: center;
}}

.advisory-date svg {{
  width: 1rem;
  height: 1rem;
  margin-right: 0.5rem;
}}

.advisory-link {{
  display: flex;
  align-items: center;
  color: #2563eb;
  font-weight: 500;
  transition: color 0.2s;
}}

.advisory-link:hover {{
  color: #1d4ed8;
}}

.advisory-link svg {{
  width: 1rem;
  height: 1rem;
  margin-left: 0.25rem;
}}

/* Loading State */
.loading {{
  text-align: center;
  padding: 3rem 0;
  display: none;
}}

.loading.show {{
  display: block;
}}

.spinner {{
  display: inline-block;
  width: 3rem;
  height: 3rem;
  border: 4px solid #cbd5e1;
  border-top-color: #2563eb;
  border-radius: 50%;
  animation: spin 1s linear infinite;
}}

@keyframes spin {{
  to {{
    transform: rotate(360deg);
  }}
}}

.loading-text {{
  margin-top: 1rem;
  color: #64748b;
}}

/* Empty State */
.empty-state {{
  text-align: center;
  padding: 3rem 0;
  background-color: #f8fafc;
  border: 1px solid #cbd5e1;
  border-radius: 0.5rem;
  display: none;
}}

.empty-state.show {{
  display: block;
}}

.empty-icon {{
  width: 4rem;
  height: 4rem;
  color: #94a3b8;
  margin: 0 auto 1rem auto;
}}

.empty-text {{
  color: #64748b;
  font-size: 1.125rem;
}}

/* Footer */
.footer {{
  background-color: #0f172a;
  color: #cbd5e1;
  border-top: 4px solid #2563eb;
}}

.footer-content {{
  padding: 3rem 0;
}}

.footer-grid {{
  display: grid;
  gap: 2rem;
  margin-bottom: 2rem;
}}

@media (min-width: 768px) {{
  .footer-grid {{
    grid-template-columns: repeat(4, 1fr);
  }}
}}

.footer-section {{}}

.footer-brand {{
  display: flex;
  align-items: center;
  gap: 0.75rem;
  margin-bottom: 1rem;
}}

.footer-logo {{
  background-color: #2563eb;
  padding: 0.5rem;
  border-radius: 0.375rem;
}}

.footer-logo svg {{
  width: 1.5rem;
  height: 1.5rem;
  color: white;
}}

.footer-brand-text {{
  color: white;
  font-weight: bold;
}}

.footer-description {{
  font-size: 0.875rem;
  color: #94a3b8;
  line-height: 1.6;
  margin: 0;
}}

.footer-title {{
  color: white;
  font-weight: bold;
  margin: 0 0 1rem 0;
}}

.footer-links {{
  list-style: none;
  margin: 0;
  padding: 0;
}}

.footer-links li {{
  margin-bottom: 0.5rem;
}}

.footer-links a {{
  font-size: 0.875rem;
  color: #cbd5e1;
  text-decoration: none;
  transition: color 0.2s;
}}

.footer-links a:hover {{
  color: white;
}}

.footer-bottom {{
  padding-top: 2rem;
  border-top: 1px solid #1e293b;
}}

.footer-bottom-content {{
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 1rem;
  font-size: 0.875rem;
}}

@media (min-width: 768px) {{
  .footer-bottom-content {{
    flex-direction: row;
    justify-content: space-between;
  }}
}}

.footer-copyright {{
  color: #94a3b8;
  margin: 0;
}}

.footer-bottom-links {{
  display: flex;
  gap: 1.5rem;
}}

.footer-bottom-links a {{
  color: #94a3b8;
  text-decoration: none;
  transition: color 0.2s;
}}

.footer-bottom-links a:hover {{
  color: white;
}}

/* Responsive */
@media (max-width: 767px) {{
  .nav-links {{
    display: none;
  }}
  
  .mobile-menu-button {{
    display: block;
  }}
  
  .hero-main {{
    flex-direction: column;
    align-items: flex-start;
  }}
  
  .hero-title {{
    font-size: 1.5rem;
  }}
  
  .content-grid {{
    gap: 1rem;
  }}
}}

/* Utility Classes */
.hidden {{
  display: none !important;
}}

.sr-only {{
  position: absolute;
  width: 1px;
  height: 1px;
  padding: 0;
  margin: -1px;
  overflow: hidden;
  clip: rect(0, 0, 0, 0);
  white-space: nowrap;
  border: 0;
}}{bannerStyles}";
        }
    }
}