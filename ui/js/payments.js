/* ============================================================
   PAYMENTS MODULE — Interactions
   ============================================================ */

document.addEventListener('DOMContentLoaded', () => {
    initFilters();
    initSearch();
    initReceiptDrawer();
});

function initFilters() {
    const chips = document.querySelectorAll('.filter-chip');
    const methodSelect = document.getElementById('method-filter');
    const rows = document.querySelectorAll('.inv-row');

    function applyFilters() {
        const activeChip = document.querySelector('.filter-chip.active').dataset.filter;
        const activeMethod = methodSelect.value;

        rows.forEach(row => {
            const status = row.dataset.status;
            const method = row.dataset.method;
            
            const matchStatus = (activeChip === 'all' || status === activeChip);
            const matchMethod = (!activeMethod || method === activeMethod);

            row.style.display = (matchStatus && matchMethod) ? '' : 'none';
        });
    }

    chips.forEach(chip => {
        chip.addEventListener('click', () => {
            chips.forEach(c => c.classList.remove('active'));
            chip.classList.add('active');
            applyFilters();
        });
    });

    if (methodSelect) {
        methodSelect.addEventListener('change', applyFilters);
    }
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
            
            const match = num.includes(query) || name.includes(query);
            row.style.display = match ? '' : 'none';
        });
    });
}

function initReceiptDrawer() {
    const overlay = document.getElementById('receipt-drawer-overlay');
    const drawer = document.getElementById('receipt-drawer');
    
    document.querySelectorAll('.btn-view-payment, .inv-row').forEach(el => {
        el.addEventListener('click', (e) => {
            // If clicking row but not a button, open drawer
            if (el.classList.contains('inv-row') && e.target.closest('.btn-icon-sm')) return;
            
            const row = el.closest('.inv-row');
            if (row) {
                openReceipt(row);
            }
        });
    });

    document.querySelectorAll('.btn-close-receipt').forEach(btn => {
        btn.addEventListener('click', closeReceipt);
    });
    
    if (overlay) overlay.addEventListener('click', closeReceipt);
}

function openReceipt(row) {
    const overlay = document.getElementById('receipt-drawer-overlay');
    const drawer = document.getElementById('receipt-drawer');
    
    if (!overlay || !drawer) return;

    // Populate data
    document.getElementById('receipt-txn').textContent = `Receipt #${row.dataset.id}`;
    
    const statusText = row.dataset.status;
    const statusEl = document.getElementById('receipt-status');
    statusEl.textContent = statusText;
    statusEl.className = 'isb-value ' + statusText.toLowerCase();

    document.getElementById('receipt-amount').textContent = row.querySelector('.inv-amount').textContent;
    document.getElementById('receipt-date').textContent = row.querySelector('.inv-date').textContent;
    document.getElementById('receipt-method').textContent = row.querySelector('.method-badge').textContent;
    
    const invLink = row.querySelector('a').textContent;
    const patientName = row.querySelector('.patient-name-cell').textContent;
    
    document.getElementById('receipt-inv').textContent = `Invoice #${invLink}`;
    document.getElementById('receipt-patient').textContent = patientName;
    document.getElementById('receipt-inv-amount').textContent = row.querySelector('.inv-amount').textContent;

    // Show
    overlay.classList.remove('hidden');
    drawer.classList.remove('hidden');
}

function closeReceipt() {
    document.getElementById('receipt-drawer-overlay').classList.add('hidden');
    document.getElementById('receipt-drawer').classList.add('hidden');
}
