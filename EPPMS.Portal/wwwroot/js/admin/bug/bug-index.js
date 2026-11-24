const BugIndex = {

    selectors: {
        deleteButton: ".btn-delete",
        confirmDeleteButton: "#btnConfirmDelete",
        deleteForm: "#deleteForm",
        deleteBugId: "#deleteBugId",
        bugTable: '.bug-table'
    },

    selectedBugId: null,

    initialize: function () {
        this.initializeDataTable();
        this.registerEvents();
    },

    initializeDataTable: function () {

        $(this.selectors.bugTable).DataTable({
            pageLength: 10,
            lengthChange: true,
            lengthMenu: [10, 20, 30, 50, 100],
            ordering: true,
            searching: true,
            info: false,
            responsive: true
        });
    },

    registerEvents: function () {
        const self = this;
        $(document).on("click", this.selectors.deleteButton, function () {
            const bugId = $(this).data("id");
            self.onDeleteClicked(bugId);
        });
        $(document).on("click", this.selectors.confirmDeleteButton, function () {
            self.onConfirmDeleteClicked();
        });
    },

    onDeleteClicked: function (BugId) {
        this.selectedBugId = BugId;
        $(this.selectors.deleteBugId).val(BugId);
        $("#deleteBugModal").modal("show");
    },

    onConfirmDeleteClicked: function () {

        $(this.selectors.deleteForm)
            .trigger("submit");
    }
};

$(document).on('shown.bs.dropdown', '.dropdown', function () {
    const $menu = $(this).find('.dropdown-menu');

    $('body').append($menu.detach());

    const buttonOffset = $(this).offset();

    $menu.css({
        position: 'absolute',
        top: buttonOffset.top + 40,
        left: buttonOffset.left,
        zIndex: 999999
    });
});

$(function () {

    toastr.options = {
        closeButton: true,
        progressBar: true,
        newestOnTop: true,
        positionClass: "toast-top-right",
        preventDuplicates: true,
        timeOut: 3000
    };

    BugIndex.initialize();

});