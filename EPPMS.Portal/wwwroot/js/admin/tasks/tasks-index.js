const TaskIndex = {

    selectors: {

        board: ".task-board",
        taskList: ".task-list",
        boardTab: "#boardTab",
        taskListTab: "#taskListTab",
        boardFooter: ".task-board-footer",
        search: "#taskSearch",
        taskCards: ".task-card",
        columnBodies: ".task-column-body",
        filterButton: ".task-filter-button",
        moreActionsButton: ".task-more-actions-button",
        deleteButton: ".btn-delete",
        confirmDeleteButton: "#btnConfirmDelete",
        deleteForm: "#deleteForm",
        deleteTaskId: "#deleteTaskId",
        taskTable: ".task-table",
    },

    initialize: function () {
        this.initializeView();
        this.registerEvents();
        this.initializeDragAndDrop();
        this.initializeDataTable();
    },

    initializeDataTable: function () {

        $(this.selectors.taskTable).DataTable({
            pageLength: 10,
            lengthChange: true,
            ordering: true,
            searching: true,
            info: false,
            lengthMenu: [10, 20, 30, 50, 100],
            responsive: true
        });
    },

    initializeView: function () {
        $(this.selectors.board).removeClass("d-none").show();
        $(this.selectors.taskList).addClass("d-none").hide();
        $(this.selectors.boardFooter).show();
    },
    showBoardView: function () {
        $(this.selectors.board).removeClass("d-none").show();
        $(this.selectors.taskList).addClass("d-none").hide();
        $(this.selectors.boardFooter).show();
        $(this.selectors.taskListTab).removeClass("active");
        $(this.selectors.boardTab).addClass("active");
    },
    showTaskListView: function () {
        $(this.selectors.board).addClass("d-none").hide();
        $(this.selectors.taskList).removeClass("d-none").show();
        $(this.selectors.boardFooter).hide();
        $(this.selectors.boardTab).removeClass("active");
        $(this.selectors.taskListTab).addClass("active");
    },

    registerEvents: function () {
        const self = this;
        $(this.selectors.boardTab).on("click", function (e) { e.preventDefault(); self.showBoardView(); });
        $(this.selectors.taskListTab).on("click", function (e) {
            e.preventDefault();
            self.showTaskListView();
        });
        $(this.selectors.search).on("keyup", function () {
            self.searchTasks($(this).val());
        });
        $(this.selectors.filterButton).on("click", function () {
            self.openFilters();
        });

        $(this.selectors.moreActionsButton).on("click", function () {
            self.openMoreActions();
        });

        $(this.selectors.deleteButton).on("click", function () {
            const taskid = $(this).data("id");
            self.onDeleteClicked(taskid);
        });

        $(this.selectors.confirmDeleteButton).on("click", function () {
            self.onConfirmDeleteClicked();
        });
    },

    initializeDragAndDrop: function () {

        const self = this;
        document.querySelectorAll(
            this.selectors.taskCards)
            .forEach(function (card) {

                card.addEventListener(
                    "dragstart",
                    function (e) {

                        self.onDragStart(e);

                    });

                card.addEventListener(
                    "dragend",
                    function (e) {

                        self.onDragEnd(e);

                    });

            });

        document.querySelectorAll(
            this.selectors.columnBodies)
            .forEach(function (column) {

                column.addEventListener(
                    "dragover",
                    function (e) {

                        self.onDragOver(e);

                    });

                column.addEventListener(
                    "dragleave",
                    function (e) {

                        self.onDragLeave(e);

                    });

                column.addEventListener(
                    "drop",
                    function (e) {

                        self.onDrop(e);

                    });

            });

    },

    searchTasks: function (searchText) {

        searchText =
            searchText.toLowerCase();

        $(this.selectors.taskCards)
            .each(function () {

                const card =
                    $(this);

                const value =
                    card.text().toLowerCase();

                card.toggle(
                    value.indexOf(searchText) > -1);

            });

    },

    onDragStart: function (e) {

        e.dataTransfer.setData(
            "taskId",
            e.target.dataset.taskId);

        e.target.classList.add(
            "dragging");

    },

    onDragEnd: function (e) {

        e.target.classList.remove(
            "dragging");

        document
            .querySelectorAll(
                this.selectors.columnBodies)
            .forEach(function (column) {

                column.classList.remove(
                    "drag-over");

            });

    },

    onDragOver: function (e) {

        e.preventDefault();

        e.currentTarget.classList.add(
            "drag-over");

    },

    onDragLeave: function (e) {

        e.currentTarget.classList.remove(
            "drag-over");

    },

    onDrop: function (e) {

        e.preventDefault();

        const taskId =
            e.dataTransfer.getData(
                "taskId");

        const status =
            e.currentTarget.dataset.status;

        const card =
            document.querySelector(
                `[data-task-id="${taskId}"]`);

        if (!card) {

            return;

        }

        e.currentTarget.appendChild(
            card);

        e.currentTarget.classList.remove(
            "drag-over");

        this.updateTaskStatus(
            taskId,
            status);

    },

    getStatusId: function (status) {
        switch (status) {
            case "Not Started":
                return 1;
            case "In Progress":
                return 2;
            case "Completed":
                return 5;
            default:
                return 1;

        }

    },

    updateTaskStatus: function (taskId, status) {
        const statusId = this.getStatusId(status);
        $("#TaskId").val(taskId);
        $("#StatusId").val(statusId);
        $("#updateTaskStatusForm").trigger("submit");
    },

    openFilters: function () {
        toastr.info("Filter panel will be available soon.");
    },

    openMoreActions: function () {
        toastr.info("More actions will be available soon.");
    },

    onConfirmDeleteClicked: function () {
        $(this.selectors.deleteForm).trigger("submit");
    },

    onDeleteClicked: function (taskid) {
        this.selectedTechModuleId = taskid;
        $(this.selectors.deleteTaskId).val(taskid);
        $("#deleteTaskModal").modal("show");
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

    TaskIndex.initialize();

});