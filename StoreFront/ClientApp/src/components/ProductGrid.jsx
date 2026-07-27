import { useEffect, useState } from "react";
import { addToCart } from "../lib/cart";

function getQueryParams() {
  const params = new URLSearchParams(window.location.search);
  return {
    categoryId: params.get("categoryId"),
    search: params.get("search"),
  };
}

function ProductCard({ product }) {
  const handleAddToCart = () => addToCart(product.id);

  return (
    <div className="col-md-3 mb-4">
      <div className="card h-100 shadow-sm border-0 product-card">
        <div className="product-card__media">
          <img
            src={product.imagePath || "https://placehold.co/600x400"}
            className="product-card__image"
            alt={product.productName}
          />
        </div>
        <div className="card-body d-flex flex-column">
          <span className="product-card__eyebrow">{product.categoryName}</span>
          <h5 className="card-title fw-bold">{product.productName}</h5>
          <p className="price fw-bold mb-2">{product.price.toFixed(2)} JOD</p>
          <p className="text-muted small mb-1">Type: {product.productType}</p>
          <p className="text-muted small mb-3">Quantity: {product.quantity}</p>
          <a href={`/Products/Details/${product.id}`} className="btn btn-primary mt-auto">
            View Product
          </a>
          <button type="button" className="btn btn-outline-primary mt-2" onClick={handleAddToCart}>
            Add To Cart
          </button>
        </div>
      </div>
    </div>
  );
}

function Pagination({ currentPage, totalPages, onPageChange }) {
  if (totalPages <= 1) return null;

  const pages = Array.from({ length: totalPages }, (_, i) => i + 1);

  return (
    <nav className="mt-4">
      <ul className="pagination justify-content-center">
        {pages.map((page) => (
          <li className={`page-item ${page === currentPage ? "active" : ""}`} key={page}>
            <button className="page-link" onClick={() => onPageChange(page)}>
              {page}
            </button>
          </li>
        ))}
      </ul>
    </nav>
  );
}

function LoadingSkeleton() {
  return (
    <div className="row g-4">
      {Array.from({ length: 12 }, (_, i) => (
        <div className="col-md-3 mb-4" key={i}>
          <div className="card h-100 shadow-sm border-0">
            <div className="placeholder-glow">
              <div className="placeholder w-100" style={{ height: 220 }}></div>
            </div>
            <div className="card-body">
              <span className="placeholder col-8"></span>
              <span className="placeholder col-6"></span>
              <span className="placeholder col-7"></span>
              <span className="placeholder col-5"></span>
            </div>
          </div>
        </div>
      ))}
    </div>
  );
}

export default function ProductGrid() {
  const [products, setProducts] = useState(null);
  const [currentPage, setCurrentPage] = useState(1);
  const [totalPages, setTotalPages] = useState(1);

  const load = (page) => {
    const { categoryId, search } = getQueryParams();

    const query = new URLSearchParams({
      page: String(page),
      categoryId: categoryId ?? "",
      search: search ?? "",
    });

    fetch(`/Products/GetProducts?${query.toString()}`)
      .then((response) => response.json())
      .then((data) => {
        setProducts(data.products);
        setCurrentPage(data.currentPage);
        setTotalPages(data.totalPages);
      })
      .catch((error) => console.error(error));
  };

  useEffect(() => {
    load(1);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, []);

  if (products === null) {
    return <LoadingSkeleton />;
  }

  return (
    <>
      <div className="row g-4">
        {products.map((product) => (
          <ProductCard product={product} key={product.id} />
        ))}
      </div>
      <Pagination currentPage={currentPage} totalPages={totalPages} onPageChange={load} />
    </>
  );
}
