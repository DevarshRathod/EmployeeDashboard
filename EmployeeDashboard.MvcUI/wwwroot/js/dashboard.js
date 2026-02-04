const apiBaseUrl = window.appConfig.apiBaseUrl + "/api/dashboard";

// Global Vriables
let selectedDepartmentId = null;
let currentPage = 1;
let pageSize = 5;
let currentSearch = "";
let currentSortColumn = "FirstName";
let currentSortDirection = "ASC";
let departmentChart = null;
let searchTimeout = null;
let totalPages = 0;
let totalRecords = 0;

document.addEventListener("DOMContentLoaded", loadDepartmentSummary);

// Load Departments
async function loadDepartmentSummary() {
    try {
        const res = await fetch(`${apiBaseUrl}/departments`);
        const data = await res.json();
        renderDepartmentChart(data);
        renderDepartmentGrid(data);
    } catch (error) {
        console.error('Error loading departments:', error);
        showToast('Error loading departments', 'danger');
    }
}

// Render Chart
function renderDepartmentChart(data) {
    const ctx = document.getElementById("departmentChart");
    if (departmentChart) departmentChart.destroy();

    const gradients = data.map((_, index) => {
        const canvas = ctx;
        const chart = canvas.getContext('2d');
        const gradient = chart.createLinearGradient(0, 0, 0, 400);
        const colorPairs = [
            ['#667eea', '#764ba2'],
            ['#f093fb', '#f5576c'],
            ['#4facfe', '#00f2fe'],
            ['#43e97b', '#38f9d7'],
            ['#fa709a', '#fee140'],
            ['#30cfd0', '#330867'],
            ['#a8edea', '#fed6e3'],
            ['#ff9a9e', '#fecfef']
        ];
        const pair = colorPairs[index % colorPairs.length];
        gradient.addColorStop(0, pair[0]);
        gradient.addColorStop(1, pair[1]);
        return gradient;
    });

    departmentChart = new Chart(ctx, {
        type: "doughnut",
        data: {
            labels: data.map(d => d.departmentName),
            datasets: [{
                data: data.map(d => d.employeeCount),
                backgroundColor: gradients,
                borderWidth: 0,
                hoverOffset: 10,
                hoverBorderWidth: 3,
                hoverBorderColor: '#fff'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: {
                        padding: 15,
                        font: {
                            size: 12,
                            family: "'Outfit', sans-serif",
                            weight: '600'
                        },
                        usePointStyle: true,
                        pointStyle: 'circle',
                        color: '#374151'
                    }
                },
                tooltip: {
                    backgroundColor: 'rgba(17, 24, 39, 0.95)',
                    padding: 12,
                    cornerRadius: 8,
                    titleFont: {
                        size: 14,
                        family: "'Outfit', sans-serif",
                        weight: '600'
                    },
                    bodyFont: {
                        size: 13,
                        family: "'Outfit', sans-serif"
                    },
                    displayColors: true,
                    callbacks: {
                        label: function (context) {
                            const label = context.label || '';
                            const value = context.parsed || 0;
                            const total = context.dataset.data.reduce((a, b) => a + b, 0);
                            const percentage = ((value / total) * 100).toFixed(1);
                            return ` ${label}: ${value} employees (${percentage}%)`;
                        }
                    }
                }
            },
            animation: {
                animateScale: true,
                animateRotate: true,
                duration: 1000,
                easing: 'easeInOutQuart'
            },
            cutout: '65%',
            onClick: (_, elements) => {
                if (elements.length > 0) {
                    const i = elements[0].index;
                    drillDown(data[i].departmentId, data[i].departmentName);
                }
            }
        }
    });
}

// Render Departments
function renderDepartmentGrid(data) {
    const tbody = document.getElementById("departmentGrid");
    tbody.innerHTML = "";

    data.forEach((d, index) => {
        const row = document.createElement('tr');
        row.style.animationDelay = `${index * 0.05}s`;
        row.className = 'fade-in department-row';
        row.style.cursor = 'pointer';

        row.addEventListener('click', () => {
            drillDown(d.departmentId, d.departmentName);
        });

        row.innerHTML = `
            <td>${d.departmentName}</td>
            <td>${d.employeeCount}</td>
        `;

        tbody.appendChild(row);
    });
}


