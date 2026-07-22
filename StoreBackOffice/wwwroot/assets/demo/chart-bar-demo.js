// Set new default font family and font color to mimic Bootstrap's default styling
Chart.defaults.global.defaultFontFamily = '-apple-system,system-ui,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,sans-serif';
Chart.defaults.global.defaultFontColor = '#292b2c';

async function loadBarChart() {

    const response = await fetch("/Home/GetData");

    if (!response.ok) {
        console.error("Failed to load dashboard data.");
        return;
    }

    const dashboard = await response.json();

    const labels = dashboard.revenuePerMonth.map(x => x.month);
    const values = dashboard.revenuePerMonth.map(x => x.revenue);

    var ctx = document.getElementById("myBarChart");

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: labels,
            datasets: [{
                label: "Revenue (JOD)",
                backgroundColor: "rgba(2,117,216,1)",
                borderColor: "rgba(2,117,216,1)",
                data: values
            }]
        },
        options: {
            scales: {
                xAxes: [{
                    gridLines: {
                        display: false
                    },
                    ticks: {
                        maxTicksLimit: 12
                    }
                }],
                yAxes: [{
                    ticks: {
                        min: 0,
                        suggestedMax: Math.max(...values) + 100,
                        maxTicksLimit: 5,
                        callback: function (value) {
                            return value + " JOD";
                        }
                    },
                    gridLines: {
                        display: true
                    }
                }]
            },
            legend: {
                display: false
            }
        }
    });

}

loadBarChart();