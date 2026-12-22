document.addEventListener('click', function (e) {
    var el = e.target.closest('[data-confirm]');
    if (el && !confirm(el.getAttribute('data-confirm'))) { e.preventDefault(); }
});

setTimeout(function () {
    document.querySelectorAll('.alert-success.alert-dismissible').forEach(function (a) {        bootstrap.Alert.getOrCreateInstance(a).close();
    });
}, 5000);

document.querySelectorAll('[data-autosubmit]').forEach(function (el) {
    el.addEventListener('change', function () { el.form.submit(); });
});
