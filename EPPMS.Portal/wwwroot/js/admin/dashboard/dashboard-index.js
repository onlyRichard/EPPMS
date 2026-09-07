const Dashboard = {

    selectors: {
        refreshButton: "#dashboardRefreshButton",
        projectFilter: "#projectFilter",

        applications: "#totalApplications",
        featuresEpics: "#totalFeaturesEpics",
        technicalModules: "#totalTechnicalModules",
        tasks: "#totalTasks",
        bugsEnhancements: "#totalBugsEnhancements",

        projectTableBody: "#projectBreakdownBody",

        asOfDate: "#dashboardAsOfDate",

        totalFeaturesPipeline: "#totalFeaturesPipeline",
        totalFeaturesInProgress: "#totalFeaturesInProgress",
        totalFeaturesCompleted: "#totalFeaturesCompleted",
        totalFeaturesCancelled: "#totalFeaturesCancelled",
        totalFeatures: "#totalFeatures",

        totalModulesPipeline: "#totalModulesPipeline",
        totalModulesInProgress: "#totalModulesInProgress",
        totalModulesCompleted: "#totalModulesCompleted",
        totalModulesCancelled: "#totalModulesCancelled",
        totalModules: "#totalModules",

        totalTasksPipeline: "#totalTasksPipeline",
        totalTasksInProgress: "#totalTasksInProgress",
        totalTasksCompleted: "#totalTasksCompleted",
        totalTasksCancelled: "#totalTasksCancelled",
        totalTasksCount: "#totalTasksCount",

        totalBugsPipeline: "#totalBugsPipeline",
        totalBugsInProgress: "#totalBugsInProgress",
        totalBugsCompleted: "#totalBugsCompleted",
        totalBugsCancelled: "#totalBugsCancelled",
        totalBugsUat: "#totalBugsUat",
        totalBugs: "#totalBugs",

        totalWorkItems: "#totalWorkItems"
    },


    data: null,

    charts: {
        workItemDistribution: null,
        overallStatusDistribution: null,
        itemsPerProject: null
    },


    initialize: function () {

        this.registerEvents();

        this.loadDashboard();

    },


    registerEvents: function () {

        const self = this;


        $(this.selectors.refreshButton)
            .on("click", function () {

                self.loadDashboard();

            });


        $(this.selectors.projectFilter)
            .on("change", function () {

                self.applyProjectFilter(
                    $(this).val());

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

                console.log(
                    "Dashboard data received:",
                    response);

                self.data = response;

                self.render();

            },

            error: function (xhr, status, error) {

                console.error(
                    "Dashboard request failed:",
                    xhr.status,
                    status,
                    error,
                    xhr.responseText);

                toastr.error(
                    "Unable to load dashboard data.");

            }

        });

    },


    render: function () {

        if (!this.data) {
            return;
        }


        this.renderKpis();

        this.renderStatus();

        this.renderCharts();

        this.renderProjects();

        this.renderProjectFilter();

        this.renderAsOfDate();

    },


    renderKpis: function () {

        const data = this.data;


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

    },


    renderStatus: function () {

        const status =
            this.data.overallStatus;

        if (!status) {
            return;
        }

    },


    renderCharts: function () {

        if (typeof Chart === "undefined") {
            console.error("Chart.js is not loaded.");
            toastr.error("Chart.js is not loaded.");
            return;
        }

        const data = this.data;

        if (!data) {
            return;
        }

        /*
         * Destroy existing charts before recreating them.
         * This prevents the "Canvas is already in use" error
         * when the dashboard is refreshed.
         */
        if (this.charts.workItemDistribution) {
            this.charts.workItemDistribution.destroy();
            this.charts.workItemDistribution = null;
        }

        if (this.charts.overallStatusDistribution) {
            this.charts.overallStatusDistribution.destroy();
            this.charts.overallStatusDistribution = null;
        }

        if (this.charts.itemsPerProject) {
            this.charts.itemsPerProject.destroy();
            this.charts.itemsPerProject = null;
        }


        /*
         * =========================================================
         * WORK ITEM DISTRIBUTION
         * =========================================================
         */

        const workItemCanvas =
            document.getElementById("workItemDistributionChart");

        if (workItemCanvas) {

            this.charts.workItemDistribution =
                new Chart(workItemCanvas, {

                    type: "bar",

                    data: {
                        labels: [
                            "Features & Epics",
                            "Technical Modules",
                            "Tasks",
                            "Bugs & Enhancements"
                        ],

                        datasets: [{
                            label: "Total Items",

                            data: [
                                data.totalFeaturesEpics || 0,
                                data.totalTechnicalModules || 0,
                                data.totalTasks || 0,
                                data.totalBugsEnhancements || 0
                            ],

                            borderWidth: 1
                        }]
                    },

                    options: {

                        responsive: true,

                        maintainAspectRatio: false,

                        plugins: {
                            legend: {
                                display: false
                            }
                        },

                        scales: {

                            y: {
                                beginAtZero: true,

                                ticks: {
                                    precision: 0
                                }
                            }

                        }

                    }

                });

        }


        /*
         * =========================================================
         * OVERALL STATUS DISTRIBUTION
         * =========================================================
         */

        const statusCanvas =
            document.getElementById(
                "overallStatusDistributionChart"
            );

        if (statusCanvas) {

            const status =
                data.overallStatus || {};

            this.charts.overallStatusDistribution =
                new Chart(statusCanvas, {

                    type: "doughnut",

                    data: {

                        labels: [
                            "Pipeline",
                            "In Progress",
                            "Completed",
                            "Cancelled",
                            "UAT"
                        ],

                        datasets: [{
                            data: [
                                status.pipeline || 0,
                                status.inProgress || 0,
                                status.completed || 0,
                                status.cancelled || 0,
                                status.uat || 0
                            ],

                            borderWidth: 1
                        }]

                    },

                    options: {

                        responsive: true,

                        maintainAspectRatio: false,

                        plugins: {

                            legend: {
                                position: "bottom"
                            }

                        }

                    }

                });

        }


        /*
         * =========================================================
         * ITEMS PER PROJECT
         * =========================================================
         */

        const projectCanvas =
            document.getElementById(
                "itemsPerProjectChart"
            );

        if (projectCanvas) {

            const projects =
                data.projectBreakdown || [];

            this.charts.itemsPerProject =
                new Chart(projectCanvas, {

                    type: "bar",

                    data: {

                        labels: projects.map(function (project) {
                            return project.projectName;
                        }),

                        datasets: [{
                            label: "Total Items",

                            data: projects.map(function (project) {
                                return project.totalItems || 0;
                            }),

                            borderWidth: 1
                        }]

                    },

                    options: {

                        indexAxis: "y",

                        responsive: true,

                        maintainAspectRatio: false,

                        plugins: {

                            legend: {
                                display: false
                            }

                        },

                        scales: {

                            x: {
                                beginAtZero: true,

                                ticks: {
                                    precision: 0
                                }
                            }

                        }

                    }

                });

        }

    },


    renderProjects: function () {

        const projects =
            this.data.projectBreakdown;

        const tableBody =
            $(this.selectors.projectTableBody);


        tableBody.empty();


        if (!projects ||
            projects.length === 0) {

            return;

        }


        projects.forEach(function (project) {

            const features =
                project.featuresEpics || {};

            const modules =
                project.technicalModules || {};

            const tasks =
                project.tasks || {};

            const bugs =
                project.bugsEnhancements || {};


            const row = `

                <tr>

                    <td class="dashboard-project-name">
                        ${Dashboard.escapeHtml(
                project.projectName)}
                    </td>

                    <td>${features.pipeline || 0}</td>
                    <td>${features.inProgress || 0}</td>
                    <td>${features.completed || 0}</td>
                    <td>${features.cancelled || 0}</td>
                    <td class="dashboard-total-cell">
                        ${features.total || 0}
                    </td>


                    <td>${modules.pipeline || 0}</td>
                    <td>${modules.inProgress || 0}</td>
                    <td>${modules.completed || 0}</td>
                    <td>${modules.cancelled || 0}</td>
                    <td class="dashboard-total-cell">
                        ${modules.total || 0}
                    </td>


                    <td>${tasks.pipeline || 0}</td>
                    <td>${tasks.inProgress || 0}</td>
                    <td>${tasks.completed || 0}</td>
                    <td>${tasks.cancelled || 0}</td>
                    <td class="dashboard-total-cell">
                        ${tasks.total || 0}
                    </td>


                    <td>${bugs.pipeline || 0}</td>
                    <td>${bugs.inProgress || 0}</td>
                    <td>${bugs.completed || 0}</td>
                    <td>${bugs.cancelled || 0}</td>
                    <td>${bugs.uat || 0}</td>
                    <td class="dashboard-total-cell">
                        ${bugs.total || 0}
                    </td>


                    <td class="dashboard-project-total">
                        ${project.totalItems || 0}
                    </td>

                </tr>

            `;


            tableBody.append(row);

        });


        this.renderTotals();

    },


    renderTotals: function () {

        const totals =
            this.data.totals;

        if (!totals) {
            return;
        }


        const features =
            totals.featuresEpics || {};

        const modules =
            totals.technicalModules || {};

        const tasks =
            totals.tasks || {};

        const bugs =
            totals.bugsEnhancements || {};


        $(this.selectors.totalFeaturesPipeline)
            .text(features.pipeline || 0);

        $(this.selectors.totalFeaturesInProgress)
            .text(features.inProgress || 0);

        $(this.selectors.totalFeaturesCompleted)
            .text(features.completed || 0);

        $(this.selectors.totalFeaturesCancelled)
            .text(features.cancelled || 0);

        $(this.selectors.totalFeatures)
            .text(features.total || 0);


        $(this.selectors.totalModulesPipeline)
            .text(modules.pipeline || 0);

        $(this.selectors.totalModulesInProgress)
            .text(modules.inProgress || 0);

        $(this.selectors.totalModulesCompleted)
            .text(modules.completed || 0);

        $(this.selectors.totalModulesCancelled)
            .text(modules.cancelled || 0);

        $(this.selectors.totalModules)
            .text(modules.total || 0);


        $(this.selectors.totalTasksPipeline)
            .text(tasks.pipeline || 0);

        $(this.selectors.totalTasksInProgress)
            .text(tasks.inProgress || 0);

        $(this.selectors.totalTasksCompleted)
            .text(tasks.completed || 0);

        $(this.selectors.totalTasksCancelled)
            .text(tasks.cancelled || 0);

        $(this.selectors.totalTasksCount)
            .text(tasks.total || 0);


        $(this.selectors.totalBugsPipeline)
            .text(bugs.pipeline || 0);

        $(this.selectors.totalBugsInProgress)
            .text(bugs.inProgress || 0);

        $(this.selectors.totalBugsCompleted)
            .text(bugs.completed || 0);

        $(this.selectors.totalBugsCancelled)
            .text(bugs.cancelled || 0);

        $(this.selectors.totalBugsUat)
            .text(bugs.uat || 0);

        $(this.selectors.totalBugs)
            .text(bugs.total || 0);


        $(this.selectors.totalWorkItems)
            .text(this.data.totalWorkItems || 0);

    },


    renderProjectFilter: function () {

        const projects =
            this.data.projects;

        const filter =
            $(this.selectors.projectFilter);


        if (!projects ||
            projects.length === 0) {

            return;

        }


        filter.empty();


        filter.append(
            '<option value="">All Projects</option>');


        projects.forEach(function (project) {

            filter.append(
                $("<option>", {
                    value: project.id,
                    text: project.name
                })
            );

        });

    },


    renderAsOfDate: function () {

        const asOfDate =
            this.data.asOfDate;

        if (!asOfDate) {
            return;
        }


        const date =
            new Date(asOfDate);


        if (isNaN(date.getTime())) {
            return;
        }


        $(this.selectors.asOfDate)
            .text(
                date.toLocaleDateString(
                    "en-US",
                    {
                        month: "short",
                        day: "2-digit",
                        year: "numeric"
                    }
                )
            );

    },


    applyProjectFilter: function (projectId) {

        if (!projectId) {

            this.renderProjects();

            return;

        }


        const projects =
            this.data.projectBreakdown || [];


        const filteredProjects =
            projects.filter(function (project) {

                return project.projectId === projectId;

            });


        const original =
            this.data.projectBreakdown;


        this.data.projectBreakdown =
            filteredProjects;


        this.renderProjects();


        this.data.projectBreakdown =
            original;

    },


    escapeHtml: function (value) {

        if (value === null ||
            value === undefined) {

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