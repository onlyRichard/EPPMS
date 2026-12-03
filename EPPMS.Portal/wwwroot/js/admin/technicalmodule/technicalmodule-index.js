
$(function () {

    "use strict";

    // =====================================================
    // ELEMENT REFERENCES
    // =====================================================

    const $page = $("#technicalModulePage");
    const $table = $("#technicalModuleTable");
    const $drawer = $("#technicalModuleDrawer");
    const $form = $("#technicalModuleForm");
    const $menu = $("#technicalModuleMenu");
    const $deleteModal = $("#deleteTechModuleModal");
    const $deleteForm = $("#deleteForm");
    const $saveButton = $("#btnSaveTechnicalModule");
    const $drawerError = $("#drawerError");

    if (!$page.length) {
        return;
    }
    const currentUserMsid = $page.attr("data-current-user-msid") || "";
    const drawer = bootstrap.Offcanvas.getOrCreateInstance($drawer[0]);
    const deleteModal = bootstrap.Modal.getOrCreateInstance($deleteModal[0]);

    let dataTable = null;
    let selectedTechModuleId = null;
    let $activeActionButton = null;
    let drawerMode = "create";
    let detailsRequest = null;
    let requestVersion = 0;
    let isSubmitting = false;

    // =====================================================
    // TOASTR CONFIGURATION
    // =====================================================

    if (typeof toastr !== "undefined") {
        toastr.options = {
            closeButton: true,
            progressBar: true,
            newestOnTop: true,
            positionClass: "toast-top-right",
            preventDuplicates: true,
            timeOut: 3000
        };
    }

    // =====================================================
    // DATATABLE INITIALIZATION
    // =====================================================

    if ($.fn.DataTable && $table.length) {
        dataTable = $table.DataTable({
            pageLength: 10,
            lengthChange: true,
            ordering: true,
            searching: true,
            info: false,
            lengthMenu: [10, 20, 30, 50, 100],
            responsive: true,
            autoWidth: false,
            order: [[0, "asc"]],
            columnDefs: [
                {
                    targets: -1,
                    orderable: false,
                    searchable: false,
                    responsivePriority: 1
                },
                {
                    targets: 0,
                    responsivePriority: 2
                },
                {
                    targets: 1,
                    responsivePriority: 3
                }
            ],
            language: {
                emptyTable: "No technical modules available.",
                zeroRecords: "No matching technical modules found.",
                search: "Search:",
                searchPlaceholder: "Search technical modules..."
            }
        });
    }

    // =====================================================
    // STATUS ICON MAPPING
    // =====================================================

    const statusIcons = {
            feature: 'bi-box',
            epic: 'bi-layers',
            idea: 'bi-lightbulb',
            completed: 'bi-check-circle',
            approved: 'bi-check-circle',
            pipeline: 'bi-clock',
            'in-progress': 'bi-exclamation-triangle',
            uat: 'bi-hourglass-split',
            'for-review': 'bi-hourglass-split',
            cancelled: 'bi-x-circle',
            rejected: 'bi-x-circle',
            pending: 'bi-clock'
        };

    function normalizeKey(value) {
        return String(value || "")
            .trim()
            .toLowerCase()
            .replace(/\s+/g, "-")
            .replace(/[^a-z0-9-]/g, "");
    }

    // =====================================================
    // CUSTOM DROPDOWN BADGES
    // =====================================================

    function createBadge(type, text) {
        const key = normalizeKey(text);

        const $badge = $("<span>", {
            class: type === "PriorityId"
                ? `feature-priority-badge priority-${key}`
                : `feature-status-badge status-${key}`
        });

        if (type === "StatusId") {
            $("<i>", {
                class: `bi ${statusIcons[key] || "bi-circle"}`
            }).appendTo($badge);
        }

        $("<span>").text(text).appendTo($badge);

        return $badge;
    }

    // =====================================================
    // CUSTOM DROPDOWN INITIALIZATION
    // =====================================================

    function initializeCustomDropdowns() {
        $form.find("[data-technicalmodule-dropdown]").each(function () {
            const $select = $(this);
            const type = $select.data("technicalmodule-dropdown");

            if ($select.data("dropdown-initialized")) {
                return;
            }

            const $wrapper = $("<div>", {
                class: "technicalmodule-custom-dropdown dropdown"
            });

            const $toggle = $("<button>", {
                type: "button",
                class: "technicalmodule-dropdown-toggle dropdown-toggle",
                "data-bs-toggle": "dropdown",
                "aria-expanded": "false",
                "aria-label": type === "PriorityId" ? "Priority" : "Status"
            });

            const $selectedValue = $("<span>", {
                class: "technicalmodule-dropdown-value"
            });

            const $dropdownMenu = $("<div>", {
                class: "dropdown-menu"
            });

            $toggle.append($selectedValue);

            $select.find("option").filter(function () { return this.value && !this.disabled; }).each(function () {
                const $option = $(this);
                const value = $option.val();
                const text = $option.text().trim();

                const $item = $("<button>", {
                    type: "button",
                    class: "dropdown-item technicalmodule-dropdown-option",
                    "data-value": value,
                    disabled: $option.prop("disabled")
                });

                if (value) {
                    $item.append(createBadge(type, text));
                } else {
                    $("<span>").text(text).appendTo($item);
                }

                $("<i>", {
                    class: "bi bi-check-lg technicalmodule-option-check"
                }).appendTo($item);

                $dropdownMenu.append($item);
            });

            $wrapper.append($toggle, $dropdownMenu);
            $select.after($wrapper);

            $select.addClass("visually-hidden");
            $select.attr("tabindex", "-1");

            $select.data("dropdown-initialized", true);
            $select.data("dropdown-wrapper", $wrapper);

            $wrapper.on("click", ".technicalmodule-dropdown-option", function () {
                if (drawerMode === "view" || $select.prop("disabled")) return;
                const value = $(this).attr("data-value");

                $select.val(value).trigger("change");

                bootstrap.Dropdown.getOrCreateInstance($toggle[0]).hide();
                $toggle.trigger("focus");
            });

            $select.on("change.technicalmodule", function () {
                synchronizeDropdown($select);
            });

            synchronizeDropdown($select);
        });
    }

    // =====================================================
    // SYNCHRONIZE CUSTOM DROPDOWNS
    // =====================================================

    function synchronizeDropdown($select) {
        const $wrapper = $select.data("dropdown-wrapper");

        if (!$wrapper) {
            return;
        }

        const type = $select.data("technicalmodule-dropdown");
        const value = String($select.val() || "");
        const text = $select.find("option:selected").text().trim();

        const $display = $wrapper.find(".technicalmodule-dropdown-value");
        const $toggle = $wrapper.find(".technicalmodule-dropdown-toggle");

        $display.empty();

        if (value) {
            $display.append(createBadge(type, text));
        } else {
            $display.text(
                type === "PriorityId"
                    ? "Select priority"
                    : "Select status"
            );
        }

        $wrapper.find(".technicalmodule-dropdown-option").each(function () {
            const $option = $(this);
            const isSelected = $option.attr("data-value") === value;

            $option.toggleClass("active", isSelected);
            $option.attr("aria-current", isSelected ? "true" : "false");
        });

        $toggle.prop("disabled", $select.prop("disabled"));
        $toggle.toggleClass("is-invalid", $select.hasClass("is-invalid"));
    }

    function synchronizeAllDropdowns() {
        $form.find("[data-technicalmodule-dropdown]").each(function () {
            synchronizeDropdown($(this));
        });
    }

    // =====================================================
    // FLOATING ACTION MENU
    // =====================================================

    function closeActionMenu() {
        $menu.prop("hidden", true);

        if ($activeActionButton) {
            $activeActionButton.attr("aria-expanded", "false");
        }

        $activeActionButton = null;
    }

    function openActionMenu($button) {
        const id = $button.attr("data-id");

        if (!id) {
            return;
        }

        if ($activeActionButton &&
            $activeActionButton[0] === $button[0] &&
            !$menu.prop("hidden")) {

            closeActionMenu();
            return;
        }

        closeActionMenu();

        selectedTechModuleId = id;
        $activeActionButton = $button;

        $button.attr("aria-expanded", "true");
        $menu.prop("hidden", false);

        const rect = $button[0].getBoundingClientRect();
        const menuWidth = $menu.outerWidth();
        const menuHeight = $menu.outerHeight();

        let top = rect.bottom + 6;
        let left = rect.right - menuWidth;

        if (top + menuHeight > window.innerHeight - 8) {
            top = rect.top - menuHeight - 6;
        }

        top = Math.max(8, top);
        left = Math.max(8, Math.min(left, window.innerWidth - menuWidth - 8));

        $menu.css({
            top: top,
            left: left
        });
    }

    $page.on("click", ".technicalmodule-action-button", function (event) {
        event.stopPropagation();
        openActionMenu($(this));
    });

    $(document).on("click.technicalmodule", function (event) {
        if (!$(event.target).closest(
            "#technicalModuleMenu, .technicalmodule-action-button"
        ).length) {
            closeActionMenu();
        }
    });

    $(document).on("keydown.technicalmodule", function (event) {
        if (event.key === "Escape" && !$menu.prop("hidden")) {
            const $button = $activeActionButton;

            closeActionMenu();

            if ($button) {
                $button.trigger("focus");
            }
        }
    });

    $(window).on("resize.technicalmodule scroll.technicalmodule", function () {
        closeActionMenu();
    });

    $page.find(".table-responsive").on("scroll", closeActionMenu);

    $table.on("draw.dt responsive-resize.dt", function () {
        closeActionMenu();
    });

    // =====================================================
    // VALIDATION
    // =====================================================

    function clearValidation() {
        $drawerError.addClass("d-none").empty();

        $form.find(".is-invalid, .input-validation-error")
            .removeClass("is-invalid input-validation-error");

        $form.find("[data-valmsg-for]")
            .empty()
            .removeClass("field-validation-error")
            .addClass("field-validation-valid");

        $form.find("[aria-invalid]").removeAttr("aria-invalid");
    }

    function clearFieldValidation($field) {
        const name = $field.attr("name");

        $field.removeClass("is-invalid input-validation-error");
        $field.removeAttr("aria-invalid");

        $form.find("[data-valmsg-for]").filter(function () {
            return $(this).attr("data-valmsg-for") === name;
        }).empty()
            .removeClass("field-validation-error")
            .addClass("field-validation-valid");

        if ($field.is("[data-technicalmodule-dropdown]")) {
            synchronizeDropdown($field);
        }
    }

    function showError(message) {
        $drawerError.text(message).removeClass("d-none");
    }

    function showFieldError(name, message) {
        const $field = $form.find("[name]").filter(function () {
            return $(this).attr("name") === name;
        });

        $field.addClass("is-invalid");
        $field.attr("aria-invalid", "true");

        $form.find("[data-valmsg-for]").filter(function () {
            return $(this).attr("data-valmsg-for") === name;
        }).text(message)
            .removeClass("field-validation-valid")
            .addClass("field-validation-error");

        if ($field.is("[data-technicalmodule-dropdown]")) {
            synchronizeDropdown($field);
        }
    }

    function focusField($field) {
        const $wrapper = $field.data("dropdown-wrapper");

        if ($wrapper) {
            $wrapper.find(".technicalmodule-dropdown-toggle").trigger("focus");
        } else {
            $field.trigger("focus");
        }
    }

    function validateForm() {
        clearValidation();

        const requiredFields = [
            {
                selector: "#technicalModuleTitle",
                message: "Technical Module Title is required."
            },
            {
                selector: "#technicalModuleApplicationId",
                message: "Application is required."
            },
            {
                selector: "#technicalModuleDescription",
                message: "Description is required."
            },
            {
                selector: "#technicalModulePriorityId",
                message: "Priority is required."
            },
            {
                selector: "#technicalModuleStatusId",
                message: "Status is required."
            }
        ];

        let isValid = true;
        let $firstInvalidField = null;

        requiredFields.forEach(function (field) {
            const $input = $(field.selector);
            const value = String($input.val() || "").trim();

            if (!value) {
                showFieldError($input.attr("name"), field.message);

                if (!$firstInvalidField) {
                    $firstInvalidField = $input;
                }

                isValid = false;
            }
        });

        if (!isValid && $firstInvalidField) {
            focusField($firstInvalidField);
        }

        return isValid;
    }

    function displayServerValidation(errors) {
        $.each(errors || {}, function (key, messages) {
            const name = key.startsWith("TechnicalModule.")
                ? key
                : `TechnicalModule.${key}`;

            const message = Array.isArray(messages)
                ? messages.join(" ")
                : String(messages);

            showFieldError(name, message);
        });
    }

    $form.on("input change", "input, select, textarea", function () {
        clearFieldValidation($(this));
    });

    // =====================================================
    // RESET DRAWER FORM
    // =====================================================

    function resetForm() {
        $form[0].reset();
        clearValidation();
        $("#technicalModuleId").val("").prop("disabled", true);
        $("#technicalModuleIdGroup").addClass("d-none");
        $("#technicalModuleAddedBy").val('');
        $("#technicalModuleLastUpdated").val("");
        $("#technicalModuleLastUpdatedGroup").addClass("d-none");
        synchronizeAllDropdowns();
        $drawer.find(".technicalmodule-drawer-body").scrollTop(0);
    }

    // =====================================================
    // DRAWER MODE
    // =====================================================

    function setDrawerMode(mode) {
        drawerMode = mode;

        const create = mode === "create", view = mode === "view";
        $drawer.toggleClass("technicalmodule-view-mode", view);
        $form.find('[name^="TechnicalModule."]').prop("disabled", view);
        $form.find("[data-technicalmodule-dropdown]").each(function () {
            const $wrapper = $(this).data("dropdown-wrapper");
            if (!$wrapper) return;
            const $toggle = $wrapper.find(".technicalmodule-dropdown-toggle");
            bootstrap.Dropdown.getOrCreateInstance($toggle[0]).hide();
            $toggle.prop("disabled", view);
        });
        $("#drawerTitle").text(create ? "Add Technical Module" : view ? "View Technical Module" : "Update Technical Module");
        $("#drawerSubtitle").text(create ? "Register a new technical module." : view ? "View technical module information." : "Update technical module information.");
        $("#drawerIcon").attr("class", create ? "bi bi-plus-lg" : view ? "bi bi-eye" : "bi bi-pencil-square");
        $("#drawerSubmitLabel").text(create ? "Save Technical Module" : "Update Technical Module");
        $saveButton.find("i").attr("class", "bi bi-floppy");
        $saveButton.prop({ hidden: view, disabled: view });
        $("#btnCloseTechnicalModule").text(view ? "Close" : "Cancel");
        $("#technicalModuleIdGroup").toggleClass("d-none", create);
        $("#technicalModuleId").prop("disabled", create || view);
        $("#technicalModuleLastUpdatedGroup").toggleClass("d-none", create);
    }

    // =====================================================
    // CANCEL PENDING DETAILS REQUEST
    // =====================================================

    function cancelDetailsRequest() {
        requestVersion++;

        if (detailsRequest) {
            detailsRequest.abort();
            detailsRequest = null;
        }
    }

    // =====================================================
    // ADD TECHNICAL MODULE
    // =====================================================

    $("#btnAddTechnicalModule").on("click", function () {
        if (isSubmitting) {
            return;
        }

        cancelDetailsRequest();
        closeActionMenu();
        resetForm();

        selectedTechModuleId = null;

        setDrawerMode("create");

        drawer.show();
    });

    // =====================================================
    // DATE FORMATTING
    // =====================================================

    function formatDate(value) {
        if (!value) {
            return "";
        }

        const match = String(value).match(/^\d{4}-\d{2}-\d{2}/);

        return match ? match[0] : "";
    }

    // =====================================================
    // POPULATE UPDATE FORM
    // =====================================================

    function populateForm(data) {
        $("#technicalModuleId").val(data.techModuleId ?? "");
        $("#technicalModuleTitle").val(data.techModule ?? "");
        $("#technicalModuleApplicationId").val(data.applicationId ?? "");
        $("#technicalModuleTechnologyAreaId").val(data.technologyAreaId ?? "");
        $("#technicalModuleDescription").val(data.description ?? "");
        $("#technicalModulePriorityId").val(data.priorityId ?? "");
        $("#technicalModuleStatusId").val(data.statusId ?? "");

        $("#technicalModuleAddedBy").val(data.createdBy ?? "");
        $("#technicalModuleApproveBy").val(data.approveBy ?? "");

        $("#technicalModuleTargetStartDate").val(formatDate(data.targetStartDate));
        $("#technicalModuleActualStart").val(formatDate(data.actualStart));
        $("#technicalModuleTargetCompletion").val(formatDate(data.targetCompletion));
        $("#technicalModuleActualCompletion").val(formatDate(data.actualCompletion));

        $("#technicalModuleNotes").val(data.notes ?? "");
        $("#technicalModuleLastUpdated").val(data.updatedDateTime ?? "");

        synchronizeAllDropdowns();
    }

    // =====================================================
    // UPDATE TECHNICAL MODULE
    // =====================================================

    $("#btnEditTechnicalModule").on("click", function () { openExisting("update"); });
    $("#btnViewTechnicalModule").on("click", function () { openExisting("view"); });

    function openExisting(mode) {
        if (!selectedTechModuleId || isSubmitting) {
            return;
        }

        const id = selectedTechModuleId;

        closeActionMenu();
        cancelDetailsRequest();

        const currentVersion = requestVersion;

        detailsRequest = $.ajax({
            url: $form.attr("data-details-url"),
            type: "GET",
            data: {
                id: id
            },
            dataType: "json",
            cache: false
        })
            .done(function (response) {
                if (currentVersion !== requestVersion) {
                    return;
                }

                if (!response || response.techModuleId == null) {
                    notifyError("Technical Module details are unavailable.");
                    return;
                }

                resetForm();
                setDrawerMode(mode);
                populateForm(response);

                drawer.show();
            })
            .fail(function (xhr, status) {
                if (status === "abort" || currentVersion !== requestVersion) {
                    return;
                }

                notifyError(
                    xhr.responseJSON?.message ||
                    "Failed to retrieve Technical Module details."
                );
            })
            .always(function () {
                if (currentVersion === requestVersion) {
                    detailsRequest = null;
                }
            });
    }

    // =====================================================
    // SUBMISSION STATE
    // =====================================================

    function setSubmitting(submitting) {
        isSubmitting = submitting;

        $saveButton.prop("disabled", submitting);

        $drawer.find("[data-bs-dismiss='offcanvas']")
            .prop("disabled", submitting);

        if (submitting) {
            $("#drawerSubmitLabel").text(
                drawerMode === "create" ? "Saving..." : "Updating..."
            );
        } else {
            $("#drawerSubmitLabel").text(
                drawerMode === "create" ? "Save Technical Module" : "Update Technical Module"
            );
        }
    }

    // =====================================================
    // CREATE / UPDATE SUBMISSION
    // =====================================================

    $form.attr("novalidate", "novalidate");

    $form.on("submit", function (event) {
        event.preventDefault();

        if (drawerMode === "view" || isSubmitting || !validateForm()) {
            return;
        }

        const create = drawerMode === "create";

        const url = create
            ? $form.attr("data-create-url")
            : $form.attr("data-update-url");

        if (!create && !$("#technicalModuleId").val()) {
            showError("Technical Module ID is required.");
            return;
        }

        if (!this.checkValidity()) {
            const $invalid = $form.find(":invalid").first();

            showFieldError(
                $invalid.attr("name"),
                $invalid[0].validationMessage
            );

            focusField($invalid);
            return;
        }

        const formData = new FormData(this);

        if (!formData.has("__RequestVerificationToken")) {
            showError("The security token is missing. Please refresh the page.");
            return;
        }

        setSubmitting(true);

        let succeeded = false;

        $.ajax({
            url: url,
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,
            dataType: "json"
        })
            .done(function (response) {
                if (!response || response.success !== true) {
                    displayServerValidation(response?.errors);

                    showError(
                        response?.message ||
                        "Unable to save the Technical Module."
                    );

                    return;
                }

                succeeded = true;

                // Success notification is displayed through TempData
                // by the existing shared layout after reload.
                window.location.reload();
            })
            .fail(function (xhr) {
                const response = xhr.responseJSON;

                displayServerValidation(response?.errors);

                showError(
                    response?.message ||
                    "An error occurred while saving the Technical Module."
                );
            })
            .always(function () {
                if (!succeeded) {
                    setSubmitting(false);
                }
            });
    });

    // =====================================================
    // DELETE TECHNICAL MODULE
    // =====================================================

    $("#btnDeleteTechnicalModule").on("click", function () {
        if (!selectedTechModuleId || isSubmitting) {
            return;
        }

        const id = selectedTechModuleId;

        closeActionMenu();
        cancelDetailsRequest();

        $("#deleteTechModuleId").val(id);

        deleteModal.show();
    });

    $deleteForm.on("submit", function (event) {
        const id = $("#deleteTechModuleId").val();

        if (!id || $(this).data("submitting")) {
            event.preventDefault();
            return;
        }

        $(this).data("submitting", true);

        $("#btnConfirmDelete")
            .prop("disabled", true)
            .find("span")
            .text("Deleting...");
    });

    $deleteModal.on("hidden.bs.modal", function () {
        $("#deleteTechModuleId").val("");

        $deleteForm.removeData("submitting");

        $("#btnConfirmDelete")
            .prop("disabled", false)
            .find("span")
            .text("Delete");
    });

    // =====================================================
    // DATATABLE RESIZING
    // =====================================================

    function resizeDataTable() {
        if (!dataTable) {
            return;
        }

        dataTable.columns.adjust();

        if (dataTable.responsive &&
            typeof dataTable.responsive.recalc === "function") {

            dataTable.responsive.recalc();
        }
    }

    // =====================================================
    // DRAWER EVENTS
    // =====================================================

    $drawer.on("show.bs.offcanvas", function () {
        closeActionMenu();
    });

    $drawer.on("shown.bs.offcanvas", function () {
        resizeDataTable();

        $(drawerMode === "view" ? "#btnCloseTechnicalModule" : "#technicalModuleTitle").trigger("focus");
    });

    $drawer.on("hide.bs.offcanvas", function (event) {
        if (isSubmitting) {
            event.preventDefault();
            return;
        }

        cancelDetailsRequest();
    });

    $drawer.on("hidden.bs.offcanvas", function () {
        resetForm();

        selectedTechModuleId = null;

        resizeDataTable();
    });

    // =====================================================
    // NOTIFICATIONS
    // =====================================================

    function notifyError(message) {
        if (typeof toastr !== "undefined") {
            toastr.error(message);
        } else {
            window.alert(message);
        }
    }

    // =====================================================
    // INITIALIZATION
    // =====================================================

    initializeCustomDropdowns();

    synchronizeAllDropdowns();

});
