/* ════════════════════════════════════════════
   FujiReserve – Form đặt bàn (trang khách)
   Thứ tự chọn:  Ngày (ô ngày mặc định của trình duyệt)  →  Giờ  →  Số người  →  thông tin khách
   - Ô GIỜ là dropdown, danh sách giờ tải theo ngày (GET /booking/slots).
   - Ô SỐ NGƯỜI bị khoá cho tới khi khách đã chọn giờ.
   - Khi đổi số người (hoặc ngày), giờ đã chọn được kiểm tra lại; nếu không còn
     đủ bàn thì ô giờ được xoá và hiện cảnh báo để khách chọn giờ khác.
════════════════════════════════════════════ */
(function () {
    'use strict';

    var form = document.getElementById('bookingForm');
    if (!form) return;

    var dateInput = document.getElementById('bookingDate');
    var slotSelect = document.getElementById('bookingSlot');
    var partyInput = document.getElementById('partySize');
    var partyWrap = document.getElementById('partyWrap');
    var partyHint = document.getElementById('partyHint');
    var partyWarn = document.getElementById('partyWarning');
    var slotLoading = document.getElementById('slotLoading');
    var noSlotWarn = document.getElementById('noSlotWarning');
    var notesArea = document.querySelector('textarea[name="Notes"]');
    var notesCount = document.getElementById('notesCount');
    var submitBtn = document.getElementById('submitBtn');
    var stepBtns = document.querySelectorAll('.fx-step');

    var posted = form.dataset.posted === '1';   // gửi lại do lỗi → giữ lựa chọn cũ
    var unlocked = false;                         // đã chọn giờ ít nhất một lần
    var ticket = 0;                             // bỏ qua phản hồi cũ khi gọi liên tiếp

    // ── Bộ đếm ký tự ghi chú ─────────────────
    if (notesArea && notesCount) {
        notesCount.textContent = notesArea.value.length;
        notesArea.addEventListener('input', function () {
            notesCount.textContent = this.value.length;
        });
    }

    // ── Khoá / mở ô số người ─────────────────
    function setParty(enabled) {
        unlocked = enabled || unlocked;
        partyInput.disabled = !enabled;
        partyWrap.classList.toggle('is-disabled', !enabled);
        partyHint.classList.toggle('d-none', enabled);
        stepBtns.forEach(function (b) { b.disabled = !enabled; });
    }

    function partySize() {
        var n = parseInt(partyInput.value, 10);
        return (n >= 1 && n <= 20) ? n : 1;
    }

    function showPartyWarning(text) {
        partyWarn.textContent = text || '';
        partyWarn.classList.toggle('d-none', !text);
    }

    // ── Vẽ lại danh sách giờ; trả về true nếu giờ "keep" vẫn còn ──
    function renderSlots(slots, keep) {
        slotSelect.innerHTML = '';
        var ph = document.createElement('option');
        ph.value = '';
        ph.textContent = slots.length ? '-- Chọn giờ --' : 'Không có chỗ trống';
        slotSelect.appendChild(ph);

        slots.forEach(function (s) {
            var opt = document.createElement('option');
            opt.value = s + ':00';          // TimeOnly: HH:mm:ss
            opt.textContent = s;
            slotSelect.appendChild(opt);
        });

        var keepHM = keep ? String(keep).substring(0, 5) : '';
        var found = keepHM !== '' && slots.indexOf(keepHM) >= 0;
        slotSelect.value = found ? keepHM + ':00' : '';
        return found;
    }

    // ── Tải giờ trống theo ngày + số người hiện tại ──
    function loadSlots() {
        if (!dateInput.value) return;
        var keep = slotSelect.value;
        var party = unlocked ? partySize() : 1;   // chưa chọn số người → xem mọi giờ còn bàn
        var my = ++ticket;

        slotLoading.classList.remove('d-none');
        noSlotWarn.classList.add('d-none');
        slotSelect.disabled = true;

        fetch('/booking/slots?date=' + encodeURIComponent(dateInput.value) + '&partySize=' + party)
            .then(function (res) { return res.json(); })
            .then(function (slots) {
                if (my !== ticket) return;
                var found = renderSlots(slots || [], keep);

                if (!slots || slots.length === 0) {
                    noSlotWarn.classList.remove('d-none');
                    showPartyWarning('');
                } else if (keep && !found) {
                    // giờ khách đã chọn không còn đủ bàn cho số người này
                    showPartyWarning('Giờ ' + String(keep).substring(0, 5) +
                        ' không còn đủ bàn cho ' + party + ' người. Vui lòng chọn giờ khác.');
                } else {
                    showPartyWarning('');
                }
            })
            .catch(function () {
                if (my !== ticket) return;
                slotSelect.innerHTML = '<option value="">Lỗi tải dữ liệu</option>';
            })
            .finally(function () {
                if (my !== ticket) return;
                slotLoading.classList.add('d-none');
                slotSelect.disabled = false;
            });
    }

    // ── Chọn giờ → mở ô số người ─────────────
    slotSelect.addEventListener('change', function () {
        if (slotSelect.value) {
            setParty(true);
            showPartyWarning('');
        }
    });

    // ── Đổi số người → kiểm tra lại giờ đã chọn ──
    partyInput.addEventListener('change', loadSlots);

    // ── Chọn ngày: ô ngày mặc định của trình duyệt → tải lại giờ ──
    dateInput.addEventListener('change', loadSlots);

    // ── Nút − / + của số người ───────────────
    stepBtns.forEach(function (btn) {
        btn.addEventListener('click', function () {
            if (partyInput.disabled) return;
            var next = (parseInt(partyInput.value, 10) || 1) + parseInt(btn.dataset.step, 10);
            partyInput.value = Math.min(20, Math.max(1, next));
            partyInput.dispatchEvent(new Event('change', { bubbles: true }));   // kiểm tra lại giờ
        });
    });

    // ── Trạng thái ban đầu ───────────────────
    if (posted) {
        setParty(!!slotSelect.value);   // gửi lại do lỗi: giữ nguyên lựa chọn
    } else {
        slotSelect.value = '';          // lần đầu: bắt khách tự chọn giờ
        setParty(false);
    }
    loadSlots();

    // ── Nút gửi: trạng thái đang xử lý ───────
    if (submitBtn) {
        form.addEventListener('submit', function () {
            // ô bị khoá sẽ không được gửi → mở lại trước khi submit
            partyInput.disabled = false;
            submitBtn.disabled = true;
            submitBtn.innerHTML =
                '<span class="spinner-border spinner-border-sm me-2"></span>' +
                'Đang xử lý...';
        });
    }
}());