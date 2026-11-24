const Dashboard = {

    selectors: {
        applications: "#totalApplications",
        featuresEpics: "#totalFeaturesEpics",
        technicalModules: "#totalTechnicalModules",
        tasks: "#totalTasks",
        bugsEnhancements: "#totalBugsEnhancements",

        totalTrackedItems: "#totalTrackedItems",
        totalTrackedApplications: "#totalTrackedApplications",

        projectTableBody: "#projectBreakdownBody",
        projectSearch: "#projectSearch",

        totalFeatures: "#totalFeatures",
        totalModules: "#totalModules",
        totalTasksCount: "#totalTasksCount",
        totalBugs: "#totalBugs",
        totalWorkItems: "#totalWorkItems",
        projectFilter: "#dashboardProjectFilter",
        workstreamFilter: "#dashboardWorkstreamFilter",
        statusFilter: "#dashboardStatusFilter",
        environmentFilter: "#dashboardEnvironmentFilter",
        timeFilter: "#dashboardTimeFilter",
        resetFilters: "#dashboardResetFilters",
    },

    data: null,
    filteredData: null,

    filters: {
        projectId: "",
        workstream: "",
        status: "",
        environment: "",
        time: ""
    },
    charts: {
        overallStatusDistribution: null
    },

    colors: {
        completed: "#009B65",
        inProgress: "#FF6B21",
        pipeline: "#0089D6",
        uat: "#8B22AE",
        cancelled: "#8C8C92"
    },

    initialize: function () {
        this.registerEvents();
        this.loadDashboard();
    },

    registerEvents: function () {
        const self = this;

        $(this.selectors.projectSearch)
            .on("input", function () {
                self.filterProjectTable($(this).val());
            });

        $("#viewAllExecutiveAttention")
            .on("click", function () {
                const element =
                    document.getElementById(
                        "executiveAttentionOffcanvas"
                    );

                if (!element ||
                    typeof bootstrap === "undefined") {
                    return;
                }

                bootstrap.Offcanvas
                    .getOrCreateInstance(element)
                    .show();
            });

        $("#dashboardExportButton")
            .on("click", function () {
                self.exportProjects();
            });
        $(this.selectors.projectFilter)
            .on("change", function () {

                self.filters.projectId =
                    String($(this).val() || "");

                self.applyFilters();
                self.updateFilterStyles();
            });


        $(this.selectors.workstreamFilter)
            .on("change", function () {

                self.filters.workstream =
                    String($(this).val() || "");

                self.applyFilters();
                self.updateFilterStyles();
            });


        $(this.selectors.statusFilter)
            .on("change", function () {

                self.filters.status =
                    String($(this).val() || "");

                self.applyFilters();
                self.updateFilterStyles();
            });


        $(this.selectors.environmentFilter)
            .on("change", function () {

                self.filters.environment =
                    String($(this).val() || "");

                self.applyFilters();
                self.updateFilterStyles();
            });


        $(this.selectors.timeFilter)
            .on("change", function () {

                self.filters.time =
                    String($(this).val() || "");

                self.applyFilters();
                self.updateFilterStyles();
            });


        $(this.selectors.resetFilters)
            .on("click", function () {

                self.resetFilters();

            });

    },

    loadDashboard: function () {
        const self = this;

        $.ajax({
            url: window.location.pathname + "?handler=DashboardData",
            type: "GET",
            dataType: "json",
            cache: false,

            success: function (response) {
                self.data = response;
                self.render();
            },

            error: function (xhr, status, error) {
                console.error(
                    "Dashboard request failed:",
                    xhr.status,
                    status,
                    error,
                    xhr.responseText
                );

                toastr.error(
                    "Unable to load dashboard data."
                );
            }
        });
    },

    render: function () {
        if (!this.data) {
            return;
        }

        this.renderKpis();
        this.renderOverallStatus();
        this.renderWorkstreams();
        this.renderExecutiveAttention();
        this.renderProjects();
        this.renderDashboardFilters();
    },

    /* =========================================================
       KPI CARDS
       ========================================================= */

    renderKpis: function () {
        const data = this.data;
        const total = data.totalWorkItems || 0;

        $(this.selectors.applications)
            .text(data.totalApplications || 0);

        $(this.selectors.featuresEpics)
            .text(data.totalFeaturesEpics || 0);

        $(this.selectors.technicalModules)
            .text(data.totalTechnicalModules || 0);

        $(this.selectors.tasks)
            .text(data.totalTasks || 0);

        $(this.selectors.bugsEnhancements)
            .text(data.totalBugsEnhancements || 0);

        $(this.selectors.totalTrackedItems)
            .text(total);

        $(this.selectors.totalTrackedApplications)
            .text(data.totalApplications || 0);

        $("#featuresPortfolioPercentage").text(
            this.getPercentage(
                data.totalFeaturesEpics,
                total
            ) + "% of portfolio"
        );

        $("#modulesPortfolioPercentage").text(
            this.getPercentage(
                data.totalTechnicalModules,
                total
            ) + "% of portfolio"
        );

        $("#tasksPortfolioPercentage").text(
            this.getPercentage(
                data.totalTasks,
                total
            ) + "% of portfolio"
        );

        $("#bugsPortfolioPercentage").text(
            this.getPercentage(
                data.totalBugsEnhancements,
                total
            ) + "% of portfolio"
        );
    },

    /* =========================================================
       OVERALL STATUS
       ========================================================= */

    renderOverallStatus: function () {
        const status = this.data.overallStatus || {};

        const completed = status.completed || 0;
        const inProgress = status.inProgress || 0;
        const pipeline = status.pipeline || 0;
        const uat = status.uat || 0;
        const cancelled = status.cancelled || 0;

        const total =
            completed +
            inProgress +
            pipeline +
            uat +
            cancelled;

        $("#statusTotalItems").text(total);
        $("#statusCompleted").text(completed);
        $("#statusInProgress").text(inProgress);
        $("#statusPipeline").text(pipeline);
        $("#statusUat").text(uat);
        $("#statusCancelled").text(cancelled);
        $("#statusCompletedPercentage").text("(" + this.getPercentage(completed, total) + "%)");
        $("#statusInProgressPercentage").text("(" + this.getPercentage(inProgress, total) + "%)");
        $("#statusPipelinePercentage").text("(" + this.getPercentage(pipeline, total) + "%)");
        $("#statusUatPercentage").text("(" + this.getPercentage(uat, total) + "%)");
        $("#statusCancelledPercentage").text("(" + this.getPercentage(cancelled, total) + "%)");
        this.renderStatusChart({ completed: completed, inProgress: inProgress, pipeline: pipeline, uat: uat, cancelled: cancelled });
    },
    renderDashboardFilters: function () {
        const projects = this.data.projects || [];
        const projectFilter = $(this.selectors.projectFilter);
        const selectedProject = String(projectFilter.val() || this.filters.projectId || "");
        projectFilter.empty();
        projectFilter.append($("<option>", { value: "", text: "All Projects" }));
        projects.forEach(function (project) {
            projectFilter.append($("<option>", {
                value: project.id, text: project.name
            }));
        });
        projectFilter.val(selectedProject);
        this.updateFilterStyles();
    },
    applyFilters: function () {

        if (!this.data) {
            return;
        }
        let projects = [...(this.data.projectBreakdown || [])];
        if (this.filters.projectId) {
            projects = projects.filter(project => {
                return String(project.projectId) === String(this.filters.projectId);
            });
        }
        const filtered = this.buildFilteredDashboard(projects);
        this.applyWorkstreamFilter(filtered);
        this.applyStatusFilter(filtered);
        this.filteredData = filtered;
        this.renderFilteredDashboard(filtered);
    },
    buildFilteredDashboard: function (projects) {
        const result = {
            totalApplications: projects.length,
            totalFeaturesEpics: 0,
            totalTechnicalModules: 0,
            totalTasks: 0,
            totalBugsEnhancements: 0,
            totalWorkItems: 0,
            overallStatus: {
                pipeline: 0,
                inProgress: 0,
                completed: 0,
                cancelled: 0,
                uat: 0
            },
            totals: {
                featuresEpics: {
                    pipeline: 0,
                    inProgress: 0,
                    completed: 0,
                    cancelled: 0,
                    total: 0
                },
                technicalModules: {
                    pipeline: 0,
                    inProgress: 0,
                    completed: 0,
                    cancelled: 0,
                    total: 0
                },
                tasks: {
                    pipeline: 0,
                    inProgress: 0,
                    completed: 0,
                    cancelled: 0,
                    total: 0
                },
                bugsEnhancements: {
                    pipeline: 0,
                    inProgress: 0,
                    completed: 0,
                    cancelled: 0,
                    uat: 0,
                    total: 0
                }
            },
            projectBreakdown: projects
        };


        projects.forEach(project => {
            this.accumulateWorkstream(result.totals.featuresEpics, project.featuresEpics);
            this.accumulateWorkstream(result.totals.technicalModules, project.technicalModules);
            this.accumulateWorkstream(result.totals.tasks, project.tasks);

            this.accumulateWorkstream(
                result.totals.bugsEnhancements,
                project.bugsEnhancements,
                true
            );

        });


        result.totalFeaturesEpics = result.totals.featuresEpics.total;
        result.totalTechnicalModules = result.totals.technicalModules.total;
        result.totalTasks = result.totals.tasks.total;
        result.totalBugsEnhancements = result.totals.bugsEnhancements.total;


        result.totalWorkItems =
            result.totalFeaturesEpics +
            result.totalTechnicalModules +
            result.totalTasks +
            result.totalBugsEnhancements;


        const workstreams = [
            result.totals.featuresEpics,
            result.totals.technicalModules,
            result.totals.tasks,
            result.totals.bugsEnhancements
        ];


        workstreams.forEach(workstream => {

            result.overallStatus.pipeline +=
                workstream.pipeline || 0;

            result.overallStatus.inProgress +=
                workstream.inProgress || 0;

            result.overallStatus.completed +=
                workstream.completed || 0;

            result.overallStatus.cancelled +=
                workstream.cancelled || 0;

            result.overallStatus.uat +=
                workstream.uat || 0;

        });


        return result;
    },
    accumulateWorkstream: function (
        target,
        source,
        includeUat = false
    ) {

        source = source || {};

        target.pipeline +=
            Number(source.pipeline) || 0;

        target.inProgress +=
            Number(source.inProgress) || 0;

        target.completed +=
            Number(source.completed) || 0;

        target.cancelled +=
            Number(source.cancelled) || 0;


        if (includeUat) {

            target.uat +=
                Number(source.uat) || 0;

        }


        target.total +=
            Number(source.total) || 0;
    },
    applyWorkstreamFilter: function (data) {

        const workstream =
            this.filters.workstream;

        if (!workstream) {
            return;
        }


        const mappings = {

            features: "featuresEpics",

            modules: "technicalModules",

            tasks: "tasks",

            bugs: "bugsEnhancements"

        };


        const selected =
            mappings[workstream];

        if (!selected) {
            return;
        }


        Object.keys(data.totals)
            .forEach(key => {

                if (key === selected) {
                    return;
                }

                Object.keys(data.totals[key])
                    .forEach(property => {

                        data.totals[key][property] = 0;

                    });

            });


        data.totalFeaturesEpics =
            selected === "featuresEpics"
                ? data.totals.featuresEpics.total
                : 0;


        data.totalTechnicalModules =
            selected === "technicalModules"
                ? data.totals.technicalModules.total
                : 0;


        data.totalTasks =
            selected === "tasks"
                ? data.totals.tasks.total
                : 0;


        data.totalBugsEnhancements =
            selected === "bugsEnhancements"
                ? data.totals.bugsEnhancements.total
                : 0;


        data.totalWorkItems =
            data.totalFeaturesEpics +
            data.totalTechnicalModules +
            data.totalTasks +
            data.totalBugsEnhancements;


        this.recalculateOverallStatus(data);
    },
    applyStatusFilter: function (data) {

        const status =
            this.filters.status;

        if (!status) {
            return;
        }


        const allowedStatuses = [
            "pipeline",
            "inProgress",
            "completed",
            "cancelled",
            "uat"
        ];


        if (!allowedStatuses.includes(status)) {
            return;
        }


        Object.keys(data.totals)
            .forEach(workstreamKey => {

                const workstream =
                    data.totals[workstreamKey];

                Object.keys(workstream)
                    .forEach(property => {

                        if (
                            property !== status &&
                            property !== "total"
                        ) {

                            workstream[property] = 0;

                        }

                    });


                workstream.total =
                    Number(workstream[status]) || 0;

            });


        data.totalFeaturesEpics =
            data.totals.featuresEpics.total;

        data.totalTechnicalModules =
            data.totals.technicalModules.total;

        data.totalTasks =
            data.totals.tasks.total;

        data.totalBugsEnhancements =
            data.totals.bugsEnhancements.total;


        data.totalWorkItems =
            data.totalFeaturesEpics +
            data.totalTechnicalModules +
            data.totalTasks +
            data.totalBugsEnhancements;


        this.recalculateOverallStatus(data);
    },
    recalculateOverallStatus: function (data) {

        data.overallStatus = {
            pipeline: 0,
            inProgress: 0,
            completed: 0,
            cancelled: 0,
            uat: 0
        };


        Object.values(data.totals)
            .forEach(workstream => {

                data.overallStatus.pipeline +=
                    Number(workstream.pipeline) || 0;

                data.overallStatus.inProgress +=
                    Number(workstream.inProgress) || 0;

                data.overallStatus.completed +=
                    Number(workstream.completed) || 0;

                data.overallStatus.cancelled +=
                    Number(workstream.cancelled) || 0;

                data.overallStatus.uat +=
                    Number(workstream.uat) || 0;

            });
    },
    renderFilteredDashboard: function (filtered) {

        const originalData =
            this.data;


        this.data =
            filtered;


        this.renderKpis();

        this.renderOverallStatus();

        this.renderWorkstreams();

        this.renderExecutiveAttention();

        this.renderProjects();


        this.data =
            originalData;
    },
    resetFilters: function () {

        this.filters = {
            projectId: "",
            workstream: "",
            status: "",
            environment: "",
            time: ""
        };


        $(this.selectors.projectFilter)
            .val("");

        $(this.selectors.workstreamFilter)
            .val("");

        $(this.selectors.statusFilter)
            .val("");

        $(this.selectors.environmentFilter)
            .val("");

        $(this.selectors.timeFilter)
            .val("");


        this.filteredData = null;


        /*
         * Return entire dashboard to the original API data.
         */
        this.renderKpis();

        this.renderOverallStatus();

        this.renderWorkstreams();

        this.renderExecutiveAttention();

        this.renderProjects();


        this.updateFilterStyles();
    },
    updateFilterStyles: function () {

        $(".dashboard-filter-item")
            .each(function () {

                const value =
                    $(this)
                        .find("select")
                        .val();

                $(this)
                    .toggleClass(
                        "has-value",
                        Boolean(value)
                    );

            });
    },
    renderStatusChart: function (status) {
        if (typeof Chart === "undefined") {
            console.error("Chart.js is not loaded.");
            return;
        }

        const canvas =
            document.getElementById(
                "overallStatusDistributionChart"
            );

        if (!canvas) {
            return;
        }

        if (this.charts.overallStatusDistribution) {
            this.charts.overallStatusDistribution.destroy();
        }

        this.charts.overallStatusDistribution =
            new Chart(canvas, {

                type: "doughnut",

                data: {
                    labels: [
                        "Completed",
                        "In Progress",
                        "Pipeline",
                        "UAT",
                        "Cancelled"
                    ],

                    datasets: [{
                        data: [
                            status.completed,
                            status.inProgress,
                            status.pipeline,
                            status.uat,
                            status.cancelled
                        ],

                        backgroundColor: [
                            this.colors.completed,
                            this.colors.inProgress,
                            this.colors.pipeline,
                            this.colors.uat,
                            this.colors.cancelled
                        ],

                        borderColor: "#FFFFFF",
                        borderWidth: 2,
                        hoverOffset: 5
                    }]
                },

                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    cutout: "67%",

                    plugins: {
                        legend: {
                            display: false
                        },

                        tooltip: {
                            callbacks: {
                                label: function (context) {
                                    const values =
                                        context.dataset.data;

                                    const total =
                                        values.reduce(
                                            (sum, value) =>
                                                sum + value,
                                            0
                                        );

                                    const value =
                                        context.raw || 0;

                                    const percentage =
                                        total > 0
                                            ? (
                                                value /
                                                total *
                                                100
                                            ).toFixed(1)
                                            : "0.0";

                                    return (
                                        context.label +
                                        ": " +
                                        value +
                                        " (" +
                                        percentage +
                                        "%)"
                                    );
                                }
                            }
                        }
                    }
                }
            });
    },

    /* =========================================================
       WORKSTREAM PERFORMANCE
       ========================================================= */

    renderWorkstreams: function () {
        const totals = this.data.totals || {};

        this.renderWorkstream(
            "#workstreamFeatures",
            "features",
            "Features & Epics",
            "bi-bullseye",
            totals.featuresEpics || {}
        );

        this.renderWorkstream(
            "#workstreamModules",
            "modules",
            "Technical Modules",
            "bi-box",
            totals.technicalModules || {}
        );

        this.renderWorkstream(
            "#workstreamTasks",
            "tasks",
            "Tasks",
            "bi-list-task",
            totals.tasks || {}
        );

        this.renderWorkstream(
            "#workstreamBugs",
            "bugs",
            "Bugs & Enhancements",
            "bi-bug",
            totals.bugsEnhancements || {},
            true
        );
    },

    renderWorkstream: function (
        selector,
        type,
        title,
        icon,
        data,
        includeUat
    ) {
        const total = data.total || 0;
        const completed = data.completed || 0;

        const percentage =
            this.getPercentage(
                completed,
                total,
                0
            );

        const uatRow = includeUat
            ? `
                <div class="workstream-status-row">
                    <span class="status-dot uat"></span>
                    <strong>${data.uat || 0}</strong>
                    <span style="margin-left: 10%">UAT</span>
                </div>
              `
            : "";

        const html = `
            <div class="workstream-heading ${type}">
                <i class="bi ${icon}"></i>
                <span>${title}</span>
            </div>

            <div class="workstream-body">

                <div class="workstream-summary">
                    <strong>${total}</strong>
                    <span>Total Items</span>
                </div>

                <div class="workstream-progress"
                     style="--progress:${percentage * 3.6}deg">

                    <div class="workstream-progress-inner">
                        <strong>${percentage}%</strong>
                        <span style="margin-left: 10%">Completed</span>
                    </div>

                </div>

                <div class="workstream-statuses">

                    <div class="workstream-status-row">
                        <span class="status-dot completed"></span>
                        <strong>${completed}</strong>
                        <span style="margin-left: 10%">Completed</span>
                    </div>

                    <div class="workstream-status-row">
                        <span class="status-dot progress"></span>
                        <strong>${data.inProgress || 0}</strong>
                        <span style="margin-left: 10%">In Progress</span>
                    </div>

                    <div class="workstream-status-row">
                        <span class="status-dot pipeline"></span>
                        <strong>${data.pipeline || 0}</strong>
                        <span style="margin-left: 10%">Pipeline</span>
                    </div>

                    ${uatRow}

                    <div class="workstream-status-row">
                        <span class="status-dot cancelled"></span>
                        <strong>${data.cancelled || 0}</strong>
                        <span style="margin-left: 10%">Cancelled</span>
                    </div>

                </div>

            </div>
        `;

        $(selector).html(html);
    },

    /* =========================================================
       EXECUTIVE ATTENTION
       ========================================================= */

    renderExecutiveAttention: function () {
        const totals = this.data.totals || {};

        const features =
            totals.featuresEpics || {};

        const tasks =
            totals.tasks || {};

        const bugs =
            totals.bugsEnhancements || {};

        const projects =
            this.data.projectBreakdown || [];

        const largestProject =
            projects.length
                ? projects.reduce(function (largest, current) {
                    return (
                        (current.totalItems || 0) >
                        (largest.totalItems || 0)
                    )
                        ? current
                        : largest;
                })
                : null;

        const attentionItems = [
            {
                color: "danger",
                icon: "bi-bug",
                value: bugs.pipeline || 0,
                title: "Bugs & Enhancements in Pipeline",
                description:
                    "Largest pending workstream queue"
            },
            {
                color: "warning",
                icon: "bi-list-task",
                value: tasks.inProgress || 0,
                title: "Tasks remain In Progress",
                description:
                    "Active delivery items"
            },
            {
                color: "info",
                icon: "bi-box",
                value: features.pipeline || 0,
                title: "Features / Epics in Pipeline",
                description:
                    "For upcoming sprints"
            },
            {
                color: "purple",
                icon: "bi-flask",
                value: bugs.uat || 0,
                title: "Items currently in UAT",
                description:
                    "Awaiting validation"
            }
        ];

        if (largestProject) {
            attentionItems.push({
                color: "orange",
                icon: "bi-exclamation-circle-fill",
                value: "",
                title:
                    largestProject.projectName +
                    " carries the largest volume",
                description:
                    (largestProject.totalItems || 0) +
                    " items (" +
                    this.getPercentage(
                        largestProject.totalItems,
                        this.data.totalWorkItems
                    ) +
                    "% of total)"
            });
        }

        const html =
            attentionItems
                .map(item =>
                    this.buildAttentionItem(item)
                )
                .join("");

        $("#executiveAttentionList")
            .html(html);

        $("#executiveAttentionAll")
            .html(html);
    },

    buildAttentionItem: function (item) {
        return `
            <div class="dashboard-attention-item">

                <div class="attention-icon ${item.color}">
                    <i class="bi ${item.icon}"></i>
                </div>

                ${item.value !== ""
                ? `
                            <strong class="attention-value ${item.color}">
                                ${item.value}
                            </strong>
                          `
                : ""
            }

                <div class="attention-content">
                    <strong>
                        ${this.escapeHtml(item.title)}
                    </strong>

                    <span>
                        ${this.escapeHtml(item.description)}
                    </span>
                </div>

               

            </div>
        `;
    },

    /* =========================================================
       PROJECT BREAKDOWN
       ========================================================= */

    renderProjects: function () {
        const projects =
            this.data.projectBreakdown || [];

        const tableBody =
            $(this.selectors.projectTableBody);

        const totalWorkItems =
            this.data.totalWorkItems || 0;

        tableBody.empty();

        if (!projects.length) {
            tableBody.html(`
                <tr>
                    <td colspan="7"
                        class="dashboard-empty-state">
                        No project data available.
                    </td>
                </tr>
            `);

            return;
        }

        projects.forEach(project => {

            const features =
                project.featuresEpics || {};

            const modules =
                project.technicalModules || {};

            const tasks =
                project.tasks || {};

            const bugs =
                project.bugsEnhancements || {};

            const projectTotal =
                project.totalItems || 0;

            const percentage =
                this.getPercentage(
                    projectTotal,
                    totalWorkItems
                );

            const row = `
                <tr data-project-name="${this.escapeHtml(
                project.projectName
            ).toLowerCase()
                }">

                    <td class="dashboard-project-name">
                        ${this.escapeHtml(
                    project.projectName
                )}
                    </td>

                    <td>${features.total || 0}</td>

                    <td>${modules.total || 0}</td>

                    <td>${tasks.total || 0}</td>

                    <td>${bugs.total || 0}</td>

                    <td class="dashboard-project-total">
                        ${projectTotal}
                    </td>

                    <td>
                        <div class="portfolio-percentage">

                            <div class="portfolio-progress-track">
                                <div
                                    class="portfolio-progress-bar"
                                    style="width:${Math.min(
                    parseFloat(percentage),
                    100
                )}%">
                                </div>
                            </div>

                            <span>
                                ${percentage}%
                            </span>

                        </div>
                    </td>

                </tr>
            `;

            tableBody.append(row);
        });

        this.renderProjectTotals();
    },

    renderProjectTotals: function () {
        const totals =
            this.data.totals || {};

        $(this.selectors.totalFeatures)
            .text(
                (totals.featuresEpics || {}).total || 0
            );

        $(this.selectors.totalModules)
            .text(
                (totals.technicalModules || {}).total || 0
            );

        $(this.selectors.totalTasksCount)
            .text(
                (totals.tasks || {}).total || 0
            );

        $(this.selectors.totalBugs)
            .text(
                (totals.bugsEnhancements || {}).total || 0
            );

        $(this.selectors.totalWorkItems)
            .text(
                this.data.totalWorkItems || 0
            );
    },

    filterProjectTable: function (searchTerm) {
        const term =
            String(searchTerm || "")
                .trim()
                .toLowerCase();

        $("#projectBreakdownBody tr")
            .each(function () {

                const projectName =
                    String(
                        $(this).data("project-name") || ""
                    );

                $(this).toggle(
                    !term ||
                    projectName.includes(term)
                );
            });
    },

    /* =========================================================
       EXPORT
       ========================================================= */

    exportProjects: function () {
        const projects =
            this.data.projectBreakdown || [];

        if (!projects.length) {
            toastr.info(
                "There is no project data to export."
            );
            return;
        }

        const rows = [
            [
                "Project",
                "Features & Epics",
                "Technical Modules",
                "Tasks",
                "Bugs & Enhancements",
                "Total Items",
                "% of Portfolio"
            ]
        ];

        projects.forEach(project => {

            rows.push([
                project.projectName || "",
                (project.featuresEpics || {}).total || 0,
                (project.technicalModules || {}).total || 0,
                (project.tasks || {}).total || 0,
                (project.bugsEnhancements || {}).total || 0,
                project.totalItems || 0,
                this.getPercentage(
                    project.totalItems,
                    this.data.totalWorkItems
                ) + "%"
            ]);
        });

        const csv =
            rows
                .map(row =>
                    row.map(value =>
                        '"' +
                        String(value)
                            .replace(/"/g, '""') +
                        '"'
                    ).join(",")
                )
                .join("\n");

        const blob =
            new Blob(
                [csv],
                {
                    type:
                        "text/csv;charset=utf-8;"
                }
            );

        const url =
            URL.createObjectURL(blob);

        const link =
            document.createElement("a");

        link.href = url;
        link.download =
            "Project-Tracker-Breakdown.csv";

        document.body.appendChild(link);

        link.click();
        link.remove();

        URL.revokeObjectURL(url);
    },

    /* =========================================================
       HELPERS
       ========================================================= */

    getPercentage: function (
        value,
        total,
        decimals = 1
    ) {
        value = Number(value) || 0;
        total = Number(total) || 0;

        if (total <= 0) {
            return (0).toFixed(decimals);
        }

        return (
            value /
            total *
            100
        ).toFixed(decimals);
    },

    escapeHtml: function (value) {
        if (
            value === null ||
            value === undefined
        ) {
            return "";
        }

        return String(value)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#039;");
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

    Dashboard.initialize();
});