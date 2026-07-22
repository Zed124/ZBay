function buildCards(stats) {

    let html = "";

    stats.forEach(item => {

        html += `
        <div class="col-xl-3 col-md-6">
            <div class="card ${item.color} text-white mb-4">
                <div class="card-body">
                    ${item.title}
                </div>
                <div class="card-footer d-flex align-items-center justify-content-between">
                    ${item.value} ${item.suffix}
                </div>
            </div>
        </div>
        `;
    });

    document.querySelector("#cards").innerHTML = html;
}

async function fetchData() {
    try {

        const response = await fetch("/Home/GetData");

        if (!response.ok)
            throw new Error(`Status: ${response.status}`);

        const responseData = await response.json();

        buildCards(responseData.data);

    }
    catch (error) {
        console.error(error);
    }

}

fetchData();
