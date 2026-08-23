/* ============================================================
   PATIENTS MODULE — Interactions
   ============================================================ */

document.addEventListener('DOMContentLoaded', () => {
    initMobileMenu();
    initPatientListView();
    initPatientDetailView();
    initTabs();
    initFilterChips();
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

/* ====== PATIENTS LIST VIEW ====== */
function initPatientListView() {
    // Click on row to view patient
    document.querySelectorAll('.patient-row').forEach(row => {
        row.addEventListener('click', (e) => {
            // Don't trigger on button clicks
            if (e.target.closest('.btn-icon-sm')) return;
            const patientId = row.dataset.patientId;
            showPatientDetail(patientId);
        });
    });

    // View button
    document.querySelectorAll('.btn-view-patient').forEach(btn => {
        btn.addEventListener('click', (e) => {
            e.stopPropagation();
            const patientId = btn.dataset.patientId;
            showPatientDetail(patientId);
        });
    });
}

/* ====== PATIENT DETAIL VIEW ====== */
function initPatientDetailView() {
    const backBtn = document.getElementById('btn-back-to-list');
    if (backBtn) {
        backBtn.addEventListener('click', () => {
            showPatientsList();
        });
    }
}

/* ====== SAMPLE PATIENT DATA ====== */
const patientsData = {
    'p-001': {
        name: 'Sarah Mitchell',
        initials: 'SM',
        patientNum: 'PT-20241',
        gender: 'Female',
        age: '34 years old',
        blood: 'A+',
        color: 'linear-gradient(135deg, var(--cyan-400), var(--cyan-600))',
        visits: 12, conditions: 3, allergies: 2
    },
    'p-002': {
        name: 'James Rodriguez',
        initials: 'JR',
        patientNum: 'PT-20239',
        gender: 'Male',
        age: '45 years old',
        blood: 'O+',
        color: 'linear-gradient(135deg, var(--violet-400), var(--violet-600))',
        visits: 8, conditions: 1, allergies: 0
    },
    'p-003': {
        name: 'Emily Kowalski',
        initials: 'EK',
        patientNum: 'PT-20235',
        gender: 'Female',
        age: '28 years old',
        blood: 'B+',
        color: 'linear-gradient(135deg, var(--emerald-400), var(--emerald-600))',
        visits: 5, conditions: 0, allergies: 1
    },
    'p-004': {
        name: 'Michael Huang',
        initials: 'MH',
        patientNum: 'PT-20230',
        gender: 'Male',
        age: '52 years old',
        blood: 'AB-',
        color: 'linear-gradient(135deg, var(--amber-400), var(--amber-600))',
        visits: 15, conditions: 4, allergies: 3
    },
    'p-005': {
        name: 'Laura Adams',
        initials: 'LA',
        patientNum: 'PT-20228',
        gender: 'Female',
        age: '61 years old',
        blood: 'O-',
        color: 'linear-gradient(135deg, var(--rose-400), var(--rose-600))',
        visits: 22, conditions: 5, allergies: 1
    },
    'p-006': {
        name: 'Ahmed Omar',
        initials: 'AO',
        patientNum: 'PT-20225',
        gender: 'Male',
        age: '38 years old',
        blood: 'B-',
        color: 'linear-gradient(135deg, var(--cyan-400), var(--teal-600))',
        visits: 3, conditions: 1, allergies: 0
    }
};

/* ====== SHOW/HIDE VIEWS ====== */
function showPatientDetail(patientId) {
    const listView = document.getElementById('patients-list-view');
    const detailView = document.getElementById('patient-detail-view');
    const breadcrumb = document.getElementById('breadcrumb-current');

    const patient = patientsData[patientId];
    if (!patient) return;

    // Update patient detail header
    document.getElementById('detail-initials').textContent = patient.initials;
    document.getElementById('detail-name').textContent = patient.name;
    document.getElementById('detail-patient-num').textContent = patient.patientNum;
    document.getElementById('detail-gender').textContent = patient.gender;
    document.getElementById('detail-age').textContent = patient.age;
    document.getElementById('detail-blood').textContent = patient.blood;
    document.getElementById('detail-avatar').style.background = patient.color;

    // Update quick stats
    const quickStats = detailView.querySelectorAll('.qs-value');
    if (quickStats[0]) quickStats[0].textContent = patient.visits;
    if (quickStats[1]) quickStats[1].textContent = patient.conditions;
    if (quickStats[2]) quickStats[2].textContent = patient.allergies;

    // Update breadcrumb
    if (breadcrumb) {
        breadcrumb.textContent = patient.name;
    }

    // Switch views
    listView.classList.add('hidden');
    detailView.classList.remove('hidden');

    // Reset to first tab
    activateTab('encounters');

    // Scroll to top
    window.scrollTo({ top: 0, behavior: 'smooth' });
}

function showPatientsList() {
    const listView = document.getElementById('patients-list-view');
    const detailView = document.getElementById('patient-detail-view');
    const breadcrumb = document.getElementById('breadcrumb-current');

    listView.classList.remove('hidden');
    detailView.classList.add('hidden');

    if (breadcrumb) {
        breadcrumb.textContent = 'Patients';
    }
}

/* ====== TABS ====== */
function initTabs() {
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            const tabId = btn.dataset.tab;
            activateTab(tabId);
        });
    });
}

function activateTab(tabId) {
    // Update tab buttons
    document.querySelectorAll('.tab-btn').forEach(btn => {
        btn.classList.toggle('active', btn.dataset.tab === tabId);
        btn.setAttribute('aria-selected', btn.dataset.tab === tabId);
    });

    // Update tab panels
    document.querySelectorAll('.tab-panel').forEach(panel => {
        panel.classList.toggle('active', panel.id === `panel-${tabId}`);
    });
}

/* ====== FILTER CHIPS ====== */
function initFilterChips() {
    document.querySelectorAll('.filter-chip').forEach(chip => {
        chip.addEventListener('click', () => {
            document.querySelectorAll('.filter-chip').forEach(c => c.classList.remove('active'));
            chip.classList.add('active');

            // Filter logic would go here with real data
            const filter = chip.dataset.filter;
            filterPatients(filter);
        });
    });
}

function filterPatients(filter) {
    const rows = document.querySelectorAll('.patient-row');
    rows.forEach(row => {
        if (filter === 'all') {
            row.style.display = '';
        } else {
            const status = row.querySelector('.status-pill');
            if (status) {
                const isMatch = status.classList.contains(filter);
                row.style.display = isMatch ? '' : 'none';
            }
        }
    });
}

/* ====== SEARCH ====== */
function initSearch() {
    const searchInput = document.getElementById('search-input');
    if (!searchInput) return;

    searchInput.addEventListener('input', (e) => {
        const query = e.target.value.toLowerCase().trim();
        const rows = document.querySelectorAll('.patient-row');

        rows.forEach(row => {
            const name = row.querySelector('.patient-name-cell')?.textContent.toLowerCase() || '';
            const id = row.querySelector('.mono')?.textContent.toLowerCase() || '';
            const email = row.querySelector('.patient-email-cell')?.textContent.toLowerCase() || '';
            const match = name.includes(query) || id.includes(query) || email.includes(query);
            row.style.display = match ? '' : 'none';
        });
    });
}
