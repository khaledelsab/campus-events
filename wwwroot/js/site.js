document.addEventListener('click', function (e) {
    var el = e.target.closest('[data-confirm]');
    if (el && !confirm(el.getAttribute('data-confirm'))) { e.preventDefault(); }
});
// Automatically close success alerts after 5 seconds to improve user experience and reduce clutter on the page
setTimeout(function () {
    document.querySelectorAll('.alert-success.alert-dismissible').forEach(function (a) {        bootstrap.Alert.getOrCreateInstance(a).close();
    });
}, 5000);
// Automatically submit forms when elements with the data-autosubmit attribute change, allowing for dynamic form submissions without requiring a separate submit button
document.querySelectorAll('[data-autosubmit]').forEach(function (el) {
    el.addEventListener('change', function () { el.form.submit(); });
});
