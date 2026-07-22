document.addEventListener("DOMContentLoaded", () => {

    const button = document.getElementById("cartButton");
    const cart = document.getElementById("miniCart");

    loadCartBadge();

    button.addEventListener("click", function (e) {

        e.preventDefault();

        if (cart.style.display === "none") {

            loadMiniCart();

            cart.style.display = "block";

        }
        else {

            cart.style.display = "none";

        }

    });

    document.addEventListener("click", function (e) {

        if (!cart.contains(e.target) && !button.contains(e.target)) {

            cart.style.display = "none";

        }

    });

});

async function loadMiniCart() {

    const body = document.getElementById("miniCartBody");

    body.innerHTML = "Loading...";

    const response = await fetch("/Cart/GetMiniCart");

    const data = await response.json();

    let html = "";

    const maxItems = 5;

    data.items.slice(0, maxItems).forEach(item => {

        html += `
            <div class="d-flex mb-3">

                <img src="${item.imagePath || 'https://placehold.co/80'}"
                     style="width:60px;height:60px;object-fit:contain;background:white;"
                     class="me-3"/>

                <div>

                    <strong>${item.productName}</strong><br>

                    ${item.quantity} × ${item.price.toFixed(2)} JOD

                </div>

            </div>
        `;

    });

    if (data.items.length > maxItems) {

        html += `
            <div class="text-center mb-3">

                <a href="/Cart" class="text-decoration-none">

                    Showing ${maxItems} of ${data.items.length} items

                </a>

            </div>
        `;

    }

    html += `
        <hr>

        <h5 class="text-end">
            Total:
            ${data.total.toFixed(2)} JOD
        </h5>

        <div class="d-grid gap-2">

            <a href="/Cart" class="btn btn-primary">
                View Cart
            </a>

            <button class="btn btn-success">
                Checkout
            </button>

        </div>
    `;

    body.innerHTML = html;

}

async function loadCartBadge() {

    const response = await fetch("/Cart/GetCartCount");

    const count = await response.json();

    const badge = document.getElementById("cartBadge");

    if (count <= 0) {

        badge.classList.add("d-none");
        badge.textContent = "";

        return;
    }

    badge.classList.remove("d-none");
    badge.textContent = count > 99 ? "99+" : count;

}