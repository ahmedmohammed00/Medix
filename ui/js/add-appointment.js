/* ============================================================
   ADD APPOINTMENT — Interactions
   ============================================================ */

document.addEventListener('DOMContentLoaded', () => {
    initPatientSearch();
    initFormUpdates();
});

function initPatientSearch() {
    const searchInput = document.getElementById('patient-search');
    const resultsDropdown = document.getElementById('patient-results');
    const selectedContainer = document.getElementById('selected-patient-card');
    const btnClear = document.getElementById('btn-clear-patient');

    // Show/hide dropdown on input
    searchInput.addEventListener('input', (e) => {
        const val = e.target.value.trim().toLowerCase();
        if (val.length > 0) {
            resultsDropdown.classList.remove('hidden');
        } else {
            resultsDropdown.classList.add('hidden');
        }
    });

    // Handle selection
    document.querySelectorAll('.patient-result-item').forEach(item => {
        item.addEventListener('click', () => {
            // Get data
            const id = item.dataset.id;
            const name = item.dataset.name;
            const phone = item.dataset.phone;
            const avatarHtml = item.querySelector('.pr-avatar').outerHTML;

            // Update Selected Card
            document.getElementById('sp-name').textContent = name;
            document.getElementById('sp-meta').textContent = `${id} • ${phone}`;
            
            const spAvatar = document.getElementById('sp-avatar');
            spAvatar.outerHTML = avatarHtml.replace('pr-avatar', 'patient-avatar-sm sp-avatar');

            // Toggle visibility
            searchInput.parentElement.classList.add('hidden');
            resultsDropdown.classList.add('hidden');
            selectedContainer.classList.remove('hidden');

            // Update Summary
            document.getElementById('summary-patient').textContent = name;
            
            checkFormValidity();
        });
    });

    // Clear selection
    btnClear.addEventListener('click', () => {
        searchInput.value = '';
        searchInput.parentElement.classList.remove('hidden');
        selectedContainer.classList.add('hidden');
        document.getElementById('summary-patient').textContent = '—';
        checkFormValidity();
    });

    // Close dropdown when clicking outside
    document.addEventListener('click', (e) => {
        if (!searchInput.contains(e.target) && !resultsDropdown.contains(e.target)) {
            resultsDropdown.classList.add('hidden');
        }
    });
}

function initFormUpdates() {
    const doctorSelect = document.getElementById('doctor-select');
    const dateInput = document.getElementById('appt-date');
    const timeSelect = document.getElementById('appt-time');
    const reasonInput = document.getElementById('visit-reason');

    // Doctor changes
    doctorSelect.addEventListener('change', (e) => {
        const text = e.target.options[e.target.selectedIndex].text;
        document.getElementById('summary-doctor').textContent = text;
        checkFormValidity();
    });

    // Date/Time changes
    const updateDateTimeSummary = () => {
        const dateVal = dateInput.value;
        const timeVal = timeSelect.options[timeSelect.selectedIndex]?.text;
        
        let dateStr = '—';
        if (dateVal) {
            const d = new Date(dateVal);
            // Quick format
            dateStr = d.toLocaleDateString('en-US', { weekday: 'short', month: 'short', day: 'numeric', year: 'numeric' });
        }
        
        if (dateVal && timeSelect.value) {
            document.getElementById('summary-datetime').textContent = `${dateStr} at ${timeVal}`;
        } else if (dateVal) {
            document.getElementById('summary-datetime').textContent = dateStr;
        } else {
            document.getElementById('summary-datetime').textContent = '—';
        }
        
        checkFormValidity();
    };

    dateInput.addEventListener('change', updateDateTimeSummary);
    timeSelect.addEventListener('change', updateDateTimeSummary);

    // Reason changes
    reasonInput.addEventListener('input', (e) => {
        document.getElementById('summary-reason').textContent = e.target.value || '—';
        checkFormValidity();
    });

    // Set minimum date to today
    const today = new Date().toISOString().split('T')[0];
    dateInput.setAttribute('min', today);
}

function checkFormValidity() {
    const isPatientSelected = !document.getElementById('selected-patient-card').classList.contains('hidden');
    const doctor = document.getElementById('doctor-select').value;
    const reason = document.getElementById('visit-reason').value.trim();
    const date = document.getElementById('appt-date').value;
    const time = document.getElementById('appt-time').value;

    const btnConfirm = document.getElementById('btn-confirm-booking');
    const errorMsg = document.getElementById('form-error-msg');

    if (isPatientSelected && doctor && reason && date && time) {
        btnConfirm.disabled = false;
        errorMsg.classList.add('hidden');
    } else {
        btnConfirm.disabled = true;
        errorMsg.classList.remove('hidden');
    }
}
