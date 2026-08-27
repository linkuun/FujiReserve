// Last updated
var el = document.getElementById('lastUpdated');
if (el) {
    var n = new Date();
    el.textContent =
        String(n.getHours()).padStart(2,'0') + ':' +
        String(n.getMinutes()).padStart(2,'0');
}
// Auto-refresh mỗi 60s
setTimeout(function() { location.reload(); }, 60000);