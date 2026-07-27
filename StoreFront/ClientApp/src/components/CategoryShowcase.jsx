import { useEffect, useState } from "react";

function CategoryCard({ category }) {
  return (
    <div className="col-md-4 mb-4">
      <a href={`/Products?categoryId=${category.id}`} className="text-decoration-none text-dark">
        <div className="card h-100 category-card">
          <div className="product-card__media">
            <img
              src={category.imagePath || "/images/category-placeholder.png"}
              className="product-card__image"
              alt={category.categoryName}
            />
          </div>
          <div className="card-body text-center">
            <h4 className="card-title fw-bold mb-0">{category.categoryName}</h4>
          </div>
        </div>
      </a>
    </div>
  );
}

function LoadingSkeleton() {
  return (
    <>
      {[0, 1, 2].map((i) => (
        <div className="col-md-4 mb-4" key={i}>
          <div className="card h-100 border-0">
            <div className="placeholder-glow">
              <div className="placeholder w-100" style={{ height: 220 }}></div>
            </div>
            <div className="card-body text-center">
              <span className="placeholder col-6"></span>
            </div>
          </div>
        </div>
      ))}
    </>
  );
}

export default function CategoryShowcase() {
  const [categories, setCategories] = useState(null);

  useEffect(() => {
    let cancelled = false;

    fetch("/Home/GetCategories")
      .then((response) => response.json())
      .then((data) => {
        if (!cancelled) setCategories(data);
      })
      .catch((error) => console.error(error));

    return () => {
      cancelled = true;
    };
  }, []);

  if (categories === null) {
    return <LoadingSkeleton />;
  }

  return (
    <>
      {categories.map((category) => (
        <CategoryCard category={category} key={category.id} />
      ))}
    </>
  );
}
