document.addEventListener("DOMContentLoaded", loadFeaturedProducts);

async function loadFeaturedProducts() {

    try {

        const response =
            await fetch("/Home/GetFeaturedProducts");

        const products =
            await response.json();

        await new Promise(resolve => setTimeout(resolve, 2000));

        renderCarousel(products);

    }
    catch (error) {
        console.error(error);
    }

}

function renderCarousel(products) {

    const container =
        document.getElementById("featured-products-container");

    let carouselItems = "";

    for (let i = 0; i < products.length; i += 3) {

        const group = products.slice(i, i + 3);

        let cards = "";

        group.forEach(product => {

            let imageUrl = "";

            switch (product.categoryName) {

                case "Laptops":
                    imageUrl = "https://images.unsplash.com/photo-1496181133206-80ce9b88a853";
                    break;

                case "Smartphones":
                    imageUrl = "https://images.unsplash.com/photo-1511707171634-5f897ff02aa9";
                    break;

                case "Computer Parts":
                    imageUrl = "https://images.unsplash.com/photo-1591799265444-d66432b91588";
                    break;

                default:
                    imageUrl = "https://placehold.co/600x400";
                    break;
            }

            cards += `
                <div class="col-md-4">
                    <div class="card border-0 shadow-sm product-card">
                        <img src="${imageUrl}"
                             class="card-img-top"
                             style="height:220px; object-fit:cover;">

                        <div class="card-body">
                            <h5 class="fw-bold">
                                ${product.productName}
                            </h5>

                            <p class="text-muted">
                                ${product.categoryName}
                            </p>
                        </div>
                    </div>
                </div>
            `;
        });

        carouselItems += `
            <div class="carousel-item ${i === 0 ? "active" : ""}">
                <div class="row">
                    ${cards}
                </div>
            </div>
        `;
    }

    container.innerHTML = `
        <div id="featuredCarousel"
             class="carousel slide"
             data-bs-ride="carousel">

            <div class="carousel-inner">
                ${carouselItems}
            </div>

            <button class="carousel-control-prev"
                    type="button"
                    data-bs-target="#featuredCarousel"
                    data-bs-slide="prev">

                <span class="carousel-control-prev-icon"></span>

            </button>

            <button class="carousel-control-next"
                    type="button"
                    data-bs-target="#featuredCarousel"
                    data-bs-slide="next">

                <span class="carousel-control-next-icon"></span>

            </button>

        </div>
    `;
}