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
