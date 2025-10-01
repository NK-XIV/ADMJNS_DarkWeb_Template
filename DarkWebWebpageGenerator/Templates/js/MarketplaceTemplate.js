// js/MarketplaceTemplate.js
document.addEventListener("DOMContentLoaded", () => {
  const categoryWrappers = document.querySelectorAll(".category-wrapper");
  const selectedCategoriesList = document.getElementById("selectedCategoriesList");
  const clearBtn = document.getElementById("clearCategories");

  const updateSelectedList = () => {
    const selected = [];
    categoryWrappers.forEach(wrapper => {
      const categoryBtn = wrapper.querySelector(".category-btn");
      const subBtns = wrapper.querySelectorAll(".subcategory-btn.active");

      if (categoryBtn.classList.contains("active")) selected.push(categoryBtn.textContent);
      subBtns.forEach(sub => selected.push(sub.textContent));
    });

    selectedCategoriesList.textContent = selected.length ? selected.join(", ") : "None";
    selectedCategoriesList.style.display = selected.length ? "inline" : "none";
  };

  categoryWrappers.forEach(wrapper => {
    const categoryBtn = wrapper.querySelector(".category-btn");
      const subcategories = wrapper.querySelector(".subcategories");

    // Toggle subcategory visibility
    categoryBtn.addEventListener("click", () => {
      const isVisible = subcategories.style.display === "flex";
      subcategories.style.display = isVisible ? "none" : "flex";

      // Toggle category active if clicked directly
      categoryBtn.classList.toggle("active");
      updateSelectedList();
    });

    // Subcategory buttons
    subcategories.querySelectorAll(".subcategory-btn").forEach(subBtn => {
      subBtn.addEventListener("click", e => {
        e.stopPropagation(); // Prevent parent click
        subBtn.classList.toggle("active");

        // Highlight parent category if any subcategory is active
        const anyActive = Array.from(subcategories.querySelectorAll(".subcategory-btn.active")).length > 0;
        if (anyActive) categoryBtn.classList.add("active");
        else if (!categoryBtn.classList.contains("active")) categoryBtn.classList.remove("active");
        
        updateSelectedList();
      });
    });
  });

  // Clear all selections
  clearBtn.addEventListener("click", () => {
    categoryWrappers.forEach(wrapper => {
      wrapper.querySelector(".category-btn").classList.remove("active");
      wrapper.querySelectorAll(".subcategory-btn").forEach(sub => sub.classList.remove("active"));
      wrapper.querySelector(".subcategories").style.display = "none";
    });
    selectedCategoriesList.textContent = "None";
    selectedCategoriesList.style.display = "none";
  });

  const buyButtons = document.querySelectorAll(".buy-btn");
  buyButtons.forEach(btn => {
    const price = btn.getAttribute("data-price");
    if (price) {
      // use a span so you can style price separately if needed
      btn.innerHTML = `<span class="price">${price}</span><br>Buy Now`;
    }
  });
});