// Drill Down
function drillDown(id, name) {
    clearTimeout(searchTimeout);

    selectedDepartmentId = id;
    currentPage = 1;
    currentSearch = "";

    const searchBox = document.getElementById("searchBox");
    if (searchBox) {
        searchBox.value = "";
        searchBox.disabled = false; // if you disabled it earlier
    }

    const titleElement = document.getElementById("employeeTitle");
    titleElement.style.opacity = '0';
    titleElement.style.transform = 'translateY(-10px)';

    setTimeout(() => {
        titleElement.innerHTML = `
            <i class="bi bi-people-fill"></i>
            Employees - ${name}
        `;
        titleElement.style.transition = 'all 0.3s ease';
        titleElement.style.opacity = '1';
        titleElement.style.transform = 'translateY(0)';
    }, 150);

    loadEmployees();
}


// Load Employee Grid
async function loadEmployees() {
    if (!selectedDepartmentId) return;

    const params = new URLSearchParams({
        departmentId: selectedDepartmentId,
        page: currentPage,
        pageSize,
        search: currentSearch,
        sortColumn: currentSortColumn,
        sortDirection: currentSortDirection
    });

    const tbody = document.querySelector("#employeeGrid tbody");
    const exportBtn = document.getElementById("exportBtn");

    const firstRow = tbody.querySelector('tr');
    if (!firstRow || firstRow.children.length !== 5) {
        tbody.innerHTML = `
                    <tr>
                        <td colspan="5" class="text-center py-5">
                            <div class="spinner-border text-primary" role="status">
                                <span class="visually-hidden">Loading...</span>
                            </div>
                            <div class="loading-text mt-2">Loading employees...</div>
                        </td>
                    </tr>
                `;
    }

    try {
        const res = await fetch(`${apiBaseUrl}/employees?${params}`);
        const data = await res.json();

        // Calculate total pages
        totalRecords = data.totalRecords || 0;
        totalPages = Math.ceil(totalRecords / pageSize);

        tbody.innerHTML = "";

        if (!data.items || data.items.length === 0) {
            exportBtn.classList.add("d-none");
            tbody.innerHTML = `
                        <tr>
                            <td colspan="5">
                                <div class="no-records">
                                    <i class="bi bi-inbox"></i>
                                    <div>No employees found</div>
                                    ${currentSearch ? '<small>Try adjusting your search</small>' : ''}
                                </div>
                            </td>
                        </tr>
                    `;
            updatePaginationButtons();
            return;
        }

        exportBtn.classList.remove("d-none");

        data.items.forEach((e, index) => {
            const row = document.createElement('tr');
            row.style.animationDelay = `${index * 0.03}s`;
            row.className = 'fade-in';

            // Format date as "MMM DD, YYYY"
            const hireDate = new Date(e.hireDate);
            const formattedDate = hireDate.toLocaleDateString('en-US', {
                year: 'numeric',
                month: 'short',
                day: 'numeric'
            });

            row.innerHTML = `
                        <td>${e.firstName}</td>
                        <td>${e.lastName}</td>
                        <td>${e.email}</td>
                        <td>${formattedDate}</td>
                        <td>₹${e.salary.toLocaleString('en-IN')}</td>
                    `;
            tbody.appendChild(row);
        });

        updatePaginationButtons();
    } catch (error) {
        tbody.innerHTML = `
                    <tr>
                        <td colspan="5">
                            <div class="no-records">
                                <i class="bi bi-exclamation-triangle"></i>
                                <div>Error loading employees</div>
                                <small>Please try again later</small>
                            </div>
                        </td>
                    </tr>
                `;
        console.error('Error loading employees:', error);
        showToast('Error loading employees', 'danger');
    }
}

