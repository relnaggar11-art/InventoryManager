(function () {
    const pageRoot = document.getElementById("lookupPage");
    if (!pageRoot) {
        return;
    }

    const listUrl = pageRoot.dataset.listUrl;
    const createUrl = pageRoot.dataset.createUrl;
    const detailsUrl = pageRoot.dataset.detailsUrl;
    const editUrl = pageRoot.dataset.editUrl;
    const deleteUrl = pageRoot.dataset.deleteUrl;
    const entityName = pageRoot.dataset.entityName || "Record";

    const searchForm = document.getElementById("lookupSearchForm");
    const searchInput = document.getElementById("searchTermInput");
    const clearSearchBtn = document.getElementById("clearSearchBtn");
    const listContainer = document.getElementById("listContainer");
    const alertContainer = document.getElementById("ajaxAlertContainer");
    const loadingIndicator = document.getElementById("loadingIndicator");
    const modalElement = document.getElementById("lookupModal");
    const modalTitle = document.getElementById("lookupModalLabel");
    const modalBody = document.getElementById("lookupModalBody");
    const modal = bootstrap.Modal.getOrCreateInstance(modalElement);

    let currentPage = 1;

    function syncCurrentPageFromDom() {
        const wrapper = listContainer.querySelector("[data-current-page]");
        if (wrapper) {
            const parsed = parseInt(wrapper.getAttribute("data-current-page"), 10);
            if (!Number.isNaN(parsed) && parsed > 0) {
                currentPage = parsed;
            }
        }
    }

    function setLoading(isLoading) {
        if (!loadingIndicator) {
            return;
        }
        loadingIndicator.classList.toggle("d-none", !isLoading);
    }

    function showAlert(message, type) {
        if (!alertContainer) {
            return;
        }
        alertContainer.innerHTML = "";

        const alertDiv = document.createElement("div");
        alertDiv.className = `alert alert-${type} alert-dismissible fade show`;
        alertDiv.setAttribute("role", "alert");

        const messageSpan = document.createElement("span");
        messageSpan.textContent = message;

        const closeBtn = document.createElement("button");
        closeBtn.type = "button";
        closeBtn.className = "btn-close";
        closeBtn.setAttribute("data-bs-dismiss", "alert");
        closeBtn.setAttribute("aria-label", "Close");

        alertDiv.appendChild(messageSpan);
        alertDiv.appendChild(closeBtn);
        alertContainer.appendChild(alertDiv);
    }

    async function loadList(page) {
        currentPage = page || 1;
        const searchTerm = searchInput ? searchInput.value.trim() : "";
        const params = new URLSearchParams({
            searchTerm: searchTerm,
            page: String(currentPage)
        });

        setLoading(true);
        try {
            const response = await fetch(`${listUrl}?${params.toString()}`, {
                method: "GET",
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (!response.ok) {
                throw new Error("Failed to load records.");
            }

            const html = await response.text();
            listContainer.innerHTML = html;
            syncCurrentPageFromDom();
        } catch (error) {
            showAlert(error.message || "An error occurred while loading the list.", "danger");
        } finally {
            setLoading(false);
        }
    }

    async function openModal(url, title) {
        modalTitle.textContent = title;
        modalBody.innerHTML = '<div class="text-center py-4"><div class="spinner-border spinner-border-sm me-2" role="status"></div>Loading...</div>';
        modal.show();

        try {
            const response = await fetch(url, {
                method: "GET",
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            if (!response.ok) {
                modal.hide();
                showAlert(`${entityName} could not be found.`, "danger");
                await loadList(currentPage);
                return;
            }

            modalBody.innerHTML = await response.text();
        } catch (error) {
            modal.hide();
            showAlert("Unable to load form. Please try again.", "danger");
        }
    }

    if (searchForm) {
        searchForm.addEventListener("submit", function (e) {
            e.preventDefault();
            loadList(1);
        });
    }

    if (clearSearchBtn) {
        clearSearchBtn.addEventListener("click", function () {
            if (searchInput) {
                searchInput.value = "";
            }
            loadList(1);
        });
    }

    const createBtn = document.getElementById("createLookupBtn");
    if (createBtn) {
        createBtn.addEventListener("click", function () {
            openModal(createUrl, `Create ${entityName}`);
        });
    }

    // Event delegation on listContainer so clicks continue working after partial replacement
    listContainer.addEventListener("click", function (e) {
        const pageLink = e.target.closest(".ajax-page-link");
        if (pageLink) {
            e.preventDefault();
            if (pageLink.closest(".disabled") || pageLink.closest(".active")) {
                return;
            }
            const page = parseInt(pageLink.getAttribute("data-page"), 10);
            if (!Number.isNaN(page) && page > 0) {
                loadList(page);
            }
            return;
        }

        const detailsBtn = e.target.closest(".btn-ajax-details");
        if (detailsBtn) {
            const id = detailsBtn.getAttribute("data-id");
            openModal(`${detailsUrl}/${id}`, `${entityName} Details`);
            return;
        }

        const editBtn = e.target.closest(".btn-ajax-edit");
        if (editBtn) {
            const id = editBtn.getAttribute("data-id");
            openModal(`${editUrl}/${id}`, `Edit ${entityName}`);
            return;
        }

        const deleteBtn = e.target.closest(".btn-ajax-delete");
        if (deleteBtn) {
            const id = deleteBtn.getAttribute("data-id");
            openModal(`${deleteUrl}/${id}`, `Delete ${entityName}`);
        }
    });

    // Event delegation on modalBody so form submission works after validation re-render
    modalBody.addEventListener("submit", async function (e) {
        const form = e.target.closest("form.ajax-lookup-form");
        if (!form) {
            return;
        }

        e.preventDefault();

        const submitBtn = form.querySelector('button[type="submit"]');
        const originalText = submitBtn ? submitBtn.textContent : "";
        if (submitBtn) {
            submitBtn.disabled = true;
            submitBtn.textContent = submitBtn.getAttribute("data-loading-text") || "Saving...";
        }

        setLoading(true);
        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: new FormData(form),
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            const contentType = response.headers.get("content-type") || "";
            if (response.ok && contentType.includes("application/json")) {
                const result = await response.json();
                if (result.success) {
                    modal.hide();
                    showAlert(result.message || `${entityName} saved successfully.`, "success");
                    await loadList(currentPage);
                    return;
                }
            }

            if (response.status === 404) {
                modal.hide();
                showAlert(`${entityName} could not be found.`, "danger");
                await loadList(currentPage);
                return;
            }

            const html = await response.text();
            modalBody.innerHTML = html;
        } catch (error) {
            showAlert("An unexpected error occurred while saving.", "danger");
            if (submitBtn) {
                submitBtn.disabled = false;
                submitBtn.textContent = originalText;
            }
        } finally {
            setLoading(false);
        }
    });

    syncCurrentPageFromDom();
})();
