import { useEffect, useState } from "react";

function chunk(items, size) {
  const groups = [];
  for (let i = 0; i < items.length; i += size) {
    groups.push(items.slice(i, i + size));
  }
  return groups;
}

function ProductCard({ product }) {
  return (
    <div className="col-md-4">
      <div className="card border-0 shadow-sm product-card">
        <div className="product-card__media">
          <img
            src={product.imagePath || "https://placehold.co/600x400"}
            className="product-card__image"
            alt={product.productName}
          />
        </div>
        <div className="card-body">
          <span className="product-card__eyebrow">{product.categoryName}</span>
          <h5 className="card-title fw-bold mb-0">{product.productName}</h5>
        </div>
      </div>
    </div>
  );
}

function LoadingSkeleton() {
  return (
    <div className="carousel-item active">
      <div className="row g-4">
        {[0, 1, 2].map((i) => (
          <div className="col-md-4" key={i}>
            <div className="card border-0 h-100">
              <div className="placeholder-glow">
                <div className="placeholder w-100" style={{ height: 220 }}></div>
              </div>
              <div className="card-body">
                <span className="placeholder col-8"></span>
                <span className="placeholder col-6"></span>
              </div>
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

export default function FeaturedProducts() {
  const [products, setProducts] = useState(null);

  useEffect(() => {
    let cancelled = false;

    fetch("/Home/GetFeaturedProducts")
      .then((response) => response.json())
      .then((data) => {
        if (!cancelled) setProducts(data);
      })
      .catch((error) => console.error(error));

    return () => {
      cancelled = true;
    };
  }, []);

  if (products === null) {
    return (
      <div id="featuredCarousel" className="carousel slide">
        <div className="carousel-inner">
          <LoadingSkeleton />
        </div>
      </div>
    );
  }

  const groups = chunk(products, 3);
  const hasMultipleSlides = groups.length > 1;

  return (
    <div id="featuredCarousel" className="carousel slide product-carousel" data-bs-ride="carousel">
      <div className="carousel-inner">
        {groups.map((group, index) => (
          <div className={`carousel-item ${index === 0 ? "active" : ""}`} key={index}>
            <div className="row g-4">
              {group.map((product) => (
                <ProductCard product={product} key={product.id} />
              ))}
            </div>
          </div>
        ))}
      </div>

      {hasMultipleSlides && (
        <div className="carousel-indicators product-carousel__indicators">
          {groups.map((_, index) => (
            <button
              key={index}
              type="button"
              data-bs-target="#featuredCarousel"
              data-bs-slide-to={index}
              className={index === 0 ? "active" : ""}
              aria-current={index === 0 ? "true" : undefined}
              aria-label={`Slide ${index + 1}`}
            ></button>
          ))}
        </div>
      )}

      {hasMultipleSlides && (
        <>
          <button
            className="product-carousel__control product-carousel__control--prev"
            type="button"
            data-bs-target="#featuredCarousel"
            data-bs-slide="prev"
          >
            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
              <polyline points="15 18 9 12 15 6"></polyline>
            </svg>
            <span className="visually-hidden">Previous</span>
          </button>

          <button
            className="product-carousel__control product-carousel__control--next"
            type="button"
            data-bs-target="#featuredCarousel"
            data-bs-slide="next"
          >
            <svg width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round">
              <polyline points="9 18 15 12 9 6"></polyline>
            </svg>
            <span className="visually-hidden">Next</span>
          </button>
        </>
      )}
    </div>
  );
}
