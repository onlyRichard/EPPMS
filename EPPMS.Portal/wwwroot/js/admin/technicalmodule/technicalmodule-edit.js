const TechnicalModuleEdit = {

    selectors: {
        form: "#applicationForm",
        updateButton: "#btnUpdateTechnicalModule",

        description: "#Description",
        reason: "#Reason",
        latestUpdate: "#LatestUpdate",
        notes: "#Notes",

        descriptionCounter: "#descriptionCounter",
        reasonCounter: "#reasonCounter",
        latestUpdateCounter: "#latestUpdateCounter",
        notesCounter: "#notesCounter"
    },

    initialize: function () {
        this.registerEvents();
        this.initializeCounters();
    },

    registerEvents: function () {
        const self = this;
        self.toggleApyyLifecycle($("#tech-approvalstatus").val());
        $(this.selectors.updateButton).on("click", function () {
            self.onUpdateClicked();
        });

        $(this.selectors.description).on("input", function () {
            self.updateDescriptionCounter();
        });

        $(this.selectors.reason).on("input", function () {
            self.updateReasonCounter();
        });

        $(this.selectors.latestUpdate).on("input", function () {
            self.updateLatestUpdateCounter();
        });

        $(this.selectors.notes).on("input", function () {
            self.updateNotesCounter();
        });
        $("#tech-approvalstatus").on("change", function () {
            const approvalstatus = $(this).val();
            self.toggleApyyLifecycle(approvalstatus);
        });
    },

    initializeCounters: function () {

        this.updateDescriptionCounter();

        this.updateReasonCounter();

        this.updateLatestUpdateCounter();

        this.updateNotesCounter();

    },

    updateDescriptionCounter: function () {

        const currentLength =
            $(this.selectors.description)
                .val()
                .length;

        $(this.selectors.descriptionCounter)
            .text(`${currentLength} / 4000`);

    },

    updateReasonCounter: function () {

        const currentLength =
            $(this.selectors.reason)
                .val()
                .length;

        $(this.selectors.reasonCounter)
            .text(`${currentLength} / 1000`);

    },

    updateLatestUpdateCounter: function () {

        const currentLength =
            $(this.selectors.latestUpdate)
                .val()
                .length;

        $(this.selectors.latestUpdateCounter)
            .text(`${currentLength} / 1000`);

    },

    updateNotesCounter: function () {

        const currentLength =
            $(this.selectors.notes)
                .val()
                .length;

        $(this.selectors.notesCounter)
            .text(`${currentLength} / 1000`);

    },

    onUpdateClicked: function () {
        $(this.selectors.form).submit();
    },

    toggleApyyLifecycle: function (approvalstatus) {
        if (approvalstatus == 3) {
            $("#tech-approvebycontainer").hide();
        } else {
            $("#tech-approvebycontainer").show();
        }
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
    TechnicalModuleEdit.initialize();

});