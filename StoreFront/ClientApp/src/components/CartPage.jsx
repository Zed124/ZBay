import { useRef, useState } from "react";

const ACTION_ENDPOINTS = {
  increase: "/Cart/IncreaseQuantity",
  decrease: "/Cart/DecreaseQuantity",
  remove: "/Cart/RemoveItem",
};

function CartItem({ item, busy, onChange }) {
  return (
    <div className="col-12 mb-3">
      <div className="cart-item card">
        <div className="row g-0">
          <div className="col-md-2">
            <img
              src={item.imagePath || "https://placehold.co/300x300"}
              className="img-fluid rounded-start"
              style={{ height: 150, width: "100%", objectFit: "contain", background: "white", padding: 10 }}
              alt={item.productName}
            />
          </div>
          <div className="col-md-10">
            <div className="card-body">
              <h4>{item.productName}</h4>
              <p className="text-success fw-bold">{item.price.toFixed(2)} JOD each</p>
              <p className="text-muted">{item.categoryName}</p>

              <div className="d-flex justify-content-between align-items-start mt-3">
                <div className="quantity-control d-flex align-items-center gap-2">
                  <button
                    type="button"
                    className="btn btn-outline-secondary btn-sm"
                    disabled={busy}
                    onClick={() => onChange(item.productId, "decrease")}
                  >
                    -
                  </button>

                  <strong>{item.quantity}</strong>

                  <button
                    type="button"
                    className="btn btn-outline-secondary btn-sm"
                    disabled={busy}
                    onClick={() => onChange(item.productId, "increase")}
                  >
                    +
                  </button>

                  <button
                    type="button"
                    className="btn btn-outline-danger btn-sm ms-3"
                    disabled={busy}
                    onClick={() => onChange(item.productId, "remove")}
                  >
                    Remove
                  </button>
                </div>

                <div className="text-end">
                  <small className="text-muted d-block">Subtotal</small>
                  <h5 className="text-success fw-bold mb-0">{(item.price * item.quantity).toFixed(2)} JOD</h5>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default function CartPage({ initialItems }) {
  const [items, setItems] = useState(initialItems);
  const [busy, setBusy] = useState(false);

  // GetMiniCart doesn't return categoryName, so we keep the value each product
  // was first rendered with (from the server-rendered initial props) and
  // re-attach it after every refresh, since categories don't change mid-session.
  const categoryByProductId = useRef(new Map(initialItems.map((item) => [item.productId, item.categoryName])));

  const handleChange = async (productId, action) => {
    setBusy(true);

    try {
      await fetch(ACTION_ENDPOINTS[action], {
        method: "POST",
        headers: { "Content-Type": "application/x-www-form-urlencoded" },
        body: `productId=${productId}`,
      });

      const response = await fetch("/Cart/GetMiniCart");
      const data = await response.json();

      setItems(
        data.items.map((item) => ({
          ...item,
          categoryName: categoryByProductId.current.get(item.productId),
        }))
      );

      await window.loadCartBadge();
    } catch (error) {
      console.error(error);
    } finally {
      setBusy(false);
    }
  };

  if (items.length === 0) {
    return (
      <div className="card border-0 empty-state">
        <div className="empty-state-icon">🛒</div>
        <h4>Your cart is empty</h4>
        <p className="text-muted">Discover something you love and add it here.</p>
        <div>
          <a href="/Products" className="btn btn-primary">
            Browse products
          </a>
        </div>
      </div>
    );
  }

  const total = items.reduce((sum, item) => sum + item.price * item.quantity, 0);

  return (
    <>
      <div className="row">
        {items.map((item) => (
          <CartItem item={item} busy={busy} onChange={handleChange} key={item.productId} />
        ))}
      </div>

      <hr />

      <div className="text-end">
        <h3>
          Total: <span className="text-success">{total.toFixed(2)} JOD</span>
        </h3>

        <form action="/Cart/Checkout" method="post">
          <button className="btn btn-success btn-lg" type="submit">
            Checkout
          </button>
        </form>
      </div>
    </>
  );
}
