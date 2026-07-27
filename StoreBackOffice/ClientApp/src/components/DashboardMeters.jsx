import { useEffect, useState } from "react";

const ICON_BY_KEY = {
  ProductsSold: "fa-box-open",
  Revenue: "fa-sack-dollar",
  Orders: "fa-cart-shopping",
  Customers: "fa-users",
};

function formatValue(value) {
  const number = Number(value);
  return Number.isFinite(number) ? number.toLocaleString() : value;
}

function StatTile({ item }) {
  const icon = ICON_BY_KEY[item.key] || "fa-chart-line";

  return (
    <div className="col-xl-3 col-md-6">
      <div className="card border-0 shadow-sm mb-4 stat-tile">
        <div className="card-body d-flex align-items-center gap-3">
          <div className={`stat-tile__icon ${item.color}`}>
            <i className={`fas ${icon}`}></i>
          </div>
          <div>
            <div className="stat-tile__label">{item.title}</div>
            <div className="stat-tile__value">
              {formatValue(item.value)}{" "}
              <span className="stat-tile__suffix">{item.suffix}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}

export default function DashboardMeters() {
  const [stats, setStats] = useState(null);

  useEffect(() => {
    let cancelled = false;

    fetch("/Home/GetData")
      .then((response) => {
        if (!response.ok) throw new Error(`Status: ${response.status}`);
        return response.json();
      })
      .then((data) => {
        if (!cancelled) setStats(data.data);
      })
      .catch((error) => console.error(error));

    return () => {
      cancelled = true;
    };
  }, []);

  if (!stats) return null;

  return (
    <>
      {stats.map((item) => (
        <StatTile item={item} key={item.key} />
      ))}
    </>
  );
}
