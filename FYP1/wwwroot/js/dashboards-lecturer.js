// Function to initialize the Proposal Status Chart
function initProposalStatusChart(proposalData, proposalLabels) {
  console.log("Proposal Data:", proposalData);
  console.log("Proposal Labels:", proposalLabels);

  var options = {
    chart: {
      type: 'pie',
      height: 350,
    },
    series: proposalData,
    labels: proposalLabels,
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
    colors: ['#3498db', '#e74c3c', '#f39c12', '#2ecc71', '#9b59b6']
  };

  var chartElement = document.querySelector("#proposalStatusChart");
  if (chartElement) {
    var chart = new ApexCharts(chartElement, options);
    chart.render();
  } else {
    console.error("Element #proposalStatusChart not found for proposal status chart.");
  }
}

// Function to initialize the Agreement Approval Status Chart
function initAgreementApprovalStatusChart(agreementData, agreementLabels) {
  console.log("Agreement Data:", agreementData);
  console.log("Agreement Labels:", agreementLabels);

  var options = {
    chart: {
      type: 'pie',
      height: 350,
    },
    series: agreementData,
    labels: agreementLabels,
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
    colors: ['#2ecc71', '#f39c12', '#e74c3c']
  };

  var chartElement = document.querySelector("#agreementApprovalStatusChart");
  if (chartElement) {
    var chart = new ApexCharts(chartElement, options);
    chart.render();
  } else {
    console.error("Element #agreementApprovalStatusChart not found for agreement status chart.");
  }
}

// NEW: Function to initialize the Supervisor Selection Status Chart
function initSupervisorSelectionStatusChart(selectionData, selectionLabels) {
  console.log("Supervisor Selection Data:", selectionData);
  console.log("Supervisor Selection Labels:", selectionLabels);

  var options = {
    chart: {
      type: 'pie',
      height: 350,
    },
    series: selectionData,
    labels: selectionLabels,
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
    // You can customize these colors
    colors: ['#007bff', '#ffc107', '#dc3545', '#28a745'] // Example: Blue (Pending), Yellow (Approved), Red (Rejected)
  };

  var chartElement = document.querySelector("#supervisorSelectionStatusChart");
  if (chartElement) {
    var chart = new ApexCharts(chartElement, options);
    chart.render();
  } else {
    console.error("Element #supervisorSelectionStatusChart not found for supervisor selection chart.");
  }
}
