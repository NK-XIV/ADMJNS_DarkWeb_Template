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
body {
    background: #0f172a; /* slate-900 */
    color: #ddd;
    font-family: mreavesxl, Helvetica, Arial, sans-serif;
    margin: 0;
    padding: 0;
}

pre {
    font-weight: bold;
}

/* Paragraph styles - override body bold */
p {
    font-weight: normal;
}

/* H2 heading styles */
h2 {
    margin-top: 1.25rem;
    margin-bottom: 1.25rem;
    font-size: 2.25rem;
    font-weight: 800;
    line-height: 2.5rem;
}

/* Container styling */
.container {
    max-width: 80rem; /* max-w-7xl */
    margin: 0 auto;
    padding: 0 1.5rem; /* px-6 */
}

/* Header styling */
.header {
    background: #0f172a; /* bg-slate-900 */
    border-bottom: 4px solid #2563eb; /* border-blue-600 */
}

.header-top {
    background: #020617; /* bg-slate-950 */
    padding: 0.5rem 1.5rem; /* px-6 py-2 */
}

.header-top-content {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-size: 0.75rem; /* text-xs */
}

.header-top-left {
    color: #94a3b8; /* text-slate-400 */
}

.header-top-links {
    display: flex;
    align-items: center;
    gap: 1rem;
    color: #94a3b8; /* text-slate-400 */
}

.header-top-links a {
    color: #94a3b8;
    text-decoration: none;
    transition: color 0.15s ease-in-out;
}

.header-top-links a:hover {
    color: #ffffff;
}

/* Navigation styling */
.nav {
    padding: 1rem 1.5rem; /* py-4 px-6 */
}

.nav-content {
    display: flex;
    align-items: center;
    justify-content: space-between;
}

.nav-brand {
    display: flex;
    align-items: center;
    gap: 1rem; /* space-x-4 */
}

.nav-logo {
    background: #2563eb; /* bg-blue-600 */
    padding: 0.625rem; /* p-2.5 */
    border-radius: 0.25rem; /* rounded */
}

.nav-logo svg {
    width: 2rem; /* w-8 */
    height: 2rem; /* h-8 */
    color: white;
}

.nav-title {
    color: white;
    font-weight: bold;
    font-size: 1.25rem; /* text-xl */
}

.nav-subtitle {
    color: #94a3b8; /* text-slate-400 */
    font-size: 0.875rem; /* text-sm */
}

.nav-links {
    display: none;
    align-items: center;
    gap: 1.5rem; /* space-x-6 */
}

@media (min-width: 768px) {
    .nav-links {
        display: flex;
    }
}

.nav-links a {
    color: white;
    text-decoration: none;
    font-weight: 500;
    transition: color 0.15s ease-in-out;
}

.nav-links a:hover {
    color: #60a5fa; /* text-blue-400 */
}

.nav-search {
    color: white;
    background: none;
    border: none;
    cursor: pointer;
    transition: color 0.15s ease-in-out;
}

.nav-search:hover {
    color: #60a5fa; /* text-blue-400 */
}

.nav-search svg {
    width: 1.25rem; /* w-5 */
    height: 1.25rem; /* h-5 */
}

.mobile-menu-button {
    display: block;
    color: white;
    background: none;
    border: none;
    cursor: pointer;
}

@media (min-width: 768px) {
    .mobile-menu-button {
        display: none;
    }
}

.mobile-menu-button svg {
    width: 1.5rem; /* w-6 */
    height: 1.5rem; /* h-6 */
}

.mobile-menu {
    margin-top: 1rem; /* mt-4 */
    padding-bottom: 1rem; /* pb-4 */
    gap: 0.75rem; /* space-y-3 */
    border-top: 1px solid #334155; /* border-slate-800 */
    padding-top: 1rem; /* pt-4 */
    display: none;
}

@media (min-width: 768px) {
    .mobile-menu {
        display: none !important;
    }
}

.mobile-menu.show {
    display: flex;
    flex-direction: column;
}

.mobile-menu a {
    display: block;
    color: white;
    text-decoration: none;
    font-weight: 500;
    transition: color 0.15s ease-in-out;
}

.mobile-menu a:hover {
    color: #60a5fa; /* text-blue-400 */
}

/* Hero section styling */
.hero-section {
    background: #f1f5f9; /* bg-slate-100 */
    border-bottom: 1px solid #cbd5e1; /* border-slate-300 */
}

