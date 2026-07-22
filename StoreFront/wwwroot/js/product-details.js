document.addEventListener("DOMContentLoaded", () => {

    const button = document.getElementById("addToCartButton");

    if (!button)
        return;

    button.addEventListener("click", async () => {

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

});