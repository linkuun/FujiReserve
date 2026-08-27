/* ════════════════════════════════════════════════
   FujiReserve – Menu Management JS
   Image preview before upload
════════════════════════════════════════════════ */
(function () {
    'use strict';

    var fileInput   = document.getElementById('imageFileInput');
    var imgPreview  = document.getElementById('imgPreview');
    var placeholder = document.getElementById('imgPlaceholderIcon');
    var placeholderText = document.getElementById('imgPlaceholderText');

    if (!fileInput || !imgPreview) return;

    fileInput.addEventListener('change', function () {
        var file = this.files[0];
        if (!file) return;

        // Validate type
        var allowed = ['image/jpeg', 'image/png', 'image/webp'];
        if (!allowed.includes(file.type)) {
            alert('Chỉ chấp nhận ảnh JPG, PNG hoặc WebP.');
            this.value = '';
            return;
        }

        // Validate size (5MB)
        if (file.size > 5 * 1024 * 1024) {
            alert('Kích thước ảnh tối đa 5MB.');
            this.value = '';
            return;
        }

        // Show preview
        var reader = new FileReader();
        reader.onload = function (e) {
            imgPreview.src   = e.target.result;
            imgPreview.style.display = 'block';
            if (placeholder)     placeholder.style.display    = 'none';
            if (placeholderText) placeholderText.textContent  = file.name;
        };
        reader.readAsDataURL(file);
    });

}());