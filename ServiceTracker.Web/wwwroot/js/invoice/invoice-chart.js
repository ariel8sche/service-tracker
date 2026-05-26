/* =========================================
                EXPENSES CHART
========================================= */

const ctx =
    document.getElementById("expensesChart");

let expensesChart;

if (
    ctx &&
    typeof expenseLabels !== "undefined"
) {

    initializeExpensesChart();
}

/* =========================================
                FILTER BUTTONS
========================================= */

function initializeChartFilters() {

    const filterButtons =
        document.querySelectorAll(".filter-btn");

    if (!filterButtons.length) return;

    filterButtons.forEach(button => {

        button.addEventListener("click", () => {

            filterButtons.forEach(btn => {

                btn.classList.remove(
                    "active",
                    "btn-primary"
                );

                btn.classList.add(
                    "btn-outline-primary"
                );
            });

            button.classList.remove(
                "btn-outline-primary"
            );

            button.classList.add(
                "active",
                "btn-primary"
            );

            const range =
                button.dataset.range;

            updateChart(range);
        });
    });
}

/* =========================================
                INITIALIZE
========================================= */

function initializeExpensesChart() {

        expensesChart = new Chart(ctx, {

            type: 'line',

            data: {

                labels: expenseLabels,

                datasets: [{

                    label: 'Monthly Expenses',

                    data: expenseData,

                    borderColor: '#198754',

                    backgroundColor: 'rgba(25, 135, 84, 0.15)',

                    borderWidth: 3,

                    fill: true,

                    tension: 0.35,

                    pointRadius: 5,

                    pointHoverRadius: 8,

                    pointBackgroundColor: '#198754',

                    pointBorderColor: '#ffffff',

                    pointBorderWidth: 2,

                    pointHoverBackgroundColor: '#ffffff',

                    pointHoverBorderColor: '#198754'
                }]
            },

            options: {

                responsive: true,

                maintainAspectRatio: false,

                interaction: {

                    intersect: false,
                    mode: 'index'
                },

                animations: {

                    tension: {

                        duration: 1000,
                        easing: 'easeInOutQuad',
                        from: 0.4,
                        to: 0.35,
                        loop: false
                    }
                },

                scales: {

                    x: {

                        grid: {

                            display: false
                        },

                        ticks: {

                            color: '#6c757d',

                            font: {
                                size: 12,
                                weight: '600'
                            }
                        }
                    },

                    y: {

                        beginAtZero: true,

                        grid: {

                            color: 'rgba(0,0,0,0.05)'
                        },

                        ticks: {

                            color: '#6c757d',

                            font: {
                                size: 12
                            },

                            callback: function (value) {

                                return '$' + value;
                            }
                        }
                    }
                },

                plugins: {

                    title: {

                        display: true,

                        text:
                            serviceName +
                            ' Expense Trend',

                        color: '#212529',

                        padding: {
                            top: 10,
                            bottom: 30
                        },

                        font: {

                            size: 22,
                            weight: 'bold'
                        }
                    },

                    legend: {

                        position: 'top',

                        labels: {

                            color: '#495057',

                            usePointStyle: true,

                            pointStyle: 'circle',

                            padding: 20,

                            font: {
                                size: 13,
                                weight: '600'
                            }
                        }
                    },

                    tooltip: {

                        backgroundColor: '#212529',

                        titleColor: '#ffffff',

                        bodyColor: '#ffffff',

                        borderColor: '#198754',

                        borderWidth: 1,

                        padding: 12,

                        displayColors: true,

                        callbacks: {

                            label: function (context) {

                                return ' Expense: $'
                                    + context.raw;
                            }
                        }
                    }
                }
            }
        });

    initializeChartFilters();
}

/* =========================================
                UPDATE CHART
========================================= */

function updateChart(range) {

    let filteredLabels;
    let filteredData;

    if (range === 'all') {

        filteredLabels = expenseLabels;
        filteredData = expenseData;
    }
    else {

        const count = parseInt(range);

        filteredLabels =
            expenseLabels.slice(-count);

        filteredData =
            expenseData.slice(-count);
    }

    expensesChart.data.labels =
        filteredLabels;

    expensesChart.data.datasets[0].data =
        filteredData;

    expensesChart.update();
}