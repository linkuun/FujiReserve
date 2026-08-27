/* ════════════════════════════════════════════
   FujiReserve – Booking Form JS
   Slot picker AJAX + Notes counter + UX
════════════════════════════════════════════ */
(function () {
    'use strict';

    // ── Elements ─────────────────────────────
    var dateInput    = document.getElementById('bookingDate');
    var slotSelect   = document.getElementById('bookingSlot');
    var partySizeInput = document.getElementById('partySize');
    var slotLoading  = document.getElementById('slotLoading');
    var noSlotWarn   = document.getElementById('noSlotWarning');
    var notesArea    = document.querySelector('textarea[name="Notes"]');
    var notesCount   = document.getElementById('notesCount');
    var submitBtn    = document.getElementById('submitBtn');

    // ── Notes character counter ───────────────
    if (notesArea && notesCount) {
        notesArea.addEventListener('input', function () {
            notesCount.textContent = this.value.length;
        });
    }

    // ── Slot loader via AJAX ─────────────────
    function loadSlots() {
        if (!dateInput || !slotSelect) return;

        var date      = dateInput.value;
        var partySize = partySizeInput ? parseInt(partySizeInput.value) || 2 : 2;

        if (!date) return;

        // Show loading
        slotLoading.classList.remove('d-none');
        noSlotWarn.classList.add('d-none');
        slotSelect.disabled = true;
        slotSelect.innerHTML = '<option value="">Đang tải...</option>';

        fetch('/booking/slots?date=' + date + '&partySize=' + partySize)
            .then(function (res) { return res.json(); })
            .then(function (slots) {
                slotSelect.innerHTML = '';

                if (!slots || slots.length === 0) {
                    slotSelect.innerHTML = '<option value="">Không có chỗ trống</option>';
                    noSlotWarn.classList.remove('d-none');
                } else {
                    var placeholder = document.createElement('option');
                    placeholder.value = '';
                    placeholder.textContent = '-- Chọn giờ --';
                    slotSelect.appendChild(placeholder);

                    slots.forEach(function (s) {
                        var opt = document.createElement('option');
                        opt.value       = s + ':00'; // TimeOnly format HH:mm:ss
                        opt.textContent = s;
                        slotSelect.appendChild(opt);
                    });
                }
            })
            .catch(function () {
                slotSelect.innerHTML = '<option value="">Lỗi tải dữ liệu</option>';
            })
            .finally(function () {
                slotLoading.classList.add('d-none');
                slotSelect.disabled = false;
            });
    }

    // ── Flatpickr date picker ─────────────────────
    var fpInstance = null;
    var dateInputEl = document.getElementById('bookingDate');

    if (dateInputEl) {
        fpInstance = flatpickr(dateInputEl, {
            locale:     'vn',
            dateFormat: 'Y-m-d',
            minDate:    'today',
            maxDate:    new Date().fp_incr(30),
            disableMobile: true,
            onChange: function () {
                loadSlots();
            }
        });
    }

    // ── Party size change ─────────────────────────
    if (partySizeInput) {
        partySizeInput.addEventListener('change', loadSlots);
    }

    // ── Submit loading state ──────────────────────
    if (submitBtn) {
        document.getElementById('bookingForm')
            .addEventListener('submit', function () {
                submitBtn.disabled = true;
                submitBtn.innerHTML =
                    '<span class="spinner-border spinner-border-sm me-2"></span>' +
                    'Đang xử lý...';
            });
    }

}());