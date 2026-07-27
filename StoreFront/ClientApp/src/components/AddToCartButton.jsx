import { addToCart } from "../lib/cart";

export default function AddToCartButton({ productId }) {
  return (
    <button type="button" className="btn btn-primary btn-lg px-4" onClick={() => addToCart(productId)}>
      Add To Cart
    </button>
  );
}
