/* ============================================================
   INVOICES MODULE — Interactions
   ============================================================ */

document.addEventListener('DOMContentLoaded', () => {
    initMobileMenu();
    initDrawer();
    initFilters();
    initSearch();
});

/* ====== MOBILE MENU ====== */
function initMobileMenu() {
    const toggle = document.getElementById('mobile-menu-toggle');
    const sidebar = document.getElementById('sidebar');
    if (!toggle || !sidebar) return;

    toggle.addEventListener('click', () => {
        sidebar.classList.toggle('open');
    });

    document.addEventListener('click', (e) => {
        if (window.innerWidth <= 900) {
            if (!sidebar.contains(e.target) && !toggle.contains(e.target)) {
                sidebar.classList.remove('open');
            }
        }
    });
}

/* ====== SAMPLE INVOICE DATA ====== */
const invoiceData = {
    'INV-2026-0891': {
        patientName: 'Sarah Mitchell',
        patientMeta: 'PT-20241 • sarah.m@example.com',
        patientInitials: 'SM',
        patientColor: 'linear-gradient(135deg, var(--cyan-400), var(--cyan-600))',
        dateIssued: 'Aug 12, 2026',
        status: 'Pending',
        items: [
            { name: 'General Consultation', desc: 'Standard 30-min visit (Dr. Wilson)', price: 100.00 },
            { name: 'Blood Test (Basic Panel)', desc: 'Laboratory service', price: 50.00 }
        ],
        discount: 0,
        tax: 0
    },
    'INV-2026-0890': {
        patientName: 'Ravi Kumar',
        patientMeta: 'PT-20210 • ravi@example.com',
        patientInitials: 'RK',
        patientColor: 'linear-gradient(135deg, #6366f1, #4f46e5)',
        dateIssued: 'Aug 12, 2026',
        status: 'Paid',
        items: [
            { name: 'Cardiology Consult', desc: 'Extended 60-min visit (Dr. Chen)', price: 250.00 },
            { name: 'ECG / EKG', desc: 'Diagnostic test', price: 175.00 }
        ],
        discount: 0,
        tax: 0
    },
    'INV-2026-0889': {
        patientName: 'Michael Huang',
        patientMeta: 'PT-20230 • m.huang@example.com',
        patientInitials: 'MH',
        patientColor: 'linear-gradient(135deg, var(--amber-400), var(--amber-600))',
        dateIssued: 'Aug 10, 2026',
        status: 'Partially Paid',
        items: [
            { name: 'Dermatology Procedure', desc: 'Minor surgical procedure', price: 1000.00 },
            { name: 'Facility Fee', desc: 'Operating room usage', price: 200.00 }
        ],
        discount: 0,
        tax: 0
    },
    'INV-2026-0888': {
        patientName: 'Emily Kowalski',
        patientMeta: 'PT-20235 • emily.k@example.com',
        patientInitials: 'EK',
        patientColor: 'linear-gradient(135deg, var(--emerald-400), var(--emerald-600))',
        dateIssued: 'Aug 09, 2026',
        status: 'Paid',
        items: [
            { name: 'Dental Cleaning', desc: 'Routine prophylaxis', price: 85.00 }
        ],
        discount: 0,
        tax: 0
    },
    'INV-2026-0887': {
        patientName: 'Ahmed Omar',
        patientMeta: 'PT-20225 • ahmed@example.com',
        patientInitials: 'AO',
        patientColor: 'linear-gradient(135deg, var(--cyan-400), var(--teal-600))',
        dateIssued: 'Aug 08, 2026',
        status: 'Cancelled',
        items: [
            { name: 'Dental Restoration', desc: 'Composite filling', price: 250.00 }
        ],
        discount: 0,
        tax: 0
    }
};

/* ====== DRAWER ====== */
function initDrawer() {
    const drawer = document.getElementById('inv-drawer');
    const overlay = document.getElementById('inv-drawer-overlay');
    const closeBtn = document.getElementById('btn-close-drawer');

    // Open Drawer
    document.querySelectorAll('.inv-row, .btn-view-invoice').forEach(el => {
        el.addEventListener('click', (e) => {
            if (el.classList.contains('inv-row') && e.target.closest('.btn-icon-sm')) return;
            
            const row = el.closest('.inv-row');
            if (row) {
                const id = row.dataset.id;
                openDrawer(id);
            }
        });
    });

    // Close Drawer
    closeBtn.addEventListener('click', closeDrawer);
    overlay.addEventListener('click', closeDrawer);
    
    // Close on Escape
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape') closeDrawer();
    });
}

function formatCurrency(amount) {
    return '$' + parseFloat(amount).toFixed(2).replace(/\d(?=(\d{3})+\.)/g, '$&,');
}

