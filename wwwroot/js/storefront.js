(function () {
    if (typeof window === "undefined" || !window.document) {
        return;
    }

    const toastContainerId = "cart-toast-container";

    const updateCartBadge = (quantity) => {
        const badge = document.getElementById("cart-count-badge");
        if (badge) {
            badge.textContent = quantity;
        }
    };

    const showToast = (message, success = true) => {
        let container = document.getElementById(toastContainerId);
        if (!container) {
            container = document.createElement("div");
            container.id = toastContainerId;
            container.style.position = "fixed";
            container.style.top = "1rem";
            container.style.right = "1rem";
            container.style.zIndex = "1080";
            document.body.appendChild(container);
        }

        const alert = document.createElement("div");
        alert.className = `alert alert-${success ? "success" : "danger"} shadow-sm`;
        alert.textContent = message;
        container.appendChild(alert);

        setTimeout(() => {
            alert.classList.add("fade");
            setTimeout(() => alert.remove(), 300);
        }, 3000);
    };

    const registerAjaxForm = (form, options = {}) => {
        if (!form || form.dataset.ajaxBound === "true") {
            return;
        }

        const handler = async (event) => {
            if (!window.fetch) {
                return;
            }

            event.preventDefault();

            const formData = new FormData(form);
            const action = form.getAttribute("action") || window.location.pathname;
            const method = (form.getAttribute("method") || "POST").toUpperCase();

            try {
                const response = await fetch(action, {
                    method,
                    body: formData,
                    headers: {
                        "X-Requested-With": "XMLHttpRequest"
                    }
                });

                if (!response.ok) {
                    throw new Error("Request failed");
                }

                const data = await response.json();
                if (typeof data.cartQuantity !== "undefined") {
                    updateCartBadge(data.cartQuantity);
                }
                if (data.message) {
                    showToast(data.message, data.success !== false);
                }

                if (typeof options.onSuccess === "function") {
                    options.onSuccess(data, form);
                }
            }
            catch (error) {
                form.removeEventListener("submit", handler);
                form.submit();
            }
        };

        form.addEventListener("submit", handler);
        form.dataset.ajaxBound = "true";
    };

    const init = () => {
        document.querySelectorAll(".add-to-cart-form").forEach(form => registerAjaxForm(form));
        document.querySelectorAll(".cart-update-form").forEach(form => registerAjaxForm(form, {
            onSuccess: () => window.location.reload()
        }));
        document.querySelectorAll(".cart-remove-form").forEach(form => registerAjaxForm(form, {
            onSuccess: () => window.location.reload()
        }));
    };

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", init);
    } else {
        init();
    }
})();
