export async function addToCart(productId) {
  const response = await fetch("/Cart/AddToCart", {
    method: "POST",
    headers: {
      "Content-Type": "application/x-www-form-urlencoded",
    },
    body: `productId=${productId}`,
  });

  const data = await response.json();

  if (data.success) {
    await window.loadMiniCart();
    await window.loadCartBadge();

    document.getElementById("miniCart").style.display = "block";

    const toastElement = document.getElementById("cartToast");
    const toast = new window.bootstrap.Toast(toastElement);
    toast.show();
  }

  return data;
}