.hero-content {
    padding: 2rem 1.5rem; /* py-8 px-6 */
}

.back-link {
    display: inline-flex;
    align-items: center;
    color: #2563eb; /* text-blue-600 */
    text-decoration: none;
    transition: color 0.15s ease-in-out;
    font-weight: 500;
    font-size: 0.875rem; /* text-sm */
    margin-bottom: 1rem; /* mb-4 */
}

.back-link:hover {
    color: #1d4ed8; /* text-blue-800 */
}

.back-link svg {
    width: 1rem; /* w-4 */
    height: 1rem; /* h-4 */
    margin-right: 0.5rem; /* mr-2 */
}

.hero-main {
    display: flex;
    align-items: flex-start;
    gap: 1rem; /* space-x-4 */
}

.hero-icon {
    background: #dc2626; /* bg-red-600 */
    padding: 0.75rem; /* p-3 */
    border-radius: 0.25rem; /* rounded */
}

.hero-icon svg {
    width: 2rem; /* w-8 */
    height: 2rem; /* h-8 */
    color: white;
}

.hero-text h1 {
    font-size: 1.875rem; /* text-3xl */
    font-weight: bold;
    color: #0f172a; /* text-slate-900 */
    margin-bottom: 0.5rem; /* mb-2 */
    margin-top: 0;
}

.hero-text p {
    font-size: 1.125rem; /* text-lg */
    color: #374151; /* text-slate-700 */
    line-height: 1.625; /* leading-relaxed */
    max-width: 56rem; /* max-w-4xl */
    margin: 0;
}

/* Advisory details styling */
.advisory-details {
    background: white;
}

.advisory-details-content {
    padding: 2rem 1.5rem; /* py-8 px-6 */
}

.advisory-card {
    background: white;
    border: 1px solid #cbd5e1; /* border-slate-300 */
    border-radius: 0.5rem; /* rounded-lg */
    overflow: hidden;
}

.advisory-header {
    background: #f8fafc; /* bg-slate-50 */
    border-bottom: 1px solid #cbd5e1; /* border-slate-300 */
    padding: 1.5rem 2rem; /* px-8 py-6 */
}

.advisory-badges {
    display: flex;
    flex-wrap: wrap;
    align-items: center;
    gap: 0.75rem; /* gap-3 */
    margin-bottom: 1rem; /* mb-4 */
}

.severity-badge {
    padding: 0.25rem 0.75rem; /* px-3 py-1 */
    border-radius: 0.25rem; /* rounded */
    font-size: 0.875rem; /* text-sm */
    font-weight: bold;
    text-transform: uppercase;
}

.severity-critical {
    background: #dc2626; /* bg-red-600 */
    color: white;
}

.severity-high {
    background: #ea580c; /* bg-orange-600 */
    color: white;
}

.severity-medium {
    background: #d97706; /* bg-yellow-600 */
    color: white;
}

.severity-low {
    background: #16a34a; /* bg-green-600 */
    color: white;
}

.severity-default {
    background: #475569; /* bg-slate-600 */
    color: white;
}

.status-badge {
    padding: 0.25rem 0.75rem; /* px-3 py-1 */
    border-radius: 0.25rem; /* rounded */
    font-size: 0.75rem; /* text-xs */
    font-weight: 600; /* font-semibold */
    text-transform: uppercase;
}

.status-active {
    background: #fef2f2; /* bg-red-100 */
    color: #991b1b; /* text-red-800 */
    border: 1px solid #fca5a5; /* border-red-300 */
}

.status-monitoring {
    background: #fefce8; /* bg-yellow-100 */
    color: #92400e; /* text-yellow-800 */
    border: 1px solid #fcd34d; /* border-yellow-300 */
}

.status-resolved {
    background: #f0fdf4; /* bg-green-100 */
    color: #166534; /* text-green-800 */
    border: 1px solid #86efac; /* border-green-300 */
}

.status-default {
    background: #f1f5f9; /* bg-slate-100 */
    color: #1e293b; /* text-slate-800 */
    border: 1px solid #cbd5e1; /* border-slate-300 */
}

.reference-number {
    color: #64748b; /* text-slate-600 */
    font-size: 0.875rem; /* text-sm */
    font-family: ui-monospace, SFMono-Regular, 'SF Mono', Consolas, 'Liberation Mono', Menlo, monospace; /* font-mono */
}

