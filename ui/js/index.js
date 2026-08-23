/* ============================================================
   CLINIC MANAGEMENT SYSTEM — Dashboard Interactions
   ============================================================ */

document.addEventListener('DOMContentLoaded', () => {
    initGreeting();
    initDate();
    initCountUp();
    initMobileMenu();
    initChipToggles();
    initNavInteractions();
});

/* ====== GREETING ====== */
function initGreeting() {
    const greetingEl = document.getElementById('greeting-text');
    const hour = new Date().getHours();
    let greeting = 'Good Morning';
    if (hour >= 12 && hour < 17) greeting = 'Good Afternoon';
    else if (hour >= 17) greeting = 'Good Evening';
    greetingEl.textContent = `${greeting}, Dr. Ahmad`;
}

/* ====== DATE DISPLAY ====== */
function initDate() {
    const dateEl = document.getElementById('current-date');
    const now = new Date();
    const options = { weekday: 'short', month: 'short', day: 'numeric', year: 'numeric' };
    dateEl.textContent = now.toLocaleDateString('en-US', options);
}

/* ====== ANIMATED COUNT UP ====== */
function initCountUp() {
    const kpiValues = document.querySelectorAll('.kpi-value');

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const el = entry.target;
                const target = parseInt(el.dataset.target, 10);
                const isCurrency = el.classList.contains('kpi-currency');
                animateValue(el, 0, target, 1800, isCurrency);
                observer.unobserve(el);
            }
        });
    }, { threshold: 0.3 });

    kpiValues.forEach(el => observer.observe(el));
}

function animateValue(el, start, end, duration, isCurrency) {
    const startTime = performance.now();

    function easeOutExpo(t) {
        return t === 1 ? 1 : 1 - Math.pow(2, -10 * t);
    }

    function update(currentTime) {
        const elapsed = currentTime - startTime;
        const progress = Math.min(elapsed / duration, 1);
        const easedProgress = easeOutExpo(progress);
        const current = Math.round(start + (end - start) * easedProgress);

        if (isCurrency) {
            el.textContent = '$' + current.toLocaleString('en-US');
        } else {
            el.textContent = current.toLocaleString('en-US');
        }

        if (progress < 1) {
            requestAnimationFrame(update);
        }
    }

    requestAnimationFrame(update);
}

/* ====== MOBILE MENU ====== */
function initMobileMenu() {
    const toggle = document.getElementById('mobile-menu-toggle');
    const sidebar = document.getElementById('sidebar');

    if (!toggle || !sidebar) return;

    toggle.addEventListener('click', () => {
        sidebar.classList.toggle('open');
    });

    // Close sidebar when clicking outside on mobile
    document.addEventListener('click', (e) => {
        if (window.innerWidth <= 900) {
            if (!sidebar.contains(e.target) && !toggle.contains(e.target)) {
                sidebar.classList.remove('open');
            }
        }
    });
}

/* ====== CHIP TOGGLES ====== */
function initChipToggles() {
    const chips = document.querySelectorAll('.chip');
    chips.forEach(chip => {
        chip.addEventListener('click', () => {
            const parent = chip.parentElement;
            parent.querySelectorAll('.chip').forEach(c => c.classList.remove('active'));
            chip.classList.add('active');
        });
    });
}

/* ====== NAV INTERACTIONS ====== */
function initNavInteractions() {
    const navItems = document.querySelectorAll('.nav-item');
    navItems.forEach(item => {
        item.addEventListener('click', (e) => {
            e.preventDefault();
            navItems.forEach(n => n.classList.remove('active'));
            item.classList.add('active');
        });
    });
}

/* ====== SPARKLINE MINI CHARTS (CSS-based via pseudo-elements fallback) ====== */
function drawSparkline(canvasId, data, color) {
    const container = document.getElementById(canvasId);
    if (!container) return;

    const canvas = document.createElement('canvas');
    canvas.width = 120;
    canvas.height = 50;
    container.appendChild(canvas);

    const ctx = canvas.getContext('2d');
    const max = Math.max(...data);
    const min = Math.min(...data);
    const range = max - min || 1;
    const stepX = canvas.width / (data.length - 1);

    ctx.beginPath();
    ctx.strokeStyle = color;
    ctx.lineWidth = 2;
    ctx.lineJoin = 'round';
    ctx.lineCap = 'round';

    data.forEach((val, i) => {
        const x = i * stepX;
        const y = canvas.height - ((val - min) / range) * (canvas.height - 8) - 4;
        if (i === 0) ctx.moveTo(x, y);
        else ctx.lineTo(x, y);
    });
    ctx.stroke();

    // Fill gradient
    ctx.lineTo(canvas.width, canvas.height);
    ctx.lineTo(0, canvas.height);
    ctx.closePath();
    const gradient = ctx.createLinearGradient(0, 0, 0, canvas.height);
    gradient.addColorStop(0, color + '30');
    gradient.addColorStop(1, color + '00');
    ctx.fillStyle = gradient;
    ctx.fill();
}

// Draw sparklines on load
window.addEventListener('load', () => {
    drawSparkline('sparkline-patients', [18, 22, 19, 25, 30, 28, 35, 32, 38, 42, 40, 47], '#0891b2');
    drawSparkline('sparkline-appointments', [28, 32, 25, 35, 30, 38, 42, 36, 40, 34, 38, 38], '#059669');
    drawSparkline('sparkline-revenue', [85, 92, 88, 105, 110, 98, 125, 118, 130, 135, 140, 142], '#7c3aed');
    drawSparkline('sparkline-doctors', [22, 22, 23, 23, 24, 24, 24, 24, 24, 24, 24, 24], '#d97706');
});
