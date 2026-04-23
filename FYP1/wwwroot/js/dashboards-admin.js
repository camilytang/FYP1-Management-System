// Function to initialize Committee Members by Program Chart
function initCommitteeMembersChart() {
  // Log to check if the data is available
  console.log("Committee Data:", window.committeeData);

  if (window.committeeData && window.committeeData.length > 0) {
    var committeePrograms = window.committeeData.map(item => item.programName);
    var committeeCounts = window.committeeData.map(item => item.committeeCount);

    if (!committeePrograms.length || !committeeCounts.length) {
      console.warn("No valid data found.");
      document.querySelector("#committeeMembersChart").innerHTML = '<p class="text-center text-muted py-4">No committee data to display.</p>';
      return;
    }

    var committeeOptions = {
      chart: {
        type: 'bar',
        height: 350,
        toolbar: { show: false }
      },
      series: [{
        name: 'Committee Members',
        data: committeeCounts
      }],
      xaxis: {
        categories: committeePrograms,
        labels: {
          show: true,  // SHOWING: X-axis labels (program names)
          style: {
            fontSize: '12px'
          },
          trim: true,
          rotate: -45 // Keep rotation for better readability if labels are long
        },
        axisBorder: { show: true }, // SHOWING: X-axis line
        axisTicks: { show: true } // SHOWING: X-axis ticks
      },
      yaxis: {
        labels: {
          show: true,  // SHOWING: Y-axis labels (values)
          formatter: function (value) {
            return Math.floor(value); // Ensure whole numbers
          }
        },
        axisBorder: { show: true }, // SHOWING: Y-axis line
        axisTicks: { show: true } // SHOWING: Y-axis ticks
      },
      title: { show: false }, // HIDDEN: Chart title
      plotOptions: {
        bar: {
          horizontal: false,
          columnWidth: '55%',
          endingShape: 'rounded'
        }
      },
      dataLabels: { enabled: false },
      stroke: {
        show: true,
        width: 2,
        colors: ['transparent']
      },
      fill: { opacity: 1, colors: ['#3498db'] },
      tooltip: {
        y: {
          formatter: function (val) {
            return val + " members";
          }
        }
      },
      grid: {
        borderColor: '#e0e0e0',
        strokeDashArray: 4,
        xaxis: {
          lines: {
            show: false // Keep vertical grid lines hidden
          }
        },
        yaxis: {
          lines: {
            show: true // SHOWING: Horizontal grid lines
          }
        }
      },
      responsive: [{
        breakpoint: 768,
        options: {
          plotOptions: {
            bar: {
              columnWidth: '70%',
            }
          },
          xaxis: {
            labels: {
              rotate: -45,
              trim: true
            }
          }
        }
      }]
    };

    var committeeChartElement = document.querySelector("#committeeMembersChart");
    if (committeeChartElement) {
      var committeeChart = new ApexCharts(committeeChartElement, committeeOptions);
      committeeChart.render();
    } else {
      console.error("Element #committeeMembersChart not found for committee members chart.");
    }
  } else {
    console.warn("No committee data available or data is empty from C# model for the committee members chart.");
    var committeeChartElement = document.querySelector("#committeeMembersChart");
    if (committeeChartElement) {
      committeeChartElement.innerHTML = '<p class="text-center text-muted py-4">No committee data to display.</p>';
    }
  }
}

// Function to initialize Students by Program Chart (Pie Chart with dynamic colors and adjusted legend)
function initStudentsByProgramChart() {
  console.log("Students Data:", window.studentsByProgramData);  // Log to check if data is available

  if (window.studentsByProgramData && window.studentsByProgramData.length > 0) {
    var studentPrograms = window.studentsByProgramData.map(item => item.programName);
    var studentCounts = window.studentsByProgramData.map(item => item.studentCount);

    if (!studentPrograms.length || !studentCounts.length) {
      console.warn("No valid data found.");
      document.querySelector("#studentsByProgramChart").innerHTML = '<p class="text-center text-muted py-4">No student data to display.</p>';
      return;
    }

    // Generate dynamic colors for each program in the pie chart
    const dynamicColors = studentPrograms.map(() => '#' + Math.floor(Math.random() * 16777215).toString(16));

    var studentOptions = {
      chart: {
        type: 'pie',
        height: 350,
      },
      series: studentCounts,
      labels: studentPrograms,
      title: { text: '', align: 'left' },
      responsive: [{
        breakpoint: 480,
        options: {
          chart: { width: 200 },
          legend: { position: 'bottom' }
        }
      }],
      legend: { position: 'top', offsetY: 0 },  // Move the legend to the top
      colors: dynamicColors  // Apply dynamic colors
    };

    var studentChartElement = document.querySelector("#studentsByProgramChart");
    if (studentChartElement) {
      var studentChart = new ApexCharts(studentChartElement, studentOptions);
      studentChart.render();
    } else {
      console.error("Element #studentsByProgramChart not found for student program chart.");
    }
  } else {
    console.warn("No student data available.");
    document.querySelector("#studentsByProgramChart").innerHTML = '<p class="text-center text-muted py-4">No student data to display.</p>';
  }
}

// Initialize charts when the DOM is ready
document.addEventListener('DOMContentLoaded', function () {
  console.log("DOM content loaded, initializing charts...");
  initCommitteeMembersChart();
  initStudentsByProgramChart();
});