.advisory-title {
    font-size: 1.5rem; /* text-2xl */
    font-weight: bold;
    color: #0f172a; /* text-slate-900 */
    margin-bottom: 1rem; /* mb-4 */
    margin-top: 0;
}

.advisory-meta {
    display: flex;
    align-items: center;
    font-size: 0.875rem; /* text-sm */
    color: #64748b; /* text-slate-600 */
    gap: 1.5rem; /* space-x-6 */
}

.advisory-meta-item {
    display: flex;
    align-items: center;
}

.advisory-meta-item svg {
    width: 1rem; /* w-4 */
    height: 1rem; /* h-4 */
    margin-right: 0.5rem; /* mr-2 */
}

.advisory-content {
    padding: 1.5rem 2rem; /* px-8 py-6 */
    gap: 1.5rem; /* space-y-6 */
}

/* Section styling */
.section {
    margin-bottom: 1.5rem;
}

.section-title {
    font-size: 1.25rem; /* text-xl */
    font-weight: bold;
    color: #0f172a; /* text-slate-900 */
    margin-bottom: 0.75rem; /* mb-3 */
    margin-top: 0;
}

.section-content {
    color: #374151; /* text-slate-700 */
    line-height: 1.625; /* leading-relaxed */
    margin-bottom: 1.5rem; /* mb-6 */
}

.section-content.whitespace-pre-line {
    white-space: pre-line;
}

.sub-heading {
    font-size: 1.25rem; /* text-xl */
    font-weight: bold;
    color: #0f172a; /* text-slate-900 */
    margin-bottom: 0.75rem; /* mb-3 */
    margin-top: 0;
}

/* Summary styling */
.summary {
    background: #eff6ff; /* bg-blue-50 */
    border-left: 4px solid #2563eb; /* border-blue-600 */
    padding: 1rem; /* p-4 */
}

/* Table styling */
.table-container {
    overflow-x: auto;
}

table {
    min-width: 100%; /* min-w-full */
    border: 1px solid #cbd5e1; /* border-slate-300 */
    border-radius: 0.5rem; /* rounded-lg */
    overflow: hidden;
    border-collapse: collapse;
}

table tr.bg-white {
    background: white;
}

table tr.bg-slate-50 {
    background: #f8fafc; /* bg-slate-50 */
}

table th {
    padding: 0.75rem 1.5rem; /* px-6 py-3 */
    text-align: left;
    font-size: 0.75rem; /* text-xs */
    font-weight: 500; /* font-medium */
    color: #374151; /* text-slate-700 */
    text-transform: uppercase;
    letter-spacing: 0.05em; /* tracking-wider */
    border-bottom: 1px solid #cbd5e1; /* border-slate-300 */
}

table td {
    padding: 1rem 1.5rem; /* px-6 py-4 */
    white-space: nowrap;
    font-size: 0.875rem; /* text-sm */
    color: #0f172a; /* text-slate-900 */
    border-bottom: 1px solid #e2e8f0; /* border-slate-200 */
}

/* Footer styling */
.footer {
    background: #0f172a; /* bg-slate-900 */
    color: #cbd5e1; /* text-slate-300 */
    border-top: 4px solid #2563eb; /* border-blue-600 */
}

.footer-content {
    padding: 3rem 1.5rem; /* py-12 px-6 */
}

.footer-grid {
    display: grid;
    gap: 2rem; /* gap-8 */
    margin-bottom: 2rem; /* mb-8 */
}

@media (min-width: 768px) {
    .footer-grid {
        grid-template-columns: repeat(4, 1fr); /* md:grid-cols-4 */
    }
}

.footer-section {
    /* Individual footer sections */
}

.footer-brand {
    display: flex;
    align-items: center;
    gap: 0.75rem; /* space-x-3 */
    margin-bottom: 1rem; /* mb-4 */
}

.footer-logo {
    background: #2563eb; /* bg-blue-600 */
    padding: 0.5rem; /* p-2 */
    border-radius: 0.25rem; /* rounded */
}

.footer-logo svg {
    width: 1.5rem; /* w-6 */
    height: 1.5rem; /* h-6 */
    color: white;
}

.footer-brand-text {
    color: white;
    font-weight: bold;
}

.footer-description {
    font-size: 0.875rem; /* text-sm */
    color: #94a3b8; /* text-slate-400 */
    line-height: 1.625; /* leading-relaxed */
}

.footer-title {
    color: white;
    font-weight: bold;
    margin-bottom: 1rem; /* mb-4 */
}

