document.addEventListener(
    "DOMContentLoaded",
    () => loadProducts(1)
);

async function loadProducts(page) {

    try {

        const response =
            await fetch(`/Products/GetProducts?page=${page}`);

        const data =
            await response.json();

        renderProducts(data.products);

        renderPagination(
            data.currentPage,
            data.totalPages
        );

    }
    catch (error) {

        console.error(error);

    }

}

function renderProducts(products) {

    const container =
        document.getElementById("products-container");

    let html = '<div class="row">';

    products.forEach(product => {

        let imageUrl = "";

        switch (product.categoryName) {

            case "Laptops":
                imageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853";
                break;

            case "Smartphones":
                imageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9";
                break;

            case "Computer Parts":
                imageUrl = "https://images.unsplash.com/photo-1591799265444-d66432b91588";
                break;

            default:
                imageUrl = "https://placehold.co/600x400";
                break;
        }

        html += `
            <div class="col-md-3 mb-4">
                <div class="card h-100 shadow-sm border-0 product-card">

                    <img src="${imageUrl}"
                         class="card-img-top"
                         style="height:220px; object-fit:cover;" />

                    <div class="card-body d-flex flex-column">

                        <h5 class="card-title">
                            ${product.productName}
                        </h5>

                        <p class="text-muted mb-2">
                            ${product.categoryName}
                        </p>

                        <p class="mb-1">
                            Type: ${product.productType}
                        </p>

                        <p class="mb-1">
                            Quantity: ${product.quantity}
                        </p>

                        <a href="/Products/Details/${product.id}"
                           class="btn btn-primary mt-auto">

                            View Product

                        </a>

                    </div>
                </div>
            </div>
        `;
    });

    html += '</div>';

    container.innerHTML = html;
}

function renderPagination(currentPage, totalPages) {

    const container =
        document.getElementById("pagination-container");

    let html =
        '<nav class="mt-4"><ul class="pagination justify-content-center">';

    for (let i = 1; i <= totalPages; i++) {

        html += `
            <li class="page-item ${i === currentPage ? "active" : ""}">
                <button
                    class="page-link"
                    onclick="loadProducts(${i})">

                    ${i}

                </button>
            </li>
        `;
    }

    html += '</ul></nav>';

    container.innerHTML = html;
}