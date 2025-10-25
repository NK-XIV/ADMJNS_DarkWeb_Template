// ============================================================
// MarketplaceTemplate.js
// Description: Handles product filtering, subcategory logic, and
// modal (popup) interactions for the marketplace HTML template.
// ============================================================

document.addEventListener("DOMContentLoaded", () => {
    // ======== ELEMENT REFERENCES ========
    const categoryWrappers = document.querySelectorAll(".category-wrapper"); // Each category + its subcategories
    const selectedCategoriesList = document.getElementById("selectedCategoriesList"); // Displays active selections
    const clearBtn = document.getElementById("clearCategories"); // Clears all filters
    const productRows = document.querySelectorAll(".product-row"); // All product listings

    // ======== STATE VARIABLES ========
    let currentCategory = null;                // Currently selected main category
    let selectedSubcategories = new Set();     // Tracks selected subcategories (Set avoids duplicates)

    // ============================================================
    // FUNCTION: filterProducts()
    // Description: Shows/hides product listings based on
    // currentCategory and selectedSubcategories.
    // ============================================================
    const filterProducts = () => {
        productRows.forEach(row => {
            const rowCategory = row.getAttribute("data-category");
            const rowSubcategory = row.getAttribute("data-subcategory");

            // Hide rows that do not match current main category
            if (rowCategory !== currentCategory) {
                row.style.display = "none";
                return;
            }

            // Show all products in category if no subcategory selected
            if (selectedSubcategories.size === 0) {
                row.style.display = "flex";
            } else {
                // Otherwise show only those that match active subcategories
                row.style.display = selectedSubcategories.has(rowSubcategory)
                    ? "flex"
                    : "none";
            }
        });
    };

    // ============================================================
    // FUNCTION: updateSelectedList()
    // Description: Updates the displayed list of currently
    // selected categories/subcategories above the grid.
    // ============================================================
    const updateSelectedList = () => {
        const selected = [currentCategory].filter(Boolean);
        selectedSubcategories.forEach(sub => selected.push(sub));

        selectedCategoriesList.textContent = selected.length
            ? selected.join(", ")
            : "None";

        selectedCategoriesList.style.display = selected.length ? "inline" : "none";
    };

    // ============================================================
    // CATEGORY BUTTON HANDLING
    // Toggles open/close behavior for each main category
    // and resets filters if re-clicked.
    // ============================================================
    categoryWrappers.forEach(wrapper => {
        const categoryBtn = wrapper.querySelector(".category-btn");
        const subcategories = wrapper.querySelector(".subcategories");

        categoryBtn.addEventListener("click", () => {
            const clickedCategory = categoryBtn.textContent.trim();

            // === CASE 1: Same category clicked again -> reset all filters ===
            if (currentCategory === clickedCategory) {
                currentCategory = null;
                selectedSubcategories.clear();

                // Collapse all subcategory panels
                document.querySelectorAll(".subcategories").forEach(sub => sub.style.display = "none");
                document.querySelectorAll(".category-btn").forEach(b => b.classList.remove("active"));
                document.querySelectorAll(".subcategory-btn").forEach(b => b.classList.remove("active"));

                // Reset display/UI
                selectedCategoriesList.textContent = "None";
                selectedCategoriesList.style.display = "none";
                productRows.forEach(row => row.style.display = "flex");
                return;
            }

            // === CASE 2: Switch to a new category ===
            document.querySelectorAll(".subcategories").forEach(sub => sub.style.display = "none");
            document.querySelectorAll(".category-btn").forEach(b => b.classList.remove("active"));
            document.querySelectorAll(".subcategory-btn").forEach(b => b.classList.remove("active"));

            // Expand selected category
            subcategories.style.display = "flex";
            categoryBtn.classList.add("active");

            // Update active state
            currentCategory = clickedCategory;
            selectedSubcategories.clear();

            updateSelectedList();
            filterProducts();
        });

        // ============================================================
        // SUBCATEGORY CLICK HANDLING
        // Allows multiple subcategories to be toggled per category.
        // ============================================================
        subcategories.querySelectorAll(".subcategory-btn").forEach(subBtn => {
            subBtn.addEventListener("click", e => {
                e.stopPropagation(); // Prevent main category toggle

                const subcategory = subBtn.textContent.trim();

                // Toggle subcategory active state
                if (subBtn.classList.contains("active")) {
                    subBtn.classList.remove("active");
                    selectedSubcategories.delete(subcategory);
                } else {
                    subBtn.classList.add("active");
                    selectedSubcategories.add(subcategory);
                }

                updateSelectedList();
                filterProducts();
            });
        });
    });

    // ============================================================
    // CLEAR BUTTON HANDLING
    // Resets all filters and shows all product listings again.
    // ============================================================
    clearBtn.addEventListener("click", () => {
        currentCategory = null;
        selectedSubcategories.clear();

        categoryWrappers.forEach(wrapper => {
            wrapper.querySelector(".category-btn").classList.remove("active");
            wrapper.querySelectorAll(".subcategory-btn").forEach(sub => sub.classList.remove("active"));
            wrapper.querySelector(".subcategories").style.display = "none";
        });

        selectedCategoriesList.textContent = "None";
        selectedCategoriesList.style.display = "none";

        productRows.forEach(row => row.style.display = "flex");
    });

    // ============================================================
    // FORMAT BUY BUTTONS
    // Adds BTC/price labels and "Buy Now" text for uniform design.
    // ============================================================
    const buyButtons = document.querySelectorAll(".buy-btn");
    buyButtons.forEach(btn => {
        const price = btn.getAttribute("data-price");
        if (price) {
            btn.innerHTML = `<span class="price">${price}</span><br>Buy Now`;
        }
    });
});

