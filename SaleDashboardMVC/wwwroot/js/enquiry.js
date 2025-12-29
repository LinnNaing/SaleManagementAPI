// -----------------------------
// Global State
// -----------------------------
let hasData = false;
let generateReport = false;

// -----------------------------
// Get JWT Token
// -----------------------------
function getToken() {
    return localStorage.getItem("jwtToken");
}

// -----------------------------
// Handle Unauthorized
// -----------------------------
function handleUnauthorized(response) {
    if (response.status === 401) {
        localStorage.removeItem("jwtToken");
        window.location.href = "/Home/Index";
        return true;
    }
    return false;
}

// -----------------------------
// Load Sales (Search)
// -----------------------------
async function loadSales() {

    const token = getToken();
    if (!token) {
        window.location.href = "/Home/Index";
        return;
    }

    const table = document.getElementById("salesTable");
    table.innerHTML = "";

    hasData = false;
    toggleExportButtons(false);

    const query = buildQueryString();
    const url = `https://localhost:7220/reports/sales-summary?${query}`;

    try {
        const response = await fetch(url, {
            headers: {
                "Authorization": "Bearer " + token
            }
        });

        if (handleUnauthorized(response)) return;

        if (!response.ok) {
            throw new Error("Failed to load data");
        }

        const data = await response.json();

        if (!data.items || data.items.length === 0) {
            table.innerHTML =
                `<tr><td colspan="5" class="text-center">No records found</td></tr>`;
            return;
        }

        hasData = true;

        data.items.forEach(item => {
            table.innerHTML += `
                <tr>
                    <td>${item.date.substring(0, 10)}</td>
                    <td>${item.product}</td>
                    <td>${item.category}</td>
                    <td>${item.region}</td>
                    <td class="text-end">${item.amount.toFixed(2)}</td>
                </tr>`;
        });

        // Enable export only if Generate Report is checked
        toggleExportButtons(generateReport);

    } catch (error) {
        console.error("Error loading sales:", error);
        table.innerHTML =
            `<tr><td colspan="5" class="text-center text-danger">Error loading data</td></tr>`;
    }
}

// -----------------------------
// Build Query String
// -----------------------------
function buildQueryString() {
    const params = new URLSearchParams();

    const fromDate = document.getElementById("fromDate").value;
    const toDate = document.getElementById("toDate").value;
    const category = document.getElementById("category").value;
    const region = document.getElementById("region").value;

    if (fromDate) params.append("FromDate", fromDate);
    if (toDate) params.append("ToDate", toDate);
    if (category) params.append("Category", category);
    if (region) params.append("Region", region);

    return params.toString();
}

// -----------------------------
// Generate Report Checkbox Toggle
// -----------------------------
function onGenerateReportToggle() {
    generateReport = document.getElementById("generateReport").checked;

    document.getElementById("groupBy").disabled = !generateReport;

    toggleExportButtons(generateReport && hasData);
}

// -----------------------------
// Enable / Disable Export Buttons
// -----------------------------
function toggleExportButtons(enable) {
    document.getElementById("btnExportCsv").disabled = !enable;
    document.getElementById("btnExportPdf").disabled = !enable;
}

// -----------------------------
// Export Sales (CSV / PDF)
// -----------------------------
function exportSales(type) {

    if (!hasData || !generateReport)
        return;

    const token = getToken();
    if (!token) {
        window.location.href = "/Home/Index";
        return;
    }

    const params = new URLSearchParams(buildQueryString());
    params.append("export", type);

    const groupBy = document.getElementById("groupBy").value;
    if (groupBy)
        params.append("groupBy", groupBy);

    const url = `https://localhost:7220/reports/sales-summary?${params.toString()}`;

    // Download with Authorization header
    fetch(url, {
        headers: {
            "Authorization": "Bearer " + token
        }
    })
        .then(response => {
            if (handleUnauthorized(response)) return;
            return response.blob();
        })
        .then(blob => {
            if (!blob) return;

            const downloadUrl = window.URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = downloadUrl;
            a.download = `sales_summary.${type.toLowerCase()}`;
            document.body.appendChild(a);
            a.click();
            a.remove();
            window.URL.revokeObjectURL(downloadUrl);
        })
        .catch(err => console.error("Export error:", err));
}

// -----------------------------
// Logout
// -----------------------------
function logout() {

    // Optional confirmation
    if (!confirm("Are you sure you want to logout?"))
        return;

    // Remove JWT token
    localStorage.removeItem("jwtToken");

    // Optional: remove other stored data
    localStorage.removeItem("username");

    // Redirect to Login page
    window.location.href = "/Home/Index";
}
