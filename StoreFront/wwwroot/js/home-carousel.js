document.addEventListener("DOMContentLoaded", loadFeaturedProducts);

async function loadFeaturedProducts() {

    try {

        const response =
            await fetch("/Home/GetFeaturedProducts");

        const products =
            await response.json();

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

            cards += `
                <div class="col-md-4">
                    <div class="card border-0 shadow-sm product-card">
                        <img src="${product.imagePath || 'https://placehold.co/600x400'}"
                             class="card-img-top"
                             style="height:220px; object-fit:contain;">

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