.footer-links {
    display: flex;
    flex-direction: column;
    gap: 0.5rem; /* space-y-2 */
    font-size: 0.875rem; /* text-sm */
}

.footer-links a {
    color: #cbd5e1;
    text-decoration: none;
    transition: color 0.15s ease-in-out;
}

.footer-links a:hover {
    color: white;
}

.footer-bottom {
    padding-top: 2rem; /* pt-8 */
    border-top: 1px solid #334155; /* border-slate-800 */
}

.footer-bottom-content {
    display: flex;
    flex-direction: column;
    justify-content: space-between;
    align-items: center;
    gap: 1rem; /* space-y-4 */
    font-size: 0.875rem; /* text-sm */
}

@media (min-width: 768px) {
    .footer-bottom-content {
        flex-direction: row; /* md:flex-row */
        gap: 0; /* md:space-y-0 */
    }
}

.footer-copyright {
    color: #94a3b8; /* text-slate-400 */
}

.footer-bottom-links {
    display: flex;
    gap: 1.5rem; /* space-x-6 */
}

.footer-bottom-links a {
    color: #94a3b8; /* text-slate-400 */
    text-decoration: none;
    transition: color 0.15s ease-in-out;
}

.footer-bottom-links a:hover {
    color: white;
}

/* Utility classes */
.hidden {
    display: none;
}";

            // Add banner-specific CSS if needed
            string bannerCss = "";
            if (includeBanner)
            {
                bannerCss = GetExerciseBannerCss();
            }

            return baseCss + bannerCss;
        }

        /// <summary>
        /// Gets the exercise banner CSS styles with fixed positioning that locks to top and bottom during scrolling
        /// </summary>
        /// <returns>Exercise banner CSS as string</returns>
        private static string GetExerciseBannerCss()
        {
            return @"
/** Exercise Banner CSS - Fixed Positioning for Locked Scrolling **/

/* Exercise Banner Styles - Top Banner (Fixed to Top) */
#exercise-banner-top {
    position: fixed;
    top: 0;
    left: 0;
    width: 100%;
    background-color: #dc2626; /* bg-red-600 */
    color: white;
    text-align: center;
    font-family: mreavesxl, Helvetica, Arial, sans-serif;
    font-size: 0.875rem; /* text-sm equivalent to 14px */
    font-weight: bold;
    padding: 0.5rem 0; /* py-2 */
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
    background-color: #dc2626; /* bg-red-600 */
    color: white;
    text-align: center;
    font-family: mreavesxl, Helvetica, Arial, sans-serif;
    font-size: 0.875rem; /* text-sm equivalent to 14px */
    font-weight: bold;
    padding: 0.5rem 0; /* py-2 */
    z-index: 9999;
    border-top: 2px solid #ffffff;
    margin: 0;
    box-shadow: 0 -2px 4px rgba(0, 0, 0, 0.3);
}

/* Exercise Banner Content Container */
.exercise-banner-content {
    max-width: 80rem; /* max-w-7xl */
    margin: 0 auto;
    padding: 0 1.5rem; /* px-6 */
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
body.with-banner > *:first-child:not(#exercise-banner-top) {
    margin-top: 0 !important;
}

/* Ensure main content doesn't overlap with fixed banners */
body.with-banner main,
body.with-banner .advisory-details,
body.with-banner .hero-section {
    margin-bottom: 0 !important;
    padding-bottom: 0 !important;
}

/* Prevent content from being hidden behind bottom banner */
body.with-banner > *:last-child:not(#exercise-banner-bottom) {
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
#exercise-banner-top,
#exercise-banner-bottom {
    pointer-events: auto;
}

/* Responsive adjustments for smaller screens */
@media (max-width: 768px) {
    body.with-banner {
        padding-top: 50px !important;
        padding-bottom: 50px !important;
    }
    
    #exercise-banner-top,
    #exercise-banner-bottom {
        font-size: 0.75rem; /* text-xs equivalent to 12px */
        padding: 0.375rem 0; /* py-1.5 */
    }
}

/* High contrast mode support */
@media (prefers-contrast: high) {
    #exercise-banner-top,
    #exercise-banner-bottom {
        border-width: 3px;
        border-color: #ffffff;
    }
}

/* Reduced motion support */
@media (prefers-reduced-motion: reduce) {
    #exercise-banner-top,
    #exercise-banner-bottom {
        transition: none;
    }
}";
        }
    }
}