// Function to initialize and render the overall proposal status chart
function initOverallProposalStatusChart(overallProposalStatusData, overallProposalStatusLabels) {
  // Log the passed data for debugging purposes
  console.log("Inside JS - Data:", overallProposalStatusData);
  console.log("Inside JS - Labels:", overallProposalStatusLabels);

  var overallProposalStatusOptions = {
    chart: {
      type: 'pie',
      height: 350,
    },
    series: overallProposalStatusData, // Use the data passed as arguments
    labels: overallProposalStatusLabels, // Use the labels passed as arguments
    title: {
      show: 'false',
    },
    responsive: [{
      breakpoint: 480,
      options: {
        chart: {
          width: 200
        },
        legend: {
          position: 'bottom'
        }
      }
    }],
    legend: {
      position: 'top',
    },
    colors: ['#2ecc71', '#e74c3c', '#f39c12']
  };

  // Create and render the chart
  var overallProposalStatusChart = new ApexCharts(document.querySelector("#overallProposalStatusChart"), overallProposalStatusOptions);
  overallProposalStatusChart.render();
}
