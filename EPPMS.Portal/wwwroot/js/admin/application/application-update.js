const ApplicationEdit = {

    selectors: {
        form: "#applicationForm",
        updateButton: "#btnUpdateApplication",
        purpose: "#Application_Purpose",
        technicalDetails: "#Application_TechDetails",
        purposeCounter: "#purposeCounter",
        technicalCounter: "#technicalCounter"
    },

    initialize: function () {

        this.registerEvents();

        this.initializeCounters();

    },

    registerEvents: function () {

        const self = this;

        $(this.selectors.updateButton)
            .on("click", function () {

                self.onUpdateClicked();

            });

        $(this.selectors.purpose)
            .on("input", function () {

                self.updatePurposeCounter();

            });

        $(this.selectors.technicalDetails)
            .on("input", function () {

                self.updateTechnicalCounter();

            });

    },

    initializeCounters: function () {

        this.updatePurposeCounter();

        this.updateTechnicalCounter();

    },

    updatePurposeCounter: function () {

        const currentLength =
            $(this.selectors.purpose).val().length;

        $(this.selectors.purposeCounter)
            .text(`${currentLength} / 500`);

    },

    updateTechnicalCounter: function () {

        const currentLength =
            $(this.selectors.technicalDetails).val().length;

        $(this.selectors.technicalCounter)
            .text(`${currentLength} / 1000`);

    },

    onUpdateClicked: function () {

        $(this.selectors.form)
            .submit();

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
    ApplicationEdit.initialize();
});