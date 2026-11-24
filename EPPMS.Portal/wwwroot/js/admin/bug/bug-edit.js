const BugEdit = {

    selectors: {
        form: "#bugForm",
        updateButton: "#btnUpdateBug",

        bugTitle: "#Bug_BugTitle",
        description: "#Bug_Description",
        userBusinessImpact: "#Bug_UserBusinessImpact",
        rootCause: "#Bug_RootCause",
        reproductionSteps: "#Bug_ReproductionSteps",
        commentsUpdates: "#Bug_CommentsUpdates",

        startDate: "#Bug_StartDate",
        endDate: "#Bug_EndDate",
        actualEffortHours: "#Bug_ActualEffort",

        status: "#bug_statusid",
        releaseDate: "#Bug_ReleaseDate"
    },

    initialize: function () {
        this.registerEvents();
        this.calculateActualEffortHours();
        this.initializeCounters();
        this.toggleReleaseDateRequired();
    },

    registerEvents: function () {

        const self = this;
        self.toggleBugLifecycle($("#bug_statusid").val());
        $(this.selectors.updateButton).on("click", function () {
            self.onUpdateClicked();
        });

        $(this.selectors.bugTitle).on("input", function () {
            self.updateCounter(self.selectors.bugTitle, 0, 250);
        });

        $(this.selectors.description).on("input", function () {
            self.updateCounter(self.selectors.description, 1, 4000);
        });

        $(this.selectors.userBusinessImpact).on("input", function () {
            self.updateCounter(self.selectors.userBusinessImpact, 2, 1000);
        });

        $(this.selectors.rootCause).on("input", function () {
            self.updateCounter(self.selectors.rootCause, 3, 1000);
        });

        $(this.selectors.reproductionSteps).on("input", function () {
            self.updateCounter(self.selectors.reproductionSteps, 4, 2000);
        });

        $(this.selectors.commentsUpdates).on("input", function () {
            self.updateCounter(self.selectors.commentsUpdates, 5, 4000);
        });
        $(this.selectors.status).on("change", function () {
            const statusId = $(this).val();
            self.toggleBugLifecycle(statusId);
            self.toggleReleaseDateRequired();

        });
        $(this.selectors.startDate).on("change", function () {
            self.calculateActualEffortHours();
        });

        $(this.selectors.endDate).on("change", function () {
            self.calculateActualEffortHours();
        });

    },
    toggleReleaseDateRequired: function () {

        const statusName = $(this.selectors.status)
            .find("option:selected")
            .text()
            .trim();

        const isCompleted =
            statusName.toLowerCase() === "completed";

        $(this.selectors.releaseDate)
            .prop("required", isCompleted);
    },
    initializeCounters: function () {

        this.updateCounter(
            this.selectors.bugTitle,
            0,
            250);

        this.updateCounter(
            this.selectors.description,
            1,
            4000);

        this.updateCounter(
            this.selectors.userBusinessImpact,
            2,
            1000);

        this.updateCounter(
            this.selectors.rootCause,
            3,
            1000);

        this.updateCounter(
            this.selectors.reproductionSteps,
            4,
            2000);

        this.updateCounter(
            this.selectors.commentsUpdates,
            5,
            4000);

    },

    updateCounter: function (selector, counterIndex, maxLength) {

        const currentLength =
            $(selector)
                .val()
                .length;

        $(".char-count")
            .eq(counterIndex)
            .text(currentLength);

    },

    onUpdateClicked: function () {
        const statusName = $(this.selectors.status).find("option:selected").text().trim();
        const releaseDateValue = $(this.selectors.releaseDate).val();
        const isCompleted = statusName.toLowerCase() === "completed";
        if (isCompleted && !releaseDateValue) {
            toastr.warning(
                "Release Date is required when Status is Completed."
            );
            $(this.selectors.releaseDate).focus();
            return;
        }
        $(this.selectors.form).submit();
    },

    toggleBugLifecycle: function (statusid) {
        if (statusid == 1) {
            $("#bug_lifecycle").hide();
        } else {
            $("#bug_lifecycle").show();
        }
    },
    calculateActualEffortHours: function () {

        const startDateValue = $(this.selectors.startDate).val();
        const endDateValue = $(this.selectors.endDate).val();
        const actualEffortHours = $(this.selectors.actualEffortHours);

        if (!startDateValue || !endDateValue) {
            actualEffortHours.val("");
            return;
        }

        const startDate = new Date(startDateValue + "T00:00:00");
        const endDate = new Date(endDateValue + "T00:00:00");

        if (endDate < startDate) {
            actualEffortHours.val("");
            toastr.warning("End Date cannot be earlier than Start Date.");
            return;
        }

        const differenceMilliseconds =
            endDate.getTime() - startDate.getTime();

        const differenceDays =
            Math.floor(differenceMilliseconds / (1000 * 60 * 60 * 24)) + 1;

        const actualEffort = differenceDays * 8;

        actualEffortHours.val(actualEffort.toFixed(2));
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
    BugEdit.initialize();

});