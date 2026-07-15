document.addEventListener(
    "DOMContentLoaded",
    () => loadProducts(1)
);

async function loadProducts(page) {

    const params = new URLSearchParams(window.location.search);

    const categoryId = params.get("categoryId");
    const search = params.get("search");

    try {

        const response = await fetch(
            `/Products/GetProducts?page=${page}&categoryId=${categoryId ?? ""}&search=${encodeURIComponent(search ?? "")}`
        );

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

        html += `
            <div class="col-md-3 mb-4">
                <div class="card h-100 shadow-sm border-0 product-card">

                    <img src="${product.imagePath || 'https://placehold.co/600x400'}" class="card-img-top" style="height:220px; object-fit:contain; background:#fff; padding:10px;" />

                    <div class="card-body d-flex flex-column">

                        <h5 class="card-title">
                            ${product.productName}
                        </h5>

                        <p class="text-muted mb-2">
                            ${product.categoryName}
                        </p>
                        
                        <p class="fw-bold text-success mb-2">
                            ${product.price.toFixed(2)} JOD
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

                        <button type="button"
                                class="btn btn-outline-primary mt-2 add-to-cart-button"
                                data-product-id="${product.id}">

                            Add To Cart

                        </button>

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

document.addEventListener("click", async (event) => {

    const button = event.target.closest(".add-to-cart-button");

    if (!button)
        return;

    const productId = button.dataset.productId;

    const response = await fetch("/Cart/AddToCart", {

        method: "POST",

        headers: {
            "Content-Type": "application/x-www-form-urlencoded"
        },

        body: `productId=${productId}`

    });

    const data = await response.json();

    if (data.success) {

        await loadMiniCart();
        await loadCartBadge();

        document.getElementById("miniCart").style.display = "block";

        const toastElement = document.getElementById("cartToast");

        const toast = new bootstrap.Toast(toastElement);

        toast.show();

    }

});
