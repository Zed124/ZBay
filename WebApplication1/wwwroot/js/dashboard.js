const mockUpData = [
    {
        id: 1,
        title: 'Products Sold this Month',
        text: '50',
        suffix: 'Item'
    },
    {
        id: 1,
        title: 'Products Sold this Month',
        text: '50',
        suffix: '$'
    },
    {
        id: 1,
        title: 'Products Sold this Month',
        text: '50',
        suffix: '%'
    },
    {
        id: 1,
        title: 'Products Sold this Month',
        text: '50',
        suffix: 'Sales'
    },
];

const state = {
    revenue: revenue
};

function buildCards(data) {
    let html = '';

    data.forEach(item => {
        html += `
        <div class="col-xl-3 col-md-6">
            <div class="card bg-primary text-white mb-4">
                <div class="card-body">
                    ${item.title}
                </div>
                <div class="card-footer d-flex align-items-center justify-content-between">
                    ${item.text} ${item.suffix}
                </div>
            </div>
        </div>
        `;
    });

    document.querySelector(`#cards`).innerHTML = html;
}

async function fetchData() {
    try {
        const response = await fetch('Home/GetData');
        if (!response.ok) throw new Error(`Status: ${response.status}`);

        const respnose = await response.json();
        buildCards(respnose.data);
    } catch (error) {
        console.error('Fetch error:', error);
    }
}

fetchData();
