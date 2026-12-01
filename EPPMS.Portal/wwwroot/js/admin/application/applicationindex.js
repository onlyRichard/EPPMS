const ApplicationIndex = {
    /* Selectors */
    selectors: {
        page: "#applicationsPage",
        form: "#applicationForm",
        table: ".application-table",
        drawer: "#applicationDrawer",
        menu: "#applicationMenu",
        error: "#drawerError",
        newButton: "#btnNewApplication",
        saveButton: "#btnSaveApplication",
        actionButton: ".application-action",
        viewButton: "#btnViewApplication",
        closeButton: "#btnCloseApplication",
        editButton: "#btnEditApplication",
        deleteButton: "#btnDeleteApplication",
        deleteModal: "#deleteApplicationModal",
        deleteAppId: "#deleteAppId",
        appIdGroup: "#appIdGroup",
        appId: "#appId",
        appName: "#appName",
        appDescription: "#appDescription",
        appTech: "#appTech",
        appUrl: "#appUrl",
        appHealth: "#appHealth",
        appNotes: "#appNotes",
        drawerTitle: "#drawerTitle",
        drawerSubtitle: "#drawerSubtitle",
        drawerIcon: "#drawerIcon",
        drawerSubmitLabel: "#drawerSubmitLabel",
        descriptionCounter: "#descriptionCounter",
        technicalCounter: "#technicalCounter",
        applicationSummary: "#applicationSummary",
        appHealthDropdown: "#appHealthDropdown",
        appHealthToggle: "#appHealthToggle",
        appHealthSelected: "#appHealthSelected",
        appHealthValidation: "#appHealthValidation",
        appHealthOption: ".application-health-option"
    },

    /* State */
    mode: "create",
    selectedId: null,
    anchor: null,
    busy: false,
    requestVersion: 0,
    table: null,
    drawer: null,
    form: null,
    menu: null,
    submit: null,
    error: null,

    /* Initialization */
    initialize: function () {
        if (!this.getElement("page")) return;
        this.initializeElements();
        this.initializeDataTable();
        this.initializeHealthDropdown();
        this.registerEvents();
        this.updateCounters();
    },

    /* Initialize Elements */
    initializeElements: function () {
        this.form = this.getElement("form");
        this.menu = this.getElement("menu");
        this.submit = this.getElement("saveButton");
        this.error = this.getElement("error");
        this.drawer = bootstrap.Offcanvas.getOrCreateInstance(this.getElement("drawer"));
        document.body.appendChild(this.menu);
    },

    /* Element Helper */
    getElement: function (name) {
        return document.querySelector(this.selectors[name]);
    },

    /* DataTable Initialization */
    initializeDataTable: function () {
        const self = this;
        this.table = $(this.selectors.table).DataTable({
            pageLength: 10,
            lengthChange: true,
            lengthMenu: [10, 20, 30, 50, 100],
            paging: true,
            ordering: true,
            searching: true,
            responsive: true,
            autoWidth: false,
            info: false,
            columnDefs: [
                { targets: -1, orderable: false, searchable: false, responsivePriority: 1 },
                { targets: 1, responsivePriority: 2 }
            ],
            language: {
                search: "Search:",
                searchPlaceholder: "Search application...",
                emptyTable: "No applications found.",
                zeroRecords: "No matching applications found."
            },
            drawCallback: function () {
                self.updateTableSummary(this.api().page.info());
            }
        });
    },

    /* Table Summary */
    updateTableSummary: function (info) {
        const start = info.recordsDisplay ? info.start + 1 : 0;
        this.getElement("applicationSummary").textContent = `Showing ${start} to ${info.end} of ${info.recordsDisplay} entries`;
    },

    /* Register Events */
    registerEvents: function () {
        const self = this;

        /* New Application */
        this.getElement("newButton").addEventListener("click", function () {
            self.onNewApplicationClicked();
        });

        /* Application Action Menu */
        document.addEventListener("click", function (event) {
            self.onDocumentClicked(event);
        });

        /* View Application */
        this.getElement("viewButton").addEventListener("click", function () {
            self.onViewApplicationClicked();
        });

        /* Update Application */
        this.getElement("editButton").addEventListener("click", function () {
            self.onEditApplicationClicked();
        });

        /* Delete Application */
        this.getElement("deleteButton").addEventListener("click", function () {
            self.onDeleteApplicationClicked();
        });

        /* Form Submission */
        this.form.addEventListener("submit", function (event) {
            self.onFormSubmitted(event);
        });

        /* Character Counters */
        this.form.addEventListener("input", function () {
            self.updateCounters();
        });

        /* Technical Details */
        this.getElement("appTech").addEventListener("keydown", function (event) {
            self.onTechnicalDetailsKeyDown(event);
        });

        /* Escape Key */
        document.addEventListener("keydown", function (event) {
            if (event.key === "Escape") self.closeMenu();
        });

        /* Window Resize */
        window.addEventListener("resize", function () {
            self.closeMenu();
        });

        /* Document Scroll */
        document.addEventListener("scroll", function () {
            self.closeMenu();
        }, true);

        /* DataTable Redraw */
        this.table.on("draw", function () {
            self.closeMenu();
        });

        /* Drawer Opening Completed */
        this.getElement("drawer").addEventListener("shown.bs.offcanvas", function () {
            self.adjustDataTable();
        });

        /* Drawer Closing */
        this.getElement("drawer").addEventListener("hide.bs.offcanvas", function (event) {
            if (self.busy) {
                event.preventDefault();
                return;
            }
            self.requestVersion++;
            self.closeMenu();
        });

        /* Drawer Closing Completed */
        this.getElement("drawer").addEventListener("hidden.bs.offcanvas", function () {
            self.adjustDataTable();
        });
    },

    /* Document Click Handler */
    onDocumentClicked: function (event) {
        const actionButton = event.target.closest(this.selectors.actionButton);
        if (actionButton) {
            event.preventDefault();
            this.toggleMenu(actionButton);
            return;
        }
        if (!this.menu.contains(event.target)) this.closeMenu();
    },

    /* Toggle Application Action Menu */
    toggleMenu: function (actionButton) {
        if (this.busy) return;
        const wasOpen = !this.menu.hidden && this.anchor === actionButton;
        this.closeMenu();
        if (wasOpen) return;
        this.anchor = actionButton;
        this.selectedId = actionButton.dataset.id;
        this.menu.hidden = false;
        this.positionMenu(actionButton);
        actionButton.setAttribute("aria-expanded", "true");
    },

    /* Position Action Menu */
    positionMenu: function (actionButton) {
        const rect = actionButton.getBoundingClientRect();
        const menuWidth = this.menu.offsetWidth;
        const menuHeight = this.menu.offsetHeight;
        const left = Math.max(8, Math.min(rect.right - menuWidth, window.innerWidth - menuWidth - 8));
        let top = rect.bottom + 6;
        if (top + menuHeight > window.innerHeight - 8) {
            top = Math.max(8, rect.top - menuHeight - 6);
        }
        this.menu.style.left = `${left}px`;
        this.menu.style.top = `${top}px`;
    },

    /* Close Action Menu */
    closeMenu: function () {
        this.menu.hidden = true;
        if (this.anchor) this.anchor.setAttribute("aria-expanded", "false");
        this.anchor = null;
    },

    /* Configure Application Drawer */
    configureDrawer: function (mode) {
        this.mode = mode;
        const isCreate = mode === "create";
        const isUpdate = mode === "update";
        const isView = mode === "view";

        this.form.reset();
        this.hideError();
        this.clearHealthValidation();

        /* Application ID */
        this.getElement("appIdGroup").hidden = isCreate;
        this.getElement("appId").disabled = !isUpdate;
        this.getElement("appId").readOnly = true;

        /* Editable / Read-only Fields */
        for (const name of ["appName", "appDescription", "appTech", "appUrl", "appNotes"]) {
            this.getElement(name).disabled = isView;
        }

        /* Current Health Dropdown */
        this.getElement("appHealth").disabled = isView;
        const toggle = this.getElement("appHealthToggle");
        bootstrap.Dropdown.getOrCreateInstance(toggle).hide();
        toggle.disabled = isView;
        this.getElement("appHealthDropdown").querySelectorAll(this.selectors.appHealthOption).forEach(option => {
            option.disabled = isView;
        });
        this.synchronizeHealthDropdown();

        /* Drawer Header */
        this.getElement("drawerTitle").textContent = isView ? "View Application" : isUpdate ? "Update Application" : "Add Application";
        this.getElement("drawerSubtitle").textContent = isView ? "View application information." : isUpdate ? "Modify the application details." : "Register a new application in the portfolio.";
        this.getElement("drawerIcon").className = isView ? "bi bi-eye" : isUpdate ? "bi bi-pencil-square" : "bi bi-plus-lg";

        /* Drawer Footer */
        this.getElement("drawerSubmitLabel").textContent = isUpdate ? "Update Application" : "Save Application";
        this.getElement("closeButton").textContent = isView ? "Close" : "Cancel";
        this.submit.hidden = isView;
        this.submit.disabled = !isCreate;

        const submitIcon = this.submit.querySelector("i");
        if (submitIcon) submitIcon.className = "bi bi-floppy";

        /* Form Handler */
        this.form.action = isUpdate ? this.form.dataset.updateUrl : this.form.dataset.createUrl;

        /* Character Counters */
        this.getElement("descriptionCounter").hidden = isView;
        this.getElement("technicalCounter").hidden = isView;
        this.updateCounters();
    },

    /* Add Application */
    onNewApplicationClicked: function () {
        if (this.busy) return;
        this.requestVersion++;
        this.closeMenu();
        this.configureDrawer("create");
        this.drawer.show();
    },

    /* View Application */
    onViewApplicationClicked: function () {
        this.openExistingApplication("view");
    },

    /* Update Application */
    onEditApplicationClicked: function () {
        this.openExistingApplication("update");
    },

    /* Load Existing Application */
    openExistingApplication: async function (mode) {
        if (this.busy || !this.selectedId) return;
        const appId = this.selectedId;
        const version = ++this.requestVersion;
        this.closeMenu();
        this.configureDrawer(mode);
        this.drawer.show();

        try {
            const url = new URL(this.form.dataset.detailsUrl, window.location.href);
            url.searchParams.set("id", appId);

            const response = await fetch(url, {
                method: "GET",
                headers: { Accept: "application/json" }
            });

            if (!response.ok) {
                throw new Error("Unable to load application details.");
            }

            const application = await response.json();
            if (version !== this.requestVersion) return;

            this.populateApplicationForm(application);
            this.updateCounters();
            this.submit.disabled = mode === "view";
        } catch (error) {
            if (version !== this.requestVersion) return;
            this.showError(error.message);
            this.submit.disabled = true;
        }
    },

    /* Populate Application Form */
    populateApplicationForm: function (application) {
        this.getElement("appId").value = application.appId ?? "";
        this.getElement("appName").value = application.applicationModule ?? "";
        this.getElement("appDescription").value = application.description ?? "";
        this.getElement("appTech").value = application.techDetails ?? "";
        this.getElement("appUrl").value = application.productionUrl ?? "";
        this.getElement("appHealth").value = application.currentHealthId ?? "";
        this.getElement("appNotes").value = application.notes ?? "";
        this.synchronizeHealthDropdown();
    },

    /* Delete Application */
    onDeleteApplicationClicked: function () {
        if (this.busy || !this.selectedId) return;
        const appId = this.selectedId;
        this.closeMenu();
        this.getElement("deleteAppId").value = appId;

        const deleteModal = bootstrap.Modal.getOrCreateInstance(this.getElement("deleteModal"));
        const drawerElement = this.getElement("drawer");

        if (drawerElement.classList.contains("show") || drawerElement.classList.contains("showing")) {
            drawerElement.addEventListener("hidden.bs.offcanvas", function () {
                deleteModal.show();
            }, { once: true });
            this.drawer.hide();
        } else {
            deleteModal.show();
        }
    },

    /* Save / Update Application */
    onFormSubmitted: async function (event) {
        event.preventDefault();

        /* Prevent Submission in View Mode */
        if (this.mode === "view" || this.busy || this.submit.disabled) return;
        if (!this.form.reportValidity()) return;
        if (!this.validateHealthDropdown()) return;

        this.hideError();
        this.busy = true;
        this.disableSubmitButton();

        try {
            const url = this.mode === "create" ? this.form.dataset.createUrl : this.form.dataset.updateUrl;
            const response = await fetch(url, {
                method: "POST",
                body: new FormData(this.form),
                headers: { Accept: "application/json" }
            });

            const contentType = response.headers.get("content-type") || "";
            if (!contentType.includes("application/json")) {
                throw new Error("The server returned an unexpected response.");
            }

            const result = await response.json();
            if (!response.ok || !result.success) {
                throw new Error(result.message || "Unable to save application.");
            }

            window.location.reload();
        } catch (error) {
            this.showError(error.message);
            this.busy = false;
            this.enableSubmitButton();
        }
    },

    /* Disable Submit Button */
    disableSubmitButton: function () {
        this.submit.disabled = true;
        this.getElement("drawerSubmitLabel").textContent = this.mode === "create" ? "Saving..." : "Updating...";
        const icon = this.submit.querySelector("i");
        if (icon) icon.className = "spinner-border spinner-border-sm";
    },

    /* Enable Submit Button */
    enableSubmitButton: function () {
        this.submit.disabled = this.mode === "view";
        this.getElement("drawerSubmitLabel").textContent = this.mode === "create" ? "Save Application" : "Update Application";
        const icon = this.submit.querySelector("i");
        if (icon) icon.className = "bi bi-floppy";
    },

    /* Character Counters */
    updateCounters: function () {
        const descriptionLength = this.getElement("appDescription").value.length;
        const technicalLength = this.getElement("appTech").value.length;
        this.getElement("descriptionCounter").textContent = `${descriptionLength} / 500`;
        this.getElement("technicalCounter").textContent = `${technicalLength} / 1000`;
    },

    /* Technical Details Enter Key */
    onTechnicalDetailsKeyDown: function (event) {
        if (this.mode === "view" || event.key !== "Enter") return;
        event.preventDefault();

        const textarea = event.target;
        const value = textarea.value.trimEnd().replace(/,+\s*$/, "");
        if (!value || value.length + 2 > 1000) return;

        textarea.value = value + ", ";
        textarea.setSelectionRange(textarea.value.length, textarea.value.length);
        this.updateCounters();
    },

    /* Show Error Message */
    showError: function (message) {
        this.error.textContent = message;
        this.error.hidden = false;
    },

    /* Hide Error Message */
    hideError: function () {
        this.error.textContent = "";
        this.error.hidden = true;
    },

    /* Adjust DataTable */
    adjustDataTable: function () {
        if (!this.table) return;
        this.table.columns.adjust();
        if (this.table.responsive) this.table.responsive.recalc();
    },

    /* Initialize Current Health Dropdown */
    initializeHealthDropdown: function () {
        const self = this;
        const select = this.getElement("appHealth");
        const dropdown = this.getElement("appHealthDropdown");
        const toggle = this.getElement("appHealthToggle");

        select.required = false;
        select.classList.add("health-enhanced");
        dropdown.hidden = false;
        toggle.setAttribute("aria-required", "true");

        document.getElementById("appHealthLabel").setAttribute("for", "appHealthToggle");
        bootstrap.Dropdown.getOrCreateInstance(toggle);

        dropdown.querySelectorAll(this.selectors.appHealthOption).forEach(function (option) {
            option.addEventListener("click", function () {
                self.selectHealth(this.dataset.value);
            });
        });

        select.addEventListener("change", function () {
            self.synchronizeHealthDropdown();
        });

        this.synchronizeHealthDropdown();
    },

    /* Select Current Health */
    selectHealth: function (value) {
        if (this.mode === "view") return;

        const select = this.getElement("appHealth");
        select.value = value;
        select.dispatchEvent(new Event("change", { bubbles: true }));

        this.clearHealthValidation();

        const toggle = this.getElement("appHealthToggle");
        bootstrap.Dropdown.getOrCreateInstance(toggle).hide();
        toggle.focus();
    },

    /* Synchronize Health Dropdown */
    synchronizeHealthDropdown: function () {
        const select = this.getElement("appHealth");
        const selected = this.getElement("appHealthSelected");
        const dropdown = this.getElement("appHealthDropdown");
        const options = dropdown.querySelectorAll(this.selectors.appHealthOption);

        let selectedOption = null;

        options.forEach(function (option) {
            const isSelected = option.dataset.value === select.value;
            option.classList.toggle("active", isSelected);
            option.setAttribute("aria-pressed", String(isSelected));
            if (isSelected) selectedOption = option;
        });

        selected.replaceChildren();

        if (!selectedOption) {
            selected.className = "application-health-placeholder";
            selected.textContent = "Select current health...";
            return;
        }

        selected.className = `application-health ${selectedOption.dataset.health}`;

        const icon = document.createElement("i");
        icon.className = `bi ${selectedOption.dataset.icon}`;

        selected.appendChild(icon);
        selected.appendChild(document.createTextNode(selectedOption.dataset.name));
    },

    /* Validate Current Health */
    validateHealthDropdown: function () {
        if (this.mode === "view") return true;

        const select = this.getElement("appHealth");
        const toggle = this.getElement("appHealthToggle");
        const validation = this.getElement("appHealthValidation");

        if (!select.value) {
            toggle.classList.add("is-invalid");
            toggle.setAttribute("aria-invalid", "true");
            toggle.setAttribute("aria-describedby", "appHealthValidation");
            validation.hidden = false;
            toggle.focus();
            return false;
        }

        this.clearHealthValidation();
        return true;
    },

    /* Clear Health Validation */
    clearHealthValidation: function () {
        const toggle = this.getElement("appHealthToggle");
        const validation = this.getElement("appHealthValidation");

        toggle.classList.remove("is-invalid");
        toggle.removeAttribute("aria-invalid");
        toggle.removeAttribute("aria-describedby");
        validation.hidden = true;
    }
};

/* Document Ready */
$(function () {
    ApplicationIndex.initialize();
});