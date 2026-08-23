/* ============================================================
   APPOINTMENTS MODULE — Interactions
   ============================================================ */

document.addEventListener('DOMContentLoaded', () => {
    initMobileMenu();
    initViewToggles();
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

/* ====== VIEW TOGGLES ====== */
function initViewToggles() {
    const btns = document.querySelectorAll('.view-btn');
    const views = document.querySelectorAll('.appt-view');

    btns.forEach(btn => {
        btn.addEventListener('click', () => {
            // Update buttons
            btns.forEach(b => {
                b.classList.remove('active');
                b.setAttribute('aria-selected', 'false');
            });
            btn.classList.add('active');
            btn.setAttribute('aria-selected', 'true');

            // Update views
            const targetView = btn.dataset.view;
            views.forEach(view => {
                if (view.id === `appt-${targetView}-view`) {
                    view.classList.remove('hidden');
                } else {
                    view.classList.add('hidden');
                }
            });
        });
    });
}

/* ====== SAMPLE APPOINTMENT DATA ====== */
const apptData = {
    'a-001': {
        patientName: 'Ravi Kumar',
        patientId: 'PT-20210',
        patientGender: 'Male',
        patientAge: '45 yrs',
        patientInitials: 'RK',
        patientColor: 'linear-gradient(135deg, #6366f1, #4f46e5)',
        doctorName: 'Dr. Sarah Wilson',
        doctorSpec: 'General Medicine',
        doctorInitials: 'SW',
        doctorColor: 'linear-gradient(135deg, var(--cyan-400), var(--teal-600))',
        date: 'Tuesday, August 12, 2026',
        time: '08:00 AM – 08:30 AM',
        duration: '30 min',
        reason: 'Annual Checkup',
        source: 'Online',
        notes: 'Fasting blood test completed yesterday.',
        status: 'Completed',
        history: [
            { status: 'Completed', meta: 'by Dr. Wilson • Aug 12, 2026 at 8:35 AM', color: 'var(--emerald-500)' },
            { status: 'Checked In', meta: 'by Front Desk • Aug 12, 2026 at 7:55 AM', color: 'var(--violet-500)' }
        ]
    },
    'a-003': {
        patientName: 'Sarah Mitchell',
        patientId: 'PT-20241',
        patientGender: 'Female',
        patientAge: '34 yrs',
        patientInitials: 'SM',
        patientColor: 'linear-gradient(135deg, var(--cyan-400), var(--cyan-600))',
        doctorName: 'Dr. Sarah Wilson',
        doctorSpec: 'General Medicine',
        doctorInitials: 'SW',
        doctorColor: 'linear-gradient(135deg, var(--cyan-400), var(--teal-600))',
        date: 'Tuesday, August 12, 2026',
        time: '09:30 AM – 10:00 AM',
        duration: '30 min',
        reason: 'General Checkup',
        source: 'Online',
        notes: 'Patient requested morning slot. First visit in 3 months.',
        status: 'Confirmed',
        history: [
            { status: 'Confirmed', meta: 'by Dr. Wilson • Aug 11, 2026 at 3:45 PM', color: 'var(--emerald-500)' },
            { status: 'Scheduled', meta: 'by System (Online) • Aug 10, 2026 at 9:12 AM', color: 'var(--slate-500)' }
        ]
    }
};

/* ====== DRAWER ====== */
function initDrawer() {
    const drawer = document.getElementById('appt-drawer');
    const overlay = document.getElementById('appt-drawer-overlay');
    const closeBtn = document.getElementById('btn-close-drawer');

    // Open Drawer via List View
    document.querySelectorAll('.appt-row, .btn-view-appt').forEach(el => {
        el.addEventListener('click', (e) => {
            // Prevent double-firing if clicking the button inside the row
            if (el.classList.contains('appt-row') && e.target.closest('.btn-icon-sm')) return;
            
            const row = el.closest('.appt-row');
            if (row) {
                const id = row.dataset.apptId;
                openDrawer(id);
            }
        });
    });

    // Open Drawer via Timeline View
    document.querySelectorAll('.tl-slot').forEach(slot => {
        slot.addEventListener('click', () => {
            // Pick a random ID just to show the drawer UI working
            const id = Math.random() > 0.5 ? 'a-001' : 'a-003';
            openDrawer(id);
        });
    });

    // Close Drawer
    closeBtn.addEventListener('click', closeDrawer);
    overlay.addEventListener('click', closeDrawer);
    
    // Close on Escape key
    document.addEventListener('keydown', (e) => {
        if (e.key === 'Escape') closeDrawer();
    });
}

function openDrawer(apptId) {
    const drawer = document.getElementById('appt-drawer');
    const overlay = document.getElementById('appt-drawer-overlay');
    
    const data = apptData[apptId] || apptData['a-003']; // fallback to 003 if not found

    // Update Status Banner
    const statusBanner = document.getElementById('drawer-status-banner');
    const statusText = document.getElementById('drawer-status-text');
    statusText.textContent = data.status;
    
    // Apply styling based on status
    statusBanner.className = 'drawer-status-banner'; // reset
    if (data.status === 'Completed') statusBanner.style.background = 'var(--emerald-50)';
    else if (data.status === 'Confirmed') statusBanner.style.background = 'var(--cyan-50)';
    else if (data.status === 'Checked In') statusBanner.style.background = 'var(--violet-50)';
    else if (data.status === 'Scheduled') statusBanner.style.background = 'var(--slate-100)';
    
    statusText.style.color = data.status === 'Completed' ? 'var(--emerald-600)' : 
                             data.status === 'Confirmed' ? 'var(--cyan-600)' : 
                             data.status === 'Checked In' ? 'var(--violet-600)' : 'var(--slate-600)';

    // Update Time
    document.getElementById('drawer-date').textContent = data.date;
    document.getElementById('drawer-time').textContent = data.time;
    document.querySelector('.dtb-duration').textContent = data.duration;

    // Update Patient
    document.getElementById('drawer-patient-name').textContent = data.patientName;
    document.getElementById('drawer-patient-id').textContent = `${data.patientId} • ${data.patientGender} • ${data.patientAge}`;
    document.getElementById('drawer-patient-avatar').textContent = data.patientInitials;
    document.getElementById('drawer-patient-avatar').style.background = data.patientColor;

    // Update Doctor
    document.getElementById('drawer-doctor-name').textContent = data.doctorName;
    document.getElementById('drawer-doctor-spec').textContent = `${data.doctorSpec} • Main Branch`;
    document.getElementById('drawer-doctor-avatar').textContent = data.doctorInitials;
    document.getElementById('drawer-doctor-avatar').style.background = data.doctorColor;

    // Update Details
    document.getElementById('drawer-reason').textContent = data.reason;
    document.getElementById('drawer-source').textContent = data.source;
    document.getElementById('drawer-notes').textContent = data.notes;

    // Show Drawer
    drawer.classList.remove('hidden');
    overlay.classList.remove('hidden');
}

function closeDrawer() {
    const drawer = document.getElementById('appt-drawer');
    const overlay = document.getElementById('appt-drawer-overlay');
    drawer.classList.add('hidden');
    overlay.classList.add('hidden');
}

/* ====== FILTERS ====== */
function initFilters() {
    const statusFilter = document.getElementById('filter-status');
    const doctorFilter = document.getElementById('filter-doctor');
    const sourceFilter = document.getElementById('filter-source');

    const filters = [statusFilter, doctorFilter, sourceFilter];

    filters.forEach(filter => {
        if (!filter) return;
        filter.addEventListener('change', applyFilters);
    });
}

function applyFilters() {
    const statusVal = document.getElementById('filter-status').value;
    const doctorVal = document.getElementById('filter-doctor').value;
    const sourceVal = document.getElementById('filter-source').value;

    const rows = document.querySelectorAll('.appt-row');

    rows.forEach(row => {
        const rowStatus = row.dataset.status;
        const rowDoctor = row.dataset.doctor;
        const rowSource = row.dataset.source;

        let match = true;
        if (statusVal && rowStatus !== statusVal) match = false;
        if (doctorVal && rowDoctor !== doctorVal) match = false;
        if (sourceVal && rowSource !== sourceVal) match = false;

        row.style.display = match ? '' : 'none';
    });
}

/* ====== SEARCH ====== */
function initSearch() {
    const searchInput = document.getElementById('search-input');
    if (!searchInput) return;

    searchInput.addEventListener('input', (e) => {
        const query = e.target.value.toLowerCase().trim();
        const rows = document.querySelectorAll('.appt-row');

        rows.forEach(row => {
            const patientName = row.querySelector('.patient-name-cell')?.textContent.toLowerCase() || '';
            const patientId = row.querySelector('.patient-email-cell')?.textContent.toLowerCase() || '';
            const doctorName = row.querySelector('.doctor-cell')?.textContent.toLowerCase() || '';
            
            const match = patientName.includes(query) || patientId.includes(query) || doctorName.includes(query);
            row.style.display = match ? '' : 'none';
        });
    });
}
