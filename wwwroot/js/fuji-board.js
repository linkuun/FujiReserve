/* ════════════════════════════════════════════════
   FujiReserve – Booking Board JS
   Auto-refresh 30s + popup "+" xem toàn bộ cột +
   nút "Tổng danh sách" gộp tất cả booking trong ngày
════════════════════════════════════════════════ */
(function () {
    'use strict';

    var cfg = window.__boardConfig || {};
    var wrap = document.getElementById('boardColumnsWrap');
    if (!wrap) return;

    // ── Auto-refresh mỗi 30 giây ──────────────────────
    function refreshBoard() {
        var params = new URLSearchParams();
        if (cfg.date) params.set('date', cfg.date);
        if (cfg.search) params.set('search', cfg.search);

        fetch('/bookingmanagement/data?' + params.toString())
            .then(function (r) { return r.text(); })
            .then(function (html) {
                wrap.innerHTML = html;
                bindPlusButtons();
            })
            .catch(function () { /* silent fail, giữ nguyên board cũ */ });
    }

    setInterval(refreshBoard, 30000);
    window.gzRefreshBoard = refreshBoard;

    // ── Modal popup ────────────────────────────────────
    var modalEl = document.getElementById('bcColumnModal');
    var modalTitle = document.getElementById('bcColumnModalTitle');
    var modalBody = document.getElementById('bcColumnModalBody');
    var bsModal = modalEl ? new bootstrap.Modal(modalEl) : null;

    function escapeHtml(str) {
        if (!str) return '';
        var div = document.createElement('div');
        div.textContent = str;
        return div.innerHTML;
    }

    function renderCardHtml(b) {
        var time = new Date(b.bookingTime);
        var hh = String(time.getHours()).padStart(2, '0');
        var mm = String(time.getMinutes()).padStart(2, '0');

        var noteHtml = b.notes
            ? '<div class="bc-card-note"><i class="bi bi-chat-left-text"></i><span>' +
            escapeHtml(b.notes) + '</span></div>'
            : '';

        return '' +
            '<a href="/bookingmanagement/detail/' + b.bookingId + '" class="bc-card js-open-detail" data-id="' + b.bookingId + '">' +
            '<div class="bc-card-dot ' + b.dotColorClass + '"></div>' +
            '<div class="bc-card-body">' +
            '<div class="bc-card-name">' + escapeHtml(b.guestName) + '</div>' +
            '<div class="bc-card-meta">' +
            '<i class="bi bi-clock"></i><span>' + hh + ':' + mm + '</span>' +
            '<span class="bc-card-sep">·</span>' +
            '<i class="bi bi-people"></i><span>' + b.partySize + '</span>' +
            '<span class="bc-card-duration ' + b.durationBadgeClass + '">' +
            escapeHtml(b.minutesUntilDisplay) + '</span>' +
            '</div>' +
            '<div class="bc-card-meta">' +
            '<i class="bi bi-geo-alt"></i>' +
            '<span class="bc-card-table">' + escapeHtml(b.tableName) + '</span>' +
            '<span class="bc-card-sep">·</span>' +
            '<i class="bi bi-telephone"></i><span>' + escapeHtml(b.guestPhone) + '</span>' +
            '</div>' +
            noteHtml +
            '</div>' +
            '</a>';
    }

    function openColumnModal(columnKey, title) {
        var dataEl = document.getElementById('bcFullData');
        if (!dataEl || !modalBody || !bsModal) return;

        var raw = dataEl.dataset[columnKey];
        if (!raw) return;

        var items;
        try {
            items = JSON.parse(raw);
        } catch (e) {
            items = [];
        }

        modalTitle.textContent = title + ' (' + items.length + ')';
        modalBody.innerHTML = items.length
            ? items.map(renderCardHtml).join('')
            : '<div class="bc-empty py-4"><i class="bi bi-inbox"></i><span>Không có booking nào</span></div>';
        bsModal.show();
    }

    // ── Nút tròn "+" trên mỗi cột ──────────────────────
    function bindPlusButtons() {
        document.querySelectorAll('.bc-plus-btn').forEach(function (btn) {
            btn.addEventListener('click', function () {
                var column = this.dataset.column; // vd: "upcoming"
                var title = this.dataset.title;
                openColumnModal(column, title);
            });
        });
    }

    bindPlusButtons();

}());