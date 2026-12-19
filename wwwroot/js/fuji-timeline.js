/* ════════════════════════════════════════════════════════
   FujiReserve – Timeline View JS
   Core: vạch đỏ luôn = giờ thực; mặc định auto-scroll giữ
   vạch đỏ ở giữa viewport; khi user tương tác scroll ngang
   thì ngừng auto-scroll, vạch đỏ tiếp tục trôi theo giờ thực
   trên trục đã đứng yên. Reset khi F5 hoặc bấm nút.
════════════════════════════════════════════════════════ */
(function () {
    'use strict';

    var cfg = window.__timelineConfig || {};
    if (!cfg.isToday) {
        initTooltipAndClicks();
        return;
    }

    var scrollOuter = document.getElementById('tlScrollOuter');
    var scrollInner = document.getElementById('tlScrollInner');
    var nowLine = document.getElementById('tlNowLine');
    var nowBadge = document.getElementById('tlNowBadge');
    var btnReset = document.getElementById('btnNowReset');

    if (!scrollOuter || !scrollInner || !nowLine) {
        initTooltipAndClicks();
        return;
    }

    var autoScroll = true;

    // Đo vị trí THỰC của track bằng DOM, không dùng hằng số cứng.
    // Lấy 1 .tl-row-track bất kỳ làm chuẩn – mọi track thẳng hàng
    // theo trục X nên luôn đúng bất kể responsive width cột label.
    function getTrackGeometry() {
        var sampleTrack = scrollInner.querySelector('.tl-row-track');
        if (!sampleTrack) {
            return { offsetLeft: 0, width: scrollInner.offsetWidth };
        }
        return {
            offsetLeft: sampleTrack.offsetLeft,
            width: sampleTrack.offsetWidth
        };
    }

    function getNowOffsetPx() {
        var now = new Date();
        var openTotalMin = cfg.openHour * 60 + cfg.openMinute;
        var nowTotalMin = now.getHours() * 60 + now.getMinutes() +
            now.getSeconds() / 60;
        var elapsedMin = nowTotalMin - openTotalMin;
        var clamped = Math.max(0, Math.min(elapsedMin, cfg.totalMinutes));

        var geo = getTrackGeometry();
        var offsetInTrack = cfg.totalMinutes > 0
            ? (clamped / cfg.totalMinutes) * geo.width
            : 0;

        return geo.offsetLeft + offsetInTrack;
    }

    function updateNowLinePosition() {
        var offsetPx = getNowOffsetPx();
        nowLine.style.left = offsetPx + 'px';

        var now = new Date();
        var hh = String(now.getHours()).padStart(2, '0');
        var mm = String(now.getMinutes()).padStart(2, '0');
        if (nowBadge) nowBadge.textContent = hh + ':' + mm;

        return offsetPx;
    }

    function autoScrollTick() {
        var offsetPx = updateNowLinePosition();

        if (autoScroll) {
            var viewportWidth = scrollOuter.clientWidth;
            var targetScroll = offsetPx - viewportWidth / 2;
            var maxScroll = scrollInner.offsetWidth - viewportWidth;
            targetScroll = Math.max(0, Math.min(targetScroll, maxScroll));
            scrollOuter.scrollLeft = targetScroll;
        }

        requestAnimationFrame(autoScrollTick);
    }

    var interactionEvents = ['wheel', 'touchstart', 'mousedown'];
    interactionEvents.forEach(function (evt) {
        scrollOuter.addEventListener(evt, function () {
            autoScroll = false;
        }, { passive: true });
    });

    if (btnReset) {
        btnReset.addEventListener('click', function () {
            autoScroll = true;
            var offsetPx = getNowOffsetPx();
            var viewportWidth = scrollOuter.clientWidth;
            var targetScroll = offsetPx - viewportWidth / 2;
            var maxScroll = scrollInner.offsetWidth - viewportWidth;
            targetScroll = Math.max(0, Math.min(targetScroll, maxScroll));
            scrollOuter.scrollTo({ left: targetScroll, behavior: 'smooth' });
        });
    }

    requestAnimationFrame(function () {
        updateNowLinePosition();
        var offsetPx = getNowOffsetPx();
        var viewportWidth = scrollOuter.clientWidth;
        var targetScroll = offsetPx - viewportWidth / 2;
        var maxScroll = scrollInner.offsetWidth - viewportWidth;
        targetScroll = Math.max(0, Math.min(targetScroll, maxScroll));
        scrollOuter.scrollLeft = targetScroll;

        requestAnimationFrame(autoScrollTick);
    });

    initTooltipAndClicks();

    function initTooltipAndClicks() {
        var tooltip = document.getElementById('tlTooltip');

        document.querySelectorAll('.tl-block').forEach(function (block) {
            block.addEventListener('mouseenter', function (e) {
                showBlockTooltip(this, e.clientX, e.clientY);
            });
            block.addEventListener('mousemove', function (e) {
                showBlockTooltip(this, e.clientX, e.clientY);
            });
            block.addEventListener('mouseleave', function () {
                tooltip.classList.remove('show');
            });
        });

        function showBlockTooltip(el, x, y) {
            if (!tooltip) return;
            var guest = el.dataset.guest;
            var phone = el.dataset.phone;
            var party = el.dataset.party;
            var time = el.dataset.time;
            var notes = el.dataset.notes;
            var type = el.dataset.type;

            var html = '<div class="tl-tooltip-title">' + guest + '</div>';
            html += '<div class="tl-tooltip-row"><i class="bi bi-clock"></i>' +
                time + '</div>';
            html += '<div class="tl-tooltip-row"><i class="bi bi-people"></i>' +
                party + ' người</div>';
            html += '<div class="tl-tooltip-row"><i class="bi bi-telephone"></i>' +
                phone + '</div>';
            if (type === 'WalkIn') {
                html += '<div class="tl-tooltip-row"><i class="bi bi-person-walking"></i>Walk-in</div>';
            }
            if (notes) {
                html += '<div class="tl-tooltip-row"><i class="bi bi-chat-left-text"></i>' +
                    notes + '</div>';
            }

            tooltip.innerHTML = html;

            var tw = 220, th = tooltip.offsetHeight || 90;
            var vpW = window.innerWidth, vpH = window.innerHeight;
            var left = x + 14, top = y - 10;
            if (left + tw > vpW - 10) left = x - tw - 14;
            if (top + th > vpH - 10) top = vpH - th - 10;

            tooltip.style.left = left + 'px';
            tooltip.style.top = top + 'px';
            tooltip.classList.add('show');
        }

        document.querySelectorAll('.tl-row-track').forEach(function (track) {
            track.addEventListener('click', function (e) {
                if (e.target.closest('.tl-block')) return;

                var row = this.closest('.tl-row');
                var tableId = row.dataset.tableId;
                var tableName = row.dataset.tableName;
                var occupied = row.dataset.occupied === 'true';

                if (occupied) {
                    showOccupiedToast(tableName);
                    return;
                }

                fetch('/timeline/checkoccupied?tableId=' + tableId)
                    .then(function (r) { return r.json(); })
                    .then(function (data) {
                        if (data.occupied) {
                            showOccupiedToast(tableName);
                        } else {
                            openWalkInModal(tableId);
                        }
                    })
                    .catch(function () {
                        openWalkInModal(tableId);
                    });
            });
        });

        function showOccupiedToast(tableName) {
            var toastEl = document.getElementById('tlOccupiedToast');
            var body = document.getElementById('tlOccupiedToastBody');
            if (!toastEl || !body) return;
            body.textContent =
                'Bàn ' + tableName + ' đang có booking, không thể nhận walk-in lúc này.';
            var toast = bootstrap.Toast.getOrCreateInstance(toastEl);
            toast.show();
        }
    }

    // ══════════════════════════════════════════
    // MODAL WALK-IN (mở khi click ô bàn trống)
    // ══════════════════════════════════════════
    var walkInModalEl = document.getElementById('walkInModal');
    var walkInModalBody = document.getElementById('walkInModalBody');
    var bsWalkInModal = walkInModalEl ? new bootstrap.Modal(walkInModalEl) : null;

    function openWalkInModal(tableId) {
        if (!bsWalkInModal) {
            window.location.href = '/walkin?tableId=' + tableId;
            return;
        }
        walkInModalBody.innerHTML = '<div class="text-center py-5"><span class="spinner-border"></span></div>';
        bsWalkInModal.show();
        fetch('/walkin?tableId=' + tableId, { headers: { 'X-Requested-With': 'XMLHttpRequest' } })
            .then(function (r) { return r.text(); })
            .then(function (html) {
                walkInModalBody.innerHTML = html;
                bindWalkInForm();
            });
    }

    function bindWalkInForm() {
        var form = walkInModalBody.querySelector('#walkInForm');
        var btnCancel = walkInModalBody.querySelector('#btnCancelWalkIn');
        var btnClose = walkInModalBody.querySelector('#btnCloseWalkInModal');
        if (btnCancel) btnCancel.addEventListener('click', function () { bsWalkInModal.hide(); });
        if (btnClose) btnClose.addEventListener('click', function () { bsWalkInModal.hide(); });

        // Stepper +/- cho ô Số người
        var partyInput = walkInModalBody.querySelector('#partySizeInput');
        var btnMinus = walkInModalBody.querySelector('#btnPartyMinus');
        var btnPlus = walkInModalBody.querySelector('#btnPartyPlus');
        if (partyInput && btnMinus && btnPlus) {
            var step = function (delta) {
                var min = parseInt(partyInput.min, 10) || 1;
                var max = parseInt(partyInput.max, 10) || 999;
                var val = (parseInt(partyInput.value, 10) || min) + delta;
                if (val < min) val = min;
                if (val > max) val = max;
                partyInput.value = val;
            };
            btnMinus.addEventListener('click', function () { step(-1); });
            btnPlus.addEventListener('click', function () { step(1); });
        }

        if (!form) return;

        form.addEventListener('submit', function (e) {
            e.preventDefault();
            var fd = new FormData(form);
            fetch(form.action, {
                method: 'POST',
                headers: { 'X-Requested-With': 'XMLHttpRequest' },
                body: fd
            }).then(function (res) {
                var ct = res.headers.get('content-type') || '';
                if (ct.indexOf('application/json') !== -1) {
                    return res.json().then(function (data) {
                        if (data.success) {
                            bsWalkInModal.hide();
                            window.location.reload();
                        } else {
                            alert(data.error || 'Có lỗi xảy ra.');
                        }
                    });
                }
                return res.text().then(function (html) {
                    walkInModalBody.innerHTML = html;
                    bindWalkInForm();
                });
            });
        });
    }

}());