function updatePaginationButtons() {
    const prevBtn = document.getElementById('prevBtn');
    const nextBtn = document.getElementById('nextBtn');

    // Update Previous button
    prevBtn.disabled = currentPage <= 1;

    // Update Next button - disable if no more data
    nextBtn.disabled = currentPage >= totalPages || totalPages === 0;
}

// Search (DEBOUNCED)
function onSearch() {
    const value = document.getElementById("searchBox").value.trim();

    clearTimeout(searchTimeout);

    // Debounce: wait 300ms after user stops typing
    searchTimeout = setTimeout(() => {
        currentSearch = value;
        currentPage = 1;
        loadEmployees();
    }, 300); // Reduced from 400ms to 300ms for better responsiveness
}

// Sort
function sortGrid(column) {
    if (currentSortColumn === column) {
        currentSortDirection = currentSortDirection === "ASC" ? "DESC" : "ASC";
    } else {
        currentSortColumn = column;
        currentSortDirection = "ASC";
    }

    const headers = document.querySelectorAll('#employeeGrid thead th');
    headers.forEach(header => {
        const icon = header.querySelector('i');
        if (icon) {
            icon.className = 'bi bi-arrow-down-up ms-1';
            icon.style.opacity = '0.3';
            icon.style.color = '';
        }
    });

    const currentHeader = Array.from(headers).find(h =>
        h.textContent.trim().replace(/\s+/g, '').toLowerCase().includes(column.toLowerCase())
    );

    if (currentHeader) {
        const icon = currentHeader.querySelector('i');
        if (icon) {
            icon.className = currentSortDirection === 'ASC' ?
                'bi bi-arrow-up ms-1' : 'bi bi-arrow-down ms-1';
            icon.style.opacity = '1';
            icon.style.color = '#2563eb';
        }
    }

    loadEmployees();
}

//  Pagination
function nextPage() {
    if (currentPage < totalPages) {
        currentPage++;
        loadEmployees();
    }
}

function prevPage() {
    if (currentPage > 1) {
        currentPage--;
        loadEmployees();
    }
}

function changePageSize(size) {
    pageSize = +size;
    currentPage = 1;
    loadEmployees();
}

// Export
function openExportModal() {
    const modal = new bootstrap.Modal(document.getElementById("exportModal"));
    document.getElementById("exportPage").value = currentPage;
    document.getElementById("exportPageSize").value = pageSize;
    modal.show();
}

function exportData(type) {
    const page = document.getElementById("exportPage").value;
    const size = document.getElementById("exportPageSize").value;

    const params = new URLSearchParams({
        departmentId: selectedDepartmentId,
        page,
        pageSize: size
    });

    const a = document.createElement("a");
    a.href = `${apiBaseUrl}/employees/export/${type}?${params}`;
    a.download = "";
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);

    const modal = bootstrap.Modal.getInstance(document.getElementById("exportModal"));
    if (modal) {
        modal.hide();
    }

    showToast('Export started successfully!', 'success');
}

// Show Toast
function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    const bgColor = type === 'success' ? '#10b981' :
        type === 'danger' ? '#ef4444' : '#2563eb';

    toast.className = `toast-notification toast-${type}`;
    toast.style.cssText = `
                position: fixed;
                top: 20px;
                right: 20px;
                background: ${bgColor};
                color: white;
                padding: 1rem 1.5rem;
                border-radius: 12px;
                box-shadow: 0 10px 25px rgba(0,0,0,0.2);
                z-index: 9999;
                animation: slideInRight 0.3s ease;
                display: flex;
                align-items: center;
                gap: 0.5rem;
            `;

    const icon = type === 'success' ? 'check-circle' :
        type === 'danger' ? 'exclamation-circle' : 'info-circle';

    toast.innerHTML = `
                <i class="bi bi-${icon}"></i>
                ${message}
            `;

    document.body.appendChild(toast);

    setTimeout(() => {
        toast.style.animation = 'slideOutRight 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}