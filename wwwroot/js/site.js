// Disable submit button on standard MVC forms when submitting to prevent duplicate requests
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("form[data-disable-on-submit]").forEach(function (form) {
        form.addEventListener("submit", function () {
            if (window.jQuery && typeof window.jQuery(form).valid === "function") {
                if (!window.jQuery(form).valid()) {
                    return;
                }
            }
            const submitButton = form.querySelector('button[type="submit"]');
            if (submitButton && !submitButton.disabled) {
                submitButton.disabled = true;
                const loadingText = submitButton.getAttribute("data-loading-text");
                if (loadingText) {
                    submitButton.textContent = loadingText;
                }
            }
        });
    });
});
