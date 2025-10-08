// js/MarketplaceTemplate.js
document.addEventListener("DOMContentLoaded", () => {
    const categoryWrappers = document.querySelectorAll(".category-wrapper");
    const selectedCategoriesList = document.getElementById("selectedCategoriesList");
    const clearBtn = document.getElementById("clearCategories");
    const productRows = document.querySelectorAll(".product-row");

    let currentCategory = null;
    let selectedSubcategories = new Set();

    const filterProducts = () => {
        productRows.forEach(row => {
            const rowCategory = row.getAttribute("data-category");
            const rowSubcategory = row.getAttribute("data-subcategory");

            if (rowCategory !== currentCategory) {
                row.style.display = "none";
                return;
            }

            if (selectedSubcategories.size === 0) {
                row.style.display = "flex";
            } else {
                if (selectedSubcategories.has(rowSubcategory)) {
                    row.style.display = "flex";
                } else {
                    row.style.display = "none";
                }
            }
        });
    };

    const updateSelectedList = () => {
        const selected = [currentCategory].filter(Boolean);
        selectedSubcategories.forEach(sub => selected.push(sub));
        selectedCategoriesList.textContent = selected.length ? selected.join(", ") : "None";
        selectedCategoriesList.style.display = selected.length ? "inline" : "none";
    };

    // Handle main category clicks
    categoryWrappers.forEach(wrapper => {
        const categoryBtn = wrapper.querySelector(".category-btn");
        const subcategories = wrapper.querySelector(".subcategories");

        categoryBtn.addEventListener("click", () => {
            const clickedCategory = categoryBtn.textContent.trim();

            // If same category is already open reset everything
            if (currentCategory === clickedCategory) {
                currentCategory = null;
                selectedSubcategories.clear();

                // collapse all categories
                document.querySelectorAll(".subcategories").forEach(sub => {
                    sub.style.display = "none";
                });
                document.querySelectorAll(".category-btn").forEach(b => {
                    b.classList.remove("active");
                });
                document.querySelectorAll(".subcategory-btn").forEach(b => {
                    b.classList.remove("active");
                });

                // reset UI
                selectedCategoriesList.textContent = "None";
                selectedCategoriesList.style.display = "none";
                productRows.forEach(row => row.style.display = "flex");
                return;
            }

            // Otherwise, switch to new category
            document.querySelectorAll(".subcategories").forEach(sub => {
                sub.style.display = "none";
            });
            document.querySelectorAll(".category-btn").forEach(b => {
                b.classList.remove("active");
            });
            document.querySelectorAll(".subcategory-btn").forEach(b => {
                b.classList.remove("active");
            });

            subcategories.style.display = "flex";
            categoryBtn.classList.add("active");

            currentCategory = clickedCategory;
            selectedSubcategories.clear();

            updateSelectedList();
            filterProducts();
        });

        // Handle subcategory clicks
        subcategories.querySelectorAll(".subcategory-btn").forEach(subBtn => {
            subBtn.addEventListener("click", e => {
                e.stopPropagation();
                const subcategory = subBtn.textContent.trim();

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

    // Clear all selections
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

    // Format Buy buttons
    const buyButtons = document.querySelectorAll(".buy-btn");
    buyButtons.forEach(btn => {
        const price = btn.getAttribute("data-price");
        if (price) {
            btn.innerHTML = `<span class="price">${price}</span><br>Buy Now`;
        }
    });
});

// ======== MODAL POPUP HANDLING ========
const modal = document.getElementById("listingModal");
const modalDetails = document.getElementById("modalDetails");
const closeBtn = document.querySelector(".close-btn");
const modalBuyBtn = document.getElementById("modalBuyBtn");

let currentProduct = null;

/**
 * Opens the modal popup for a given product row.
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
        <p><strong>Price:</strong> ${price}</p>
    `;
    modalBuyBtn.textContent = `Buy Now (${price})`;
    modal.style.display = "block";
}

// Show popup when clicking product info
document.querySelectorAll(".product-info").forEach(info => {
    info.addEventListener("click", () => {
        const parent = info.closest(".product-row");
        openProductModal(parent);
    });
});

// Show popup when clicking main "Buy Now" button
document.querySelectorAll(".buy-btn").forEach(btn => {
    btn.addEventListener("click", e => {
        e.stopPropagation(); // prevent triggering both listeners
        const parent = btn.closest(".product-row");
        openProductModal(parent);
    });
});

// Close when clicking X or outside modal
closeBtn.addEventListener("click", () => modal.style.display = "none");
window.addEventListener("click", (e) => {
    if (e.target === modal) modal.style.display = "none";
});

// Handle Buy Now click inside modal
modalBuyBtn.addEventListener("click", () => {
    if (currentProduct) {
        alert(`Purchase initiated for ${currentProduct.title} at ${currentProduct.price}.`);
        modal.style.display = "none";
    }
});