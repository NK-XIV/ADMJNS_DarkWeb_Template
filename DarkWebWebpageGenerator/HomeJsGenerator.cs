namespace DarkWebWebpageGenerator
{
    /// <summary>
    /// JavaScript generator specifically for Advisory home pages
    /// </summary>
    public static class HomeJsGenerator
    {
        /// <summary>
        /// Generates JavaScript content for the Advisory home page
        /// </summary>
        /// <returns>JavaScript content as string</returns>
        public static string GenerateJs()
        {
            return @"// Advisory Home Page JavaScript

// --- Utilities ---
const $ = (sel) => document.querySelector(sel);
const $$ = (sel) => Array.from(document.querySelectorAll(sel));

const getSeverityClass = (severity) => {
  return `severity-${severity}`;
};

const getStatusClass = (status) => {
  return `status-${status}`;
};

const formatDate = (iso) => {
  const date = new Date(iso);
  return date.toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' });
};

// --- State ---
let ALL = [];
let FILTER_SEVERITY = 'all';
let FILTER_STATUS = 'all';

// --- Elements ---
let cards, loading, emptyState, totalCount;

// --- Data Load (mocked from JSON script tag) ---
const loadData = async () => {
  loading.classList.remove('hidden');
  loading.classList.add('show');
  // Simulate async load
  await new Promise(r => setTimeout(r, 200));
  const seed = JSON.parse(document.getElementById('seed-data').textContent || '[]');
  // Sort by published_date desc
  ALL = seed.sort((a, b) => new Date(b.published_date) - new Date(a.published_date));
  loading.classList.add('hidden');
  loading.classList.remove('show');
  renderList();
};

// --- Filtering ---
const applyFilters = () => {
  return ALL.filter(a => 
    (FILTER_SEVERITY === 'all' || a.severity === FILTER_SEVERITY) &&
    (FILTER_STATUS === 'all' || a.status === FILTER_STATUS)
  );
};

// --- Rendering ---
const renderList = () => {
  const data = applyFilters();
  totalCount.textContent = data.length.toString();

  cards.innerHTML = '';
  
  if (data.length === 0) {
    emptyState.classList.remove('hidden');
    emptyState.classList.add('show');
  } else {
    emptyState.classList.add('hidden');
    emptyState.classList.remove('show');
  }

  data.forEach(advisory => {
    const card = document.createElement('article');
    card.className = 'advisory-card';
    card.innerHTML = `
      <a href=""${advisory.filename}"" class=""advisory-card-link"">
        <div class=""advisory-badges"">
          <span class=""severity-badge ${getSeverityClass(advisory.severity)}"">
            ${advisory.severity}
          </span>
          <span class=""status-badge ${getStatusClass(advisory.status)}"">
            ${advisory.status}
          </span>
          <span class=""reference-number"">
            ${advisory.reference_number}
          </span>
          <span class=""category-badge"">
            Security Advisory
          </span>
        </div>

        <h2 class=""advisory-title"">
          ${advisory.title}
        </h2>

        <p class=""advisory-summary"">
          ${advisory.summary}
        </p>

        <div class=""advisory-footer"">
          <div class=""advisory-date"">
            <!-- Calendar icon -->
            <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
              <rect x=""3"" y=""4"" width=""18"" height=""18"" rx=""2"" ry=""2""></rect>
              <line x1=""16"" y1=""2"" x2=""16"" y2=""6""></line>
              <line x1=""8"" y1=""2"" x2=""8"" y2=""6""></line>
              <line x1=""3"" y1=""10"" x2=""21"" y2=""10""></line>
            </svg>
            ${formatDate(advisory.published_date)}
          </div>
          <div class=""advisory-link"">
            View Advisory
            <svg xmlns=""http://www.w3.org/2000/svg"" viewBox=""0 0 24 24"" fill=""none"" stroke=""currentColor"" stroke-width=""2"" aria-hidden=""true"">
              <polyline points=""9 18 15 12 9 6""></polyline>
            </svg>
          </div>
        </div>
      </a>
    `;
    cards.appendChild(card);
  });
};

// --- Initialize when DOM is ready ---
document.addEventListener('DOMContentLoaded', function() {
  // Initialize elements
  cards = $('#cards');
  loading = $('#loading');
  emptyState = $('#emptyState');
  totalCount = $('#totalCount');

  // --- Events ---
  $('#severityFilter').addEventListener('change', (e) => {
    FILTER_SEVERITY = e.target.value;
    renderList();
  });
  $('#statusFilter').addEventListener('change', (e) => {
    FILTER_STATUS = e.target.value;
    renderList();
  });

  // Mobile menu toggle logic
  const menuButton = document.getElementById('menuButton');
  const mobileMenu = document.getElementById('mobileMenu');
  const iconMenu = document.getElementById('iconMenu');
  const iconClose = document.getElementById('iconClose');

  if (menuButton && mobileMenu && iconMenu && iconClose) {
    menuButton.addEventListener('click', () => {
      const isOpen = !mobileMenu.classList.contains('hidden');
      mobileMenu.classList.toggle('hidden');
      if (isOpen) {
        mobileMenu.classList.remove('show');
      } else {
        mobileMenu.classList.add('show');
      }
      iconMenu.classList.toggle('hidden', !isOpen ? true : false);
      iconClose.classList.toggle('hidden', !isOpen ? false : true);
      menuButton.setAttribute('aria-expanded', String(!isOpen));
    });
  }

  // --- Init ---
  loadData();
});";
        }
    }
}