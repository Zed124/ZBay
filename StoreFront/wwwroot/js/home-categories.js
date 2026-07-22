async function loadCategories() {

    const response = await fetch('/Home/GetCategories');

    const categories = await response.json();

    let html = '';

    categories.forEach(category => {

        html += `
        <div class="col-md-4 mb-4">

            <a href="/Products?categoryId=${category.id}" class="text-decoration-none text-dark">

                <div class="card border-0 shadow-sm h-100 product-card">

                    <img src="${category.imagePath ?? '/images/category-placeholder.png'}"
                         class="card-img-top"
                         style="height:250px; object-fit:contain;" />

                    <div class="card-body text-center">

                        <h4 class="fw-bold">

                            ${category.categoryName}

                        </h4>

                    </div>

                </div>

            </a>

        </div>
        `;
    });

    document.getElementById('categories-container').innerHTML = html;
}

loadCategories();