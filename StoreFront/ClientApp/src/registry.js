import FeaturedProducts from "./components/FeaturedProducts";
import ProductGrid from "./components/ProductGrid";
import CategoryShowcase from "./components/CategoryShowcase";
import AddToCartButton from "./components/AddToCartButton";
import CartPage from "./components/CartPage";

// Maps the value of a `data-react-root` attribute to the component that
// should be mounted into that element. Add new islands here as they're built.
export const componentRegistry = {
  FeaturedProducts,
  ProductGrid,
  CategoryShowcase,
  AddToCartButton,
  CartPage,
};
