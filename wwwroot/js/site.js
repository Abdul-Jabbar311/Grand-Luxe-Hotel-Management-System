// =====================================================
//  Grand Luxe Hotel — site.js
//  Shared front-end JavaScript for the MVC application
// =====================================================

// Auto-dismiss Bootstrap alerts after 5 seconds
document.addEventListener('DOMContentLoaded', function () {
    setTimeout(function () {
        document.querySelectorAll('.alert-dismissible').forEach(function (el) {
            var alert = new bootstrap.Alert(el);
            alert.close();
        });
    }, 5000);
});