// ============================================================
// MODAL (POPUP) HANDLING
// ============================================================
const modal = document.getElementById("listingModal");
const modalDetails = document.getElementById("modalDetails");
const closeBtn = document.querySelector(".close-btn");
const modalBuyBtn = document.getElementById("modalBuyBtn");

let currentProduct = null; // Tracks currently selected product for modal actions

/**
 * Opens the modal popup for a given product listing.
 * @param {HTMLElement} parent - The .product-row element clicked.
 */
function openProductModal(parent) {
    const img = parent.querySelector(".product-img").src;
    const info = parent.querySelector(".product-info");
    const title = info.querySelector(".item-name").textContent;
    const seller = info.querySelector("p strong")?.nextSibling?.textContent?.trim() || "Unknown";
    const details = info.querySelectorAll("p");
    const from = details[1]?.innerHTML || "";
    const category = parent.getAttribute("data-category") || "";
    const subcategory = parent.getAttribute("data-subcategory") || "";
    const description = parent.getAttribute("data-description") || "No description provided.";
    const price = parent.querySelector(".buy-btn")?.getAttribute("data-price") || "";

    currentProduct = { title, price, seller };

    // Fill modal content dynamically
    modalDetails.innerHTML = `
        <img src="${img}" alt="${title}">
        <h2>${title}</h2>
        <p>${seller}</p>
        <p>${from}</p>
        <div class="modal-category">
            <strong>Category:</strong> ${category}
            <div class="modal-subcategory"><strong>Subcategory:</strong> ${subcategory}</div>
        </div>
        <p><strong>Description:</strong> ${description}</p>
    `;

    // Update button and display modal
    modalBuyBtn.textContent = `Buy Now (${price})`;
    modal.style.display = "block";
}

// ============================================================
// MODAL TRIGGER EVENTS
// ============================================================

// Open modal when clicking product info
document.querySelectorAll(".product-info").forEach(info => {
    info.addEventListener("click", () => {
        const parent = info.closest(".product-row");
        openProductModal(parent);
    });
});

// Trigger alert directly when clicking main "Buy Now" button
document.querySelectorAll(".buy-btn").forEach(btn => {
    btn.addEventListener("click", e => {
        e.stopPropagation();
        const parent = btn.closest(".product-row");
        const title = parent.querySelector(".item-name")?.textContent || "Unknown Item";
        const price = btn.getAttribute("data-price") || "";
        alert(`Purchase initiated for ${title} at ${price}.`);
    });
});

// ============================================================
// MODAL CLOSE HANDLING
// ============================================================

// Close via the X button
closeBtn.addEventListener("click", () => modal.style.display = "none");

// Close when clicking outside the modal content
window.addEventListener("click", (e) => {
    if (e.target === modal) modal.style.display = "none";
});

// ============================================================
// BUY NOW ACTION INSIDE MODAL
// ============================================================

// Displays alert for now could be replaced by "checkout flow"
modalBuyBtn.addEventListener("click", () => {
    if (currentProduct) {
        alert(`Purchase initiated for ${currentProduct.title} at ${currentProduct.price}.`);
        modal.style.display = "none";
    }
});
