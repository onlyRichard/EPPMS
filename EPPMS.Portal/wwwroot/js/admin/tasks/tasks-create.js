const TaskCreate = {
    selectors: {
        form: "#taskForm",
        saveButton: "#btnSaveTask",
        relationshipRadios: "input[name='LinkType']",
        featureContainer: "#featureLookupContainer",
        technicalModuleContainer: "#technicalModuleLookupContainer",
        bugContainer: "#bugLookupContainer",
        featureSelect: "#Task_FeatureId",
        technicalModuleSelect: "#Task_TechModuleId",
        bugSelect: "#Task_BugId",
        applicationSelect: "#Task_AppId"
    },

    initialize: function () {
        this.initializeValidation();
        this.initializeRelationship();
        this.registerEvents();
    },

    validateApplicationSelection: function () {
        const applicationId = $(this.selectors.applicationSelect).val();
        if (!applicationId) {
            toastr.error("Please select an Application first.");
            $(this.selectors.relationshipRadios).prop("checked", false);
            this.hideAllLookups();
            return false;
        }
        return true;
    },

    initializeValidation: function () {
        $.validator.unobtrusive.parse(this.selectors.form);
    },

    registerEvents: function () {
        const self = this;
        $(this.selectors.saveButton).on("click", function () {
            self.onSaveClicked();
        });
        // Handle keyboard navigation (Tab + Space/Arrow keys)
        $(this.selectors.relationshipRadios).on("change", function () {
            self.onRelationshipChanged(this.value);
        });
        $(this.selectors.applicationSelect).on("change", function () {
            self.onApplicationChanged();
        });
    },

    initializeRelationship: function () {
        this.hideAllLookups();
        const selectedRelationship = $(this.selectors.relationshipRadios + ":checked");
        if (selectedRelationship.length > 0) {
            this.onRelationshipChanged(selectedRelationship.val());
        }
    },

    onRelationshipChanged: function (relationship) {
        if (!this.validateApplicationSelection()) {
            return;
        }

        this.hideAllLookups();
        switch (relationship) {
            case "Feature":
                $(this.selectors.featureContainer).show();
                this.loadFeaturesByApplication();
                break;
            case "TechnicalModule":
                $(this.selectors.technicalModuleContainer).show();
                this.loadTechnicalModulesByApplication();
                break;
        }
    },

    loadFeaturesByApplication: function () {
        const applicationId = $(this.selectors.applicationSelect).val();
        const $dropdown = $(this.selectors.featureSelect);
        $dropdown.empty();
        $dropdown.append('<option value="">Select Feature</option>');
        $.ajax({
            url: '?handler=Features',
            type: 'GET',
            data: { appId: applicationId },
            success: function (response) {
                $.each(response, function (index, item) {
                    $dropdown.append(`<option value="${item.id}">${item.name}</option>`);
                });
            },
            error: function () {
                toastr.error('Unable to load Features.');
            }
        });

    },

    loadTechnicalModulesByApplication: function () {
        const applicationId = $(this.selectors.applicationSelect).val();
        const $dropdown = $(this.selectors.technicalModuleSelect);
        $dropdown.empty();
        $dropdown.append('<option value="">Select Technical Module</option>');
        $.ajax({
            url: '?handler=TechnicalModules',
            type: 'GET',
            data: { appId: applicationId },
            success: function (response) {
                $.each(response, function (index, item) {
                    $dropdown.append(`<option value="${item.id}"> ${item.name}</option>`);
                });
            },
            error: function () {
                toastr.error('Unable to load Technical Modules.');
            }
        });

    },
    hideAllLookups: function () {
        $(this.selectors.featureContainer).hide();
        $(this.selectors.technicalModuleContainer).hide();
        $(this.selectors.bugContainer).hide();
        $(this.selectors.featureSelect).val("");
        $(this.selectors.technicalModuleSelect).val("");
        $(this.selectors.bugSelect).val("");
    },
    onSaveClicked: function () {
        const form = $(this.selectors.form);
        if (!form.valid()) {
            toastr.warning("Please complete all required fields.");
            return;
        }
        this.disableSaveButton();
        form.trigger("submit");
    },
    disableSaveButton: function () {
        $(this.selectors.saveButton).prop("disabled", true).html('<i class="spinner-border spinner-border-sm me-2"></i>Saving...');
    },
    enableSaveButton: function () {
        $(this.selectors.saveButton).prop("disabled", false).html('<i class="bi bi-floppy"></i> Save Task');
    },
    onApplicationChanged: function () {
        $(this.selectors.relationshipRadios).prop("checked", false);
        this.hideAllLookups();
        $(this.selectors.featureSelect).empty().append('<option value="">Select Feature</option>');
        $(this.selectors.technicalModuleSelect).empty().append('<option value="">Select Technical Module</option>');
    },
};

$(function () {
    toastr.options = {
        closeButton: true,
        progressBar: true,
        newestOnTop: true,
        positionClass: "toast-top-right",
        preventDuplicates: true,
        timeOut: 3000
    };
    TaskCreate.initialize();
});

