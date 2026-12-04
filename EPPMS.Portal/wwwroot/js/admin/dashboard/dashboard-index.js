const Dashboard = {

    selectors: {
        applications: "#totalApplications",
        featuresEpics: "#totalFeaturesEpics",
        technicalModules: "#totalTechnicalModules",
        tasks: "#totalTasks",
        bugsEnhancements: "#totalBugsEnhancements",

        totalTrackedItems: "#totalTrackedItems",
        totalTrackedApplications: "#totalTrackedApplications",


        projectFilter: "#dashboardProjectFilter",
        workstreamFilter: "#dashboardWorkstreamFilter",
        statusFilter: "#dashboardStatusFilter",
        environmentFilter: "#dashboardEnvironmentFilter",
        timeFilter: "#dashboardTimeFilter",
        resetFilters: "#dashboardResetFilters",
    },

    data: null,
    filteredData: null,
    projectStream: "features",

    filters: {
        projectId: "",
        workstream: "",
        status: "",
        environment: "",
        time: ""
    },
    charts: {
        overallStatusDistribution: null,
        workstreamTrend: null
    },

    colors: {
        completed: "#066605",
        inProgress: "#F9A667",
        pipeline: "#0089D6",
        uat: "#15A796",
        cancelled: "#DA1515"
    },

    initialize: function () {
        this.registerEvents();
        this.loadDashboard();
    },

    registerEvents: function () {
        const self = this;
        $("#projectStatusTabs button").on("click", function () {
            self.projectStream = String($(this).data("stream"));
            self.renderProjectStatus();
        });
        $("#workstreamTrendPeriod").on("change", function () { self.renderWorkstreams(); });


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
                self.filteredData = null;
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
        this.renderPortfolio();
        this.renderOverallStatus();
        this.renderWorkstreams();
        this.renderMonthly();
        this.renderProjectStatus();
        this.renderExecutiveAttention();
        this.renderDashboardFilters();
    },

    renderPortfolio: function () {
        const source = this.filteredData || this.data;
        if (!source) return;
        const streams = [["featuresEpics","Features & Epics","features"],["technicalModules","Technical Modules","modules"],["tasks","Tasks","tasks"],["bugsEnhancements","Bugs & Enhancements","bugs"]].filter(x => !this.filters.workstream || x[2] === this.filters.workstream);
        const styles = getComputedStyle(document.documentElement);
        const color = token => styles.getPropertyValue(token).trim();
        const statuses = [["pipeline","Pipeline","--kpi-pipeline"],["inProgress","In Progress","--kpi-in-progress"],["completed","Completed","--kpi-completed"],["uat","UAT","--kpi-uat"],["cancelled","Cancelled","--kpi-cancelled"],["notStarted","Not Started","--kpi-not-started"],["onHold","On Hold","--company-slate"],["tbd","TBD","--company-oracle"],["other","Other","--company-chart-pink"]];
        const rows = streams.map(([key,label]) => ({label, counts: source.totals?.[key] || {}}));
        const count = (row,key) => Number(row.counts[key]) || 0;
        const sum = key => rows.reduce((n,row) => n + count(row,key),0);
        const total = sum("total");
        // Keep the four approved series visible; show additional statuses whenever present or selected.
        const visible = statuses.filter(([key],i) => i < 4 || sum(key) > 0 || this.filters.status === key);
        $("#portfolioProjects").text(source.totalApplications || 0);
        $("#portfolioTotal").text(total);
        $("#portfolioFooter").html(visible.map(([key,label,token]) => `<div><span>${label}</span><strong style="color:${color(token)}">${sum(key)}</strong><small>${this.getPercentage(sum(key),total)}%</small></div>`).join(""));
        if (this.charts.portfolio) { this.charts.portfolio.destroy(); this.charts.portfolio = null; }
        const canvas = document.getElementById("portfolioChart");
        const unavailable = typeof Chart === "undefined";
        canvas.hidden = unavailable; $("#portfolioChartEmpty").prop("hidden",!unavailable);
        if (unavailable) return;
        $("#portfolioChartFrame").css("min-width",Math.max(560,rows.length * (visible.length * 34 + 35)) + "px");
        const ink = color("--company-warm-gray");
        const labels = { id: "portfolioCounts", afterDatasetsDraw(chart) {
            const ctx = chart.ctx; ctx.save(); ctx.fillStyle = ink; ctx.font = "600 12px sans-serif"; ctx.textAlign = "center"; ctx.textBaseline = "bottom";
            chart.data.datasets.forEach((dataset,i) => { if (!chart.isDatasetVisible(i)) return; chart.getDatasetMeta(i).data.forEach((bar,j) => ctx.fillText(String(dataset.data[j]),bar.x,bar.y-4)); }); ctx.restore();
        }};
        this.charts.portfolio = new Chart(canvas,{type:"bar",data:{labels:rows.map(row=>[row.label,`Total: ${count(row,"total")}`]),datasets:visible.map(([key,label,token])=>({label,data:rows.map(row=>count(row,key)),backgroundColor:color(token),borderRadius:3,maxBarThickness:44}))},plugins:[labels],options:{responsive:true,maintainAspectRatio:false,animation:false,layout:{padding:{top:22,right:12,left:4,bottom:4}},scales:{x:{grid:{display:false},ticks:{autoSkip:false,maxRotation:0,color:ink}},y:{beginAtZero:true,grace:"12%",ticks:{precision:0,color:ink}}},plugins:{legend:{position:"bottom",align:"center",onClick:()=>{},labels:{usePointStyle:true,boxWidth:9,padding:20,color:ink}},tooltip:{callbacks:{label:c=>`${c.dataset.label}: ${c.raw}`}}}}});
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
        $("#statusTotalItems").siblings("span").text("Items in Selected Statuses").css({ maxWidth: "95px", textAlign: "center", lineHeight: "1.2" });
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
        if (!this.filters.projectId && !this.filters.workstream && !this.filters.status) { this.filteredData = null; this.render(); return; }
        let projects = [...(this.data.projectBreakdown || [])];
        if (this.filters.projectId) {
            projects = projects.filter(project => {
                return String(project.projectId) === String(this.filters.projectId);
            });
        }
        const mapping = { features: "featuresEpics", modules: "technicalModules", tasks: "tasks", bugs: "bugsEnhancements" };
        const selected = mapping[this.filters.workstream];
        const status = this.filters.status;
        const keys = Object.values(mapping);
        projects = projects.map(project => {
            const row = { ...project, totalItems: 0 };
            keys.forEach(key => {
                const source = project[key] || {};
                const stream = { ...source };
                if (selected && selected !== key) {
                    Object.keys(stream).forEach(k => stream[k] = 0);
                }
                if (status) {
                    const count = Number(stream[status]) || 0;
                    Object.keys(stream).forEach(k => stream[k] = k === status || k === "total" ? count : 0);
                    stream.total = count;
                }
                row[key] = stream;
                row.totalItems += Number(stream.total) || 0;
            });
            return row;
        });
        const filtered = this.buildFilteredDashboard(projects);
        if (!this.filters.projectId) {
            keys.forEach(key => {
                const stream = { ...(this.data.totals?.[key] || {}) };
                if (selected && selected !== key) Object.keys(stream).forEach(k => stream[k] = 0);
                if (status) { const count = Number(stream[status]) || 0; Object.keys(stream).forEach(k => stream[k] = k === status || k === "total" ? count : 0); }
                filtered.totals[key] = stream;
            });
            for (const [key, field] of Object.entries({featuresEpics:"totalFeaturesEpics",technicalModules:"totalTechnicalModules",tasks:"totalTasks",bugsEnhancements:"totalBugsEnhancements"})) filtered[field] = Number(filtered.totals[key].total) || 0;
            filtered.totalWorkItems = keys.reduce((sum,key) => sum + (Number(filtered.totals[key].total) || 0), 0);
            Object.keys(filtered.overallStatus).forEach(k => filtered.overallStatus[k] = keys.reduce((sum,key) => sum + (Number(filtered.totals[key][k]) || 0), 0));
        }
        filtered.totalApplications = (this.data.projects || []).filter(p => !this.filters.projectId || String(p.id) === this.filters.projectId).length;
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
    accumulateWorkstream: function (target, source) {
        for (const key of ["pipeline", "inProgress", "completed", "uat", "cancelled", "notStarted", "onHold", "tbd", "other", "total"]) target[key] = (Number(target[key]) || 0) + (Number(source?.[key]) || 0);
    },
    renderFilteredDashboard: function (filtered) {

        const originalData =
            this.data;


        this.data =
            filtered;


        this.renderKpis();
        this.renderPortfolio();

        this.renderOverallStatus();

        this.renderWorkstreams(originalData);
        this.renderMonthly(originalData);
        this.renderProjectStatus();

        this.renderExecutiveAttention();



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
        this.projectStream = "features";
        $("#workstreamTrendPeriod").val("6");


        /*
         * Return entire dashboard to the original API data.
         */
        this.renderKpis();
        this.renderPortfolio();

        this.renderOverallStatus();

        this.renderWorkstreams();
        this.renderMonthly();
        this.renderProjectStatus();

        this.renderExecutiveAttention();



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

    // Workstream Delivery Trends
    renderProjectStatus: function () {
        const source = this.filteredData || this.data;
        if (!source) return;
        const streams = { features: "featuresEpics", modules: "technicalModules", tasks: "tasks", bugs: "bugsEnhancements" };
        const selected = this.filters.workstream || this.projectStream;
        const key = streams[selected] || streams.features;
        $("#projectStatusTabs button").each(function () {
            const active = String($(this).data("stream")) === selected;
            $(this).toggleClass("active", active).attr("aria-pressed", String(active)).prop("disabled", Boolean(Dashboard.filters.workstream) && !active);
        });
        const statuses = [["pipeline","Pipeline","--kpi-pipeline"],["inProgress","In Progress","--kpi-in-progress"],["uat","UAT","--kpi-uat"],["completed","Completed","--kpi-completed"],["cancelled","Cancelled","--kpi-cancelled"]];
        const count = (p,k) => Number(p[key]?.[k]) || 0;
        const total = p => statuses.reduce((sum,[k]) => sum + count(p,k),0);
        const rows = (source.projectBreakdown || []).filter(p => total(p) > 0).sort((a,b) => String(a.projectName).localeCompare(String(b.projectName)));
        const canvas = document.getElementById("projectStatusChart");
        if (!canvas) return;
        if (this.charts.projectStatus) { this.charts.projectStatus.destroy(); this.charts.projectStatus = null; }
        const reason = !rows.length ? "No projects with items in the selected workstream and filters." : typeof Chart === "undefined" ? "Chart library unavailable." : "";
        $("#projectStatusScroll").prop("hidden", Boolean(reason)); $("#projectStatusEmpty").prop("hidden", !reason).text(reason);
        $("#projectStatusCount").text(`${rows.length} projects · ${rows.reduce((n,p) => n + total(p),0)} items`);
        if (reason) return;
        const styles = getComputedStyle(document.documentElement);
        const color = token => styles.getPropertyValue(token).trim();
        const ink = color("--company-warm-gray");
        const visible = statuses;
        $("#projectStatusFrame").css({height: Math.max(230, rows.length * 56 + 90) + "px", minWidth: "760px"});
        const labels = { id: "projectStatusCounts", afterDatasetsDraw(chart) {
            const ctx = chart.ctx; ctx.save(); ctx.font = "600 12px sans-serif"; ctx.textBaseline = "middle";
            rows.forEach((p,j) => {
                let end = chart.scales.x.getPixelForValue(0); let y = 0;
                chart.data.datasets.forEach((dataset,i) => {
                    const bar = chart.getDatasetMeta(i).data[j]; const value = dataset.data[j]; y = bar.y; end = Math.max(end,bar.x);
                    if (!value) return;
                    const text = String(value); const width = Math.abs(bar.x-bar.base);
                    if (width >= ctx.measureText(text).width + 8) { ctx.fillStyle = dataset.backgroundColor; const rgb = ctx.fillStyle.match(/^#([0-9a-f]{6})$/i); const n = rgb ? parseInt(rgb[1],16) : 0; const light = ((n>>16)*299+((n>>8)&255)*587+(n&255)*114)/1000; ctx.fillStyle = light > 145 ? ink : color("--company-white"); ctx.textAlign = "center"; ctx.fillText(text,(bar.x+bar.base)/2,y); }
                });
                ctx.fillStyle = ink; ctx.textAlign = "left"; ctx.fillText(String(total(p)),end+8,y);
                const small = chart.data.datasets.map((d,i) => ({d,bar:chart.getDatasetMeta(i).data[j]})).filter(({d,bar}) => d.data[j] > 0 && Math.abs(bar.x-bar.base) < ctx.measureText(String(d.data[j])).width+8);
                if (small.length) { ctx.font = "11px sans-serif"; ctx.fillText(small.map(({d}) => `${d.label}: ${d.data[j]}`).join(" · "),chart.chartArea.left,y+19); ctx.font = "600 12px sans-serif"; }
            }); ctx.restore();
        }};
        this.charts.projectStatus = new Chart(canvas,{type:"bar",data:{labels:rows.map(p=>p.projectName),datasets:visible.map(([k,label,token])=>({label,data:rows.map(p=>count(p,k)),backgroundColor:color(token),maxBarThickness:24}))},plugins:[labels],options:{indexAxis:"y",responsive:true,maintainAspectRatio:false,animation:false,layout:{padding:{right:42,top:8,bottom:8}},scales:{x:{stacked:true,beginAtZero:true,grace:"12%",ticks:{precision:0,color:ink}},y:{stacked:true,grid:{display:false},ticks:{autoSkip:false,color:ink}}},plugins:{legend:{position:"bottom",onClick:()=>{},labels:{usePointStyle:true,padding:20,color:ink}},tooltip:{mode:"index",intersect:false,callbacks:{label:c=>`${c.dataset.label}: ${c.raw}`,footer:items=>`Total: ${total(rows[items[0].dataIndex])}`}}}}});
    },

    renderMonthly: function (source = this.data) {
        if (!source) return;
        const projectId = this.filters.projectId;
        const rows = (source.workstreamTrends || []).filter(row => projectId ? String(row.appId) === String(projectId) : row.appId === null).sort((a,b) => (a.year * 12 + a.month) - (b.year * 12 + b.month));
        const streams = [["tasks","monthlyTasksCompleted","Tasks","--company-chart-sapphire"],["bugs","monthlyBugsCompleted","Bugs & Enhancements","--company-chart-tangerine"],["tasks","monthlyBackendCorrectionsCompleted","Manual Backend Corrections","--company-chart-purple"]].filter(s => !this.filters.workstream || s[0] === this.filters.workstream);
        const canvas = document.getElementById("monthlyChart");
        if (!canvas) return;
        if (this.charts.monthly) { this.charts.monthly.destroy(); this.charts.monthly = null; }
        const reason = this.filters.status && this.filters.status !== "completed" ? "Select All Statuses or Completed to view monthly completions." : !streams.length ? "Monthly completion summary covers Tasks and Bugs & Enhancements only." : !rows.length ? "No monthly data available." : typeof Chart === "undefined" ? "Chart library unavailable." : "";
        $("#monthlyScroll").prop("hidden",Boolean(reason)); $("#monthlyEmpty").prop("hidden",!reason).text(reason);
        if (reason) return;
        const styles = getComputedStyle(document.documentElement);
        const color = token => styles.getPropertyValue(token).trim();
        const ink = color("--company-warm-gray");
        $("#monthlyChartFrame").css("min-width",Math.max(560,rows.length * (streams.length * 29 + 20)) + "px");
        const labels = { id: "monthlyCounts", afterDatasetsDraw(chart) {
            const ctx = chart.ctx; ctx.save(); ctx.fillStyle = ink; ctx.font = "600 12px sans-serif"; ctx.textAlign = "center"; ctx.textBaseline = "bottom";
            chart.data.datasets.forEach((dataset,i) => { if (!chart.isDatasetVisible(i)) return; chart.getDatasetMeta(i).data.forEach((bar,j) => ctx.fillText(String(dataset.data[j]),bar.x,bar.y-4)); }); ctx.restore();
        }};
        this.charts.monthly = new Chart(canvas,{type:"bar",data:{labels:rows.map(row=>new Date(row.year,row.month-1,1).toLocaleDateString("en-US",{month:"short",year:"numeric"})),datasets:streams.map(([key,field,label,token])=>({label,data:rows.map(row=>Number(row[field]) || 0),backgroundColor:color(token),borderRadius:3,maxBarThickness:44}))},plugins:[labels],options:{responsive:true,maintainAspectRatio:false,animation:false,layout:{padding:{top:22,right:12,left:4,bottom:4}},scales:{x:{grid:{display:false},ticks:{autoSkip:false,maxRotation:0,color:ink}},y:{beginAtZero:true,grace:"12%",ticks:{precision:0,color:ink}}},plugins:{legend:{position:"bottom",align:"center",onClick:()=>{},labels:{usePointStyle:true,boxWidth:9,padding:20,color:ink}},tooltip:{callbacks:{label:c=>`${c.dataset.label}: ${c.raw}`}}}}});
    },

    renderWorkstreams: function (source = this.data) {
        if (!source) return;
        const streams = [
            { key: "features", total: "featuresEpics", field: "featuresEpicsCompleted", label: "Features & Epics", color: "#E4780C" },
            { key: "modules", total: "technicalModules", field: "technicalModulesCompleted", label: "Technical Modules", color: "#15A796" },
            { key: "tasks", total: "tasks", field: "tasksCompleted", label: "Tasks", color: "#095F87" },
            { key: "bugs", total: "bugsEnhancements", field: "bugsEnhancementsCompleted", label: "Bugs & Enhancements", color: "#D71515" }
        ];
        const projectId = this.filters.projectId;
        const scope = (source.workstreamTrends || []).filter(row => projectId ? String(row.appId) === String(projectId) : row.appId === null);
        scope.sort((a, b) => (a.year * 12 + a.month) - (b.year * 12 + b.month));
        const latest = scope[scope.length - 1];
        const period = $("#workstreamTrendPeriod").val() || "6";
        const rows = period === "ytd" ? scope.filter(row => latest && row.year === latest.year) : scope.slice(-Number(period));
        const selected = streams.filter(stream => !this.filters.workstream || stream.key === this.filters.workstream);
        const statusExcluded = this.filters.status && this.filters.status !== "completed";
        const totals = projectId ? (source.projectBreakdown || []).find(project => String(project.projectId) === String(projectId)) || {} : source.totals || {};
        const summaries = selected.map(stream => {
            const item = totals[stream.total] || {};
            const completed = Number(item.completed) || 0;
            const total = Number(item.total) || 0;
            const percentage = total > 0 ? Math.round(completed / total * 100) : 0;
            return `<div class="dashboard-trend-summary" style="--trend-color:${stream.color}">
                <div class="dashboard-trend-summary-title">${stream.label}</div>
                <div class="dashboard-trend-summary-value"><strong>${completed}</strong><span>of ${total} completed</span><b>${percentage}%</b></div>
                <div class="dashboard-trend-track"><span style="width:${Math.min(100, percentage)}%"></span></div>
            </div>`;
        });
        $("#workstreamTrendSummaries").html(statusExcluded ? "" : summaries.join(""));
        const coverage = latest && latest.totalCompletedItems > 0 ? (latest.validCompletionDates / latest.totalCompletedItems * 100).toFixed(2) + "%" : "N/A";
        $("#workstreamTrendCoverage").text(statusExcluded ? "Completion trends are available for All Statuses or Completed." : latest ? `Current scope date coverage: ${coverage}. ${latest.missingCompletionDates} missing and ${latest.futureCompletionDates} future completion dates excluded. Summary cards show current totals, regardless of period.` : "Historical data unavailable.");
        const canvas = document.getElementById("workstreamTrendChart");
        const empty = document.getElementById("workstreamTrendEmpty");
        if (!canvas || !empty) return;
        if (this.charts.workstreamTrend) {
            this.charts.workstreamTrend.destroy();
            this.charts.workstreamTrend = null;
        }
        const unavailable = !rows.length || Boolean(statusExcluded) || typeof Chart === "undefined";
        canvas.hidden = unavailable;
        empty.hidden = !unavailable;
        empty.textContent = statusExcluded ? "Select All Statuses or Completed to view delivery trends." : typeof Chart === "undefined" ? "Chart library unavailable." : "No historical completion data available.";
        if (unavailable) return;
        const labels = rows.map(row => new Date(row.year, row.month - 1, 1).toLocaleDateString("en-US", { month: "short", year: "numeric" }));
        this.charts.workstreamTrend = new Chart(canvas, {
            type: "line",
            data: { labels, datasets: selected.map(stream => ({ label: stream.label, data: rows.map(row => Number(row[stream.field]) || 0), borderColor: stream.color, backgroundColor: stream.color, borderWidth: 2, pointRadius: 3, pointHoverRadius: 5, tension: 0, fill: false })) },
            options: {
                responsive: true, maintainAspectRatio: false,
                interaction: { mode: "index", intersect: false },
                scales: { y: { beginAtZero: true, ticks: { precision: 0 } }, x: { grid: { display: false } } },
                plugins: { legend: { position: "bottom", labels: { usePointStyle: true, boxWidth: 8 } }, tooltip: { callbacks: { label: context => `${context.dataset.label}: ${context.raw} completed` } } }
            }
        });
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
                    "Pending workstream items"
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
                    "Pending feature items"
            },
            {
                color: "purple",
                icon: "bi-flask",
                value: Number(this.data.overallStatus?.uat) || 0,
                title: "Items currently in UAT",
                description:
                    "Awaiting validation"
            }
        ];

        if (largestProject && Number(largestProject.totalItems) > 0) {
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