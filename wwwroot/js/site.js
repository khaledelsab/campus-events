// confirm dialogs: <button data-confirm="Are you sure?">
document.addEventListener('click', function (e) {
    var el = e.target.closest('[data-confirm]');
    if (el && !confirm(el.getAttribute('data-confirm'))) { e.preventDefault(); }
});

// auto-hide success alerts after 5 seconds
setTimeout(function () {
    document.querySelectorAll('.alert-success').forEach(function (a) {
        bootstrap.Alert.getOrCreateInstance(a).close();
    });
}, 5000);

// auto-submit filter form when a select/checkbox changes
document.querySelectorAll('[data-autosubmit]').forEach(function (el) {
    el.addEventListener('change', function () { el.form.submit(); });
});
