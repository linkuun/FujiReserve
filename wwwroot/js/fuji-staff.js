/* ════════════════════════════════════════════
   FujiReserve – Staff Portal JS
   Sidebar toggle · Clock · Toast auto-dismiss
════════════════════════════════════════════ */
(function () {
    'use strict';

    // ── Sidebar toggle (mobile) ───────────────
    var sidebar   = document.getElementById('sidebar');
    var backdrop  = document.getElementById('sidebarBackdrop');
    var openBtn   = document.getElementById('sidebarOpen');
    var closeBtn  = document.getElementById('sidebarClose');

    function openSidebar() {
        sidebar.classList.add('open');
        backdrop.classList.add('show');
        document.body.style.overflow = 'hidden';
    }
    function closeSidebar() {
        sidebar.classList.remove('open');
        backdrop.classList.remove('show');
        document.body.style.overflow = '';
    }

    if (openBtn)  openBtn.addEventListener('click', openSidebar);
    if (closeBtn) closeBtn.addEventListener('click', closeSidebar);
    if (backdrop) backdrop.addEventListener('click', closeSidebar);

    // ── Live clock ────────────────────────────
    var clockEl = document.getElementById('clockDisplay');
    function updateClock() {
        if (!clockEl) return;
        var now  = new Date();
        var h    = String(now.getHours()).padStart(2, '0');
        var m    = String(now.getMinutes()).padStart(2, '0');
        var s    = String(now.getSeconds()).padStart(2, '0');
        var days = ['CN', 'T2', 'T3', 'T4', 'T5', 'T6', 'T7'];
        clockEl.textContent = days[now.getDay()] + ' ' + h + ':' + m + ':' + s;
    }
    updateClock();
    setInterval(updateClock, 1000);

    // ── Auto-dismiss toasts ───────────────────
    setTimeout(function () {
        document.querySelectorAll('.toast.show').forEach(function (t) {
            var bsToast = bootstrap.Toast.getOrCreateInstance(t);
            bsToast.hide();
        });
    }, 4000);

}());