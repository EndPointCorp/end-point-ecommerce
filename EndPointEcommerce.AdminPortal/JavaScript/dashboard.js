// Copyright 2025 End Point Corporation. Apache License, version 2.0.

﻿import { DataTable } from 'simple-datatables';
import Chart from 'chart.js/auto';

window.addEventListener('DOMContentLoaded', _event => {
    const datatablesSimple = document.getElementById('table-orders');
    new DataTable(datatablesSimple);

    // Set new default font family and font color to mimic Bootstrap's default styling
    Chart.defaults.font.family = '-apple-system,system-ui,BlinkMacSystemFont,"Segoe UI",Roboto,"Helvetica Neue",Arial,sans-serif';
    Chart.defaults.color = '#292b2c';

    // Orders chart and data
    var ordersChartLabels = window.dashboardCharts.ordersChartLabels;
    var ordersChartValues = window.dashboardCharts.ordersChartValues;
    var ctx = document.getElementById('ordersChart');
    var myLineChart = new Chart(ctx, {
        type: 'line',
        data: {
        labels: ordersChartLabels,
        datasets: [{
            label: 'Orders',
            tension: 0,
            fill: true,
            backgroundColor: 'rgba(2,117,216,0.2)',
            borderColor: 'rgba(2,117,216,1)',
            pointRadius: 5,
            pointBackgroundColor: 'rgba(2,117,216,1)',
            pointBorderColor: 'rgba(255,255,255,0.8)',
            pointHoverRadius: 5,
            pointHoverBackgroundColor: 'rgba(2,117,216,1)',
            pointHitRadius: 50,
            pointBorderWidth: 2,
            data: ordersChartValues,
        }],
        },
        options: {
        scales: {
            x: {
            grid: {
                display: false
            },
            ticks: {
                maxTicksLimit: 7
            }
            },
            y: {
            min: 0,
            ticks: {
                maxTicksLimit: 5
            },
            grid: {
                color: 'rgba(0, 0, 0, .125)',
            }
            },
        },
        hover: {
            mode: 'index'
        },
        plugins: {
            legend: {
                display: false
            }
        }
        }
    });

    // Orders chart and data
    var amountsChartLabels = window.dashboardCharts.amountsChartLabels;
    var amountsChartValues = window.dashboardCharts.amountsChartValues;
    var ctx = document.getElementById('amountsChart');
    var myLineChart = new Chart(ctx, {
        type: 'line',
        data: {
        labels: amountsChartLabels,
        datasets: [{
            label: 'Amount',
            tension: 0,
            fill: true,
            backgroundColor: 'rgba(2,117,216,0.2)',
            borderColor: 'rgba(2,117,216,1)',
            pointRadius: 5,
            pointBackgroundColor: 'rgba(2,117,216,1)',
            pointBorderColor: 'rgba(255,255,255,0.8)',
            pointHoverRadius: 5,
            pointHoverBackgroundColor: 'rgba(2,117,216,1)',
            pointHitRadius: 50,
            pointBorderWidth: 2,
            data: amountsChartValues,
        }],
        },
        options: {
        scales: {
            x: {
            grid: {
                display: false
            },
            ticks: {
                maxTicksLimit: 7
            }
            },
            y: {
            min: 0,
            ticks: {
                maxTicksLimit: 5
            },
            grid: {
                color: 'rgba(0, 0, 0, .125)',
            }
            },
        },
        hover: {
            mode: 'index'
        },
        plugins: {
            legend: {
                display: false
            }
        }
        }
    });
});
