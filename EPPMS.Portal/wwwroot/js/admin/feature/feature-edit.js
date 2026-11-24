const FeatureEdit = {

    selectors: {
        form: "#featureForm",
        updateButton: "#btnUpdateFeature"
    },

    initialize: function () {

        this.registerEvents();

    },

    registerEvents: function () {
        const self = this;
        self.toggleApproveBy($("#ApprovalStatus").val());
        $(this.selectors.updateButton).on("click", function () {
            self.onUpdateClicked();
        });

        $("#ApprovalStatus").on("change", function () {
            const approvalstatusid = $(this).val();
            self.toggleApproveBy(approvalstatusid);
        });
    },

    onUpdateClicked: function () {
        $(this.selectors.form).submit();
    },

    toggleApproveBy: function (approvalstatusid) {
        if (approvalstatusid == 3) {
            $("#approvebycontainer").hide();
        } else {
            $("#approvebycontainer").show();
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
    FeatureEdit.initialize();
});