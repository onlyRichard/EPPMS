const TaskEdit = {

    selectors: {

        form: "#taskForm",

        updateButton: "#btn-update-details-task",

        relationshipRadios: "input[name='WorkItemType']",

        featureContainer: "#featureLookupContainer",
        technicalModuleContainer: "#technicalModuleLookupContainer",
        bugContainer: "#bugLookupContainer",

        featureSelect: "#Task_FeatureId",
        technicalModuleSelect: "#Task_TechModuleId",
        bugSelect: "#Task_BugId"

    },

    initialize: function () {

        this.initializeValidation();
        this.initializeRelationship();
        this.lockRelationship();
        this.registerEvents();

    },

    initializeValidation: function () {

        $.validator.unobtrusive.parse(
            this.selectors.form);

    },

    registerEvents: function () {

        const self = this;

        $(this.selectors.updateButton)
            .on("click", function () {

                self.onUpdateClicked();

            });

    },

    initializeRelationship: function () {

        this.hideAllLookups();

        const featureId =
            $(this.selectors.featureSelect).val();

        const technicalModuleId =
            $(this.selectors.technicalModuleSelect).val();

        const bugId =
            $(this.selectors.bugSelect).val();

        if (featureId) {

            $(this.selectors.featureContainer).show();

            return;

        }

        if (technicalModuleId) {

            $(this.selectors.technicalModuleContainer).show();

            return;

        }

        if (bugId) {

            $(this.selectors.bugContainer).show();

        }

    },

    lockRelationship: function () {

        $(this.selectors.relationshipRadios)
            .prop("disabled", true);

    },

    hideAllLookups: function () {

        $(this.selectors.featureContainer).hide();
        $(this.selectors.technicalModuleContainer).hide();
        $(this.selectors.bugContainer).hide();

    },

    onUpdateClicked: function () {

        const form = $(this.selectors.form);

        if (!form.valid()) {

            toastr.warning(
                "Please complete all required fields.");

            return;

        }

        this.disableUpdateButton();

        form.trigger("submit");

    },

    disableUpdateButton: function () {

        $(this.selectors.updateButton)
            .prop("disabled", true)
            .html(
                '<i class="spinner-border spinner-border-sm me-2"></i>Updating...');

    },

    enableUpdateButton: function () {

        $(this.selectors.updateButton)
            .prop("disabled", false)
            .html(
                '<i class="bi bi-floppy"></i> Update Task');

    }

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

    TaskEdit.initialize();

});