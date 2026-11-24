const TechnicalModuleIndex = {

    selectors: {
        deleteButton: ".btn-delete",
        confirmDeleteButton: "#btnConfirmDelete",
        deleteForm: "#deleteForm",
        deleteTechModuleId: "#deleteTechModuleId",
        techModuleTbl: '.technicalmodule-table'
    },

    selectedTechModuleId: null,

    initialize: function () {
        this.registerEvents();
        this.initializeDataTable();
    },

    initializeDataTable: function () {

        $(this.selectors.techModuleTbl).DataTable({
            pageLength: 10,
            lengthChange: true,
            ordering: true,
            searching: true,
            info: false,
            lengthMenu: [10, 20, 30, 50, 100],
            responsive: true
        });
    },

    registerEvents: function () {
        const self = this;
        $(document).on("click", this.selectors.deleteButton, function () {
            const techmoduleid = $(this).data("id");
            self.onDeleteClicked(techmoduleid);
        });
        $(document).on("click", this.selectors.confirmDeleteButton, function () {
            self.onConfirmDeleteClicked();
        });
    },

    onDeleteClicked: function (techmoduleId) {
        this.selectedTechModuleId = techmoduleId;
        $(this.selectors.deleteTechModuleId).val(techmoduleId);
        $("#deleteTechModuleModal").modal("show");
    },

    onConfirmDeleteClicked: function () {
        $(this.selectors.deleteForm).trigger("submit");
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

    TechnicalModuleIndex.initialize();

});