function openDrawer(invId) {
    const drawer = document.getElementById('inv-drawer');
    const overlay = document.getElementById('inv-drawer-overlay');
    const data = invoiceData[invId];

    if (!data) return;

    // Header
    document.getElementById('drawer-inv-num').textContent = `Invoice #${invId}`;
    
    // Status Banner
    const banner = document.getElementById('drawer-banner');
    const statusText = document.getElementById('drawer-status');
    const payBtn = document.getElementById('drawer-btn-pay');
    
    statusText.textContent = data.status;
    
    // Dynamic styling
    if (data.status === 'Pending') {
        banner.style.background = 'var(--amber-50)';
        statusText.style.color = 'var(--amber-700)';
        payBtn.style.display = 'inline-flex';
    } else if (data.status === 'Paid') {
        banner.style.background = 'var(--emerald-50)';
        statusText.style.color = 'var(--emerald-700)';
        payBtn.style.display = 'none';
    } else if (data.status === 'Partially Paid') {
        banner.style.background = 'var(--cyan-50)';
        statusText.style.color = 'var(--cyan-700)';
        payBtn.style.display = 'inline-flex';
        payBtn.innerHTML = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" width="16" height="16"><rect x="1" y="4" width="22" height="16" rx="2"/><line x1="1" y1="10" x2="23" y2="10"/></svg> Record Payment';
    } else if (data.status === 'Cancelled') {
        banner.style.background = 'var(--rose-50)';
        statusText.style.color = 'var(--rose-700)';
        payBtn.style.display = 'none';
    }

    // Patient
    document.getElementById('drawer-patient-name').textContent = data.patientName;
    document.getElementById('drawer-patient-meta').textContent = data.patientMeta;
    const avatar = document.getElementById('drawer-patient-avatar');
    avatar.textContent = data.patientInitials;
    avatar.style.background = data.patientColor;

    // Details
    document.getElementById('drawer-date').textContent = data.dateIssued;

    // Line Items & Totals
    const itemsContainer = document.getElementById('drawer-line-items');
    itemsContainer.innerHTML = '';
    
    let subtotal = 0;
    
    data.items.forEach(item => {
        subtotal += item.price;
        
        const row = document.createElement('div');
        row.className = 'li-row';
        row.innerHTML = `
            <div class="li-info">
                <span class="li-name">${item.name}</span>
                <span class="li-desc">${item.desc}</span>
            </div>
            <span class="li-price">${formatCurrency(item.price)}</span>
        `;
        itemsContainer.appendChild(row);
    });
    
    const total = subtotal - data.discount + data.tax;
    
    document.getElementById('drawer-subtotal').textContent = formatCurrency(subtotal);
    document.getElementById('drawer-discount').textContent = formatCurrency(data.discount);
    document.getElementById('drawer-tax').textContent = formatCurrency(data.tax);
    document.getElementById('drawer-grand-total').textContent = formatCurrency(total);
    document.getElementById('drawer-total').textContent = formatCurrency(total);

    // Show
    drawer.classList.remove('hidden');
    overlay.classList.remove('hidden');
}

function closeDrawer() {
    document.getElementById('inv-drawer').classList.add('hidden');
    document.getElementById('inv-drawer-overlay').classList.add('hidden');
}

/* ====== FILTERS & SEARCH ====== */
function initFilters() {
    document.querySelectorAll('.filter-chip').forEach(chip => {
        chip.addEventListener('click', () => {
            // Update active state
            document.querySelectorAll('.filter-chip').forEach(c => c.classList.remove('active'));
            chip.classList.add('active');

            const filter = chip.dataset.filter;
            const rows = document.querySelectorAll('.inv-row');

            rows.forEach(row => {
                if (filter === 'all') {
                    row.style.display = '';
                } else {
                    const status = row.dataset.status;
                    row.style.display = (status === filter) ? '' : 'none';
                }
            });
        });
    });
}

function initSearch() {
    const searchInput = document.getElementById('search-input');
    if (!searchInput) return;

    searchInput.addEventListener('input', (e) => {
        const query = e.target.value.toLowerCase().trim();
        const rows = document.querySelectorAll('.inv-row');

        rows.forEach(row => {
            const num = row.querySelector('.inv-number')?.textContent.toLowerCase() || '';
            const name = row.querySelector('.patient-name-cell')?.textContent.toLowerCase() || '';
            const id = row.querySelector('.patient-email-cell')?.textContent.toLowerCase() || '';
            
            const match = num.includes(query) || name.includes(query) || id.includes(query);
            row.style.display = match ? '' : 'none';
        });
    });
}
