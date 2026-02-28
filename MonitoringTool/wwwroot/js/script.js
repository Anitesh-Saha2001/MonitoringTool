
    // Sidebar toggle for mobile
    const sidebar = document.getElementById("sidebarMenu");
    const toggleBtn = document.getElementById("menuToggle");

    if (toggleBtn) {
      toggleBtn.addEventListener("click", () => {
        sidebar.classList.toggle("active");
      });
    }

    // Filter logic
    const filterBtn = document.getElementById("filterBtn");
    const clearBtn = document.getElementById("clearBtn");
    const freqFilter = document.getElementById("frequencyFilter");
    const statusFilter = document.getElementById("statusFilter");
    const rows = document.querySelectorAll("#taskTable tbody tr");

    //filterBtn.addEventListener("click", () => {
    //  const freqValue = freqFilter.value.toLowerCase();
    //  const statusValue = statusFilter.value.toLowerCase();

    //  rows.forEach(row => {
    //    const rowFreq = row.dataset.frequency.toLowerCase();
    //    const rowStatus = row.dataset.status.toLowerCase();
    //    const matchFreq = !freqValue || rowFreq === freqValue;
    //    const matchStatus = !statusValue || rowStatus === statusValue;
    //    row.style.display = (matchFreq && matchStatus) ? "" : "none";
    //  });
    //});

    //clearBtn.addEventListener("click", () => {
    //  freqFilter.value = "";
    //  statusFilter.value = "";
    //  rows.forEach(row => row.style.display = "");
    //});

