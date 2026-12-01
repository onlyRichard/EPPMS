$(function () {
    const $form = $("#taskForm"), drawer = bootstrap.Offcanvas.getOrCreateInstance(document.getElementById("taskDrawer"));
    const $search = $("#taskSearch");
    let mode = "create", pending = false, lookupVersion = 0, openVersion = 0;
    const token = $("#taskToken input[name='__RequestVerificationToken']").val();
    toastr.options = { closeButton: true, progressBar: true, newestOnTop: true, positionClass: "toast-top-right", preventDuplicates: true, timeOut: 3000 };
    const notificationKey = "eppms.tasks.notification";
    const notification = sessionStorage.getItem(notificationKey);
    if (notification) {
        sessionStorage.removeItem(notificationKey);
        toastr.success(notification);
    }

    function reloadWithSuccess(message) {
        sessionStorage.setItem(notificationKey, message);
        location.reload();
    }

    const get = (handler, data) => $.getJSON(window.location.pathname, { handler, ...data });
    const post = (handler, data) => $.ajax({ url: window.location.pathname + "?handler=" + handler, method: "POST", data: { ...data, __RequestVerificationToken: token } });
    const error = message => $("#taskError").text(message).prop("hidden", false);
    const message = xhr => xhr.responseJSON?.message || "The operation failed. Please try again.";
    const date = value => String(value || "").slice(0, 10);

    function filter() {
        const search = String($search.val() || "").trim().toLowerCase();
        $(".task-card").each(function () {
            this.hidden = !this.textContent.toLowerCase().includes(search);
        });
        $(".task-column").each(function () {
            const count = $(this).find(".task-card:not([hidden])").length;
            $(this).find(".task-count").text(count);
            $(this).find(".task-empty").prop("hidden", count !== 0);
        });
    }

    function dates() {
        const status = Number($("#StatusId").val());
        const assignRequired = status === 2, assign = $("#AssignTo")[0];
        assign.required = assignRequired;
        assign.setCustomValidity(assignRequired && !assign.value.trim() ? "Assign To is required when the task is In Progress." : "");
        $("[data-required-for='AssignTo']").prop("hidden", !assignRequired);
        const startRequired = status === 2 || status === 5 || !!$("#ActualEndDate").val();
        $("#ActualStartDate").prop("required", startRequired);
        $("#ActualEndDate").prop("required", status === 5);
        $("[data-required-for='ActualStartDate']").prop("hidden", !startRequired);
        $("[data-required-for='ActualEndDate']").prop("hidden", status !== 5);
        for (const prefix of ["Estimated", "Actual"]) {
            const start = $("#" + prefix + "StartDate").val(), end = $("#" + prefix + "EndDate")[0];
            end.setCustomValidity(start && end.value && end.value < start ? "End date cannot precede start date." : "");
        }
    }

    async function relationship(selected = "", fallback = "") {
        const version = ++lookupVersion, appId = $("#AppId").val(), source = $("#Source").val();
        $("#featureField,#techField").prop("hidden", true);
        $("#FeatureId,#TechModuleId").empty().prop({ disabled: true, required: false });
        if (!appId || !source) { $("#saveTask").prop("disabled", false); return; }
        const feature = source === "Feature", $select = $(feature ? "#FeatureId" : "#TechModuleId");
        $(feature ? "#featureField" : "#techField").prop("hidden", false);
        $select.append(new Option("Select " + (feature ? "Feature" : "Technical Module"), ""));
        $("#saveTask").prop("disabled", true);
        try {
            const items = await get(feature ? "Features" : "TechnicalModules", { appId });
            if (version !== lookupVersion) return;
            items.forEach(item => $select.append(new Option(item.name, item.id)));
            if (selected && mode === "view" && !$select.find("option").toArray().some(o => o.value === String(selected))) $select.append(new Option(fallback || selected, selected));
            $select.val(String(selected || "")).prop({ disabled: mode === "view", required: mode !== "view" });
            if (selected && !$select.val() && mode !== "view") error("Select a valid relationship for this application.");
        } catch (xhr) {
            if (version === lookupVersion) { error(message(xhr)); toastr.error(message(xhr)); }
        } finally {
            if (version === lookupVersion) $("#saveTask").prop("disabled", false);
        }
    }

    function reset(nextMode) {
        ++lookupVersion; mode = nextMode; $form[0].reset();
        $form.find("input,select,textarea").prop("disabled", false);
        $("#TaskId").prop("disabled", nextMode === "create");
        $("#taskIdField").prop("hidden", nextMode === "create");
        $("#taskError").prop("hidden", true);
        $("#saveTask").prop({ hidden: nextMode === "view", disabled: false }).text(nextMode === "create" ? "Save Task" : "Update Task");
        $("#drawerTitle").text(nextMode === "create" ? "Add Task" : nextMode === "view" ? "View Task" : "Update Task");
        $("#taskDrawerIcon").attr("class", nextMode === "create" ? "bi bi-plus-lg" : nextMode === "view" ? "bi bi-eye" : "bi bi-pencil-square");
        $("#taskDrawerSubtitle").text(nextMode === "create" ? "Create a new task." : nextMode === "view" ? "View task information." : "Update task information.");
        relationship(); dates();
    }

    function add(status) {
        if (pending) return;
        ++openVersion;
        reset("create");
        $("#StatusId").val(status === "0" ? "" : status);
        dates();
        drawer.show();
    }

    async function openTask(id, nextMode, targetStatus) {
        if (pending) return;
        const version = ++openVersion;
        try {
            const task = await get("Details", { taskId: id });
            if (version !== openVersion) return;
            reset(nextMode);
            for (const key of ["TaskId", "AppId", "Title", "Description", "PriorityId", "StatusId", "AssignTo", "Notes"]) $("#" + key).val(task[key[0].toLowerCase() + key.slice(1)] ?? "");
            for (const key of ["EstimatedStartDate", "EstimatedEndDate", "ActualStartDate", "ActualEndDate"]) $("#" + key).val(date(task[key[0].toLowerCase() + key.slice(1)]));
            const hasBoth = !!task.featureId && !!task.techModuleId;
            $("#Source").val(hasBoth ? "" : task.featureId ? "Feature" : task.techModuleId ? "TechnicalModule" : "");
            if (targetStatus) $("#StatusId").val(targetStatus);
            if (hasBoth) error("This task has two existing relationships. Select the correct source before updating.");
            if (nextMode === "view") $form.find("input,select,textarea").prop("disabled", true);
            dates();
            drawer.show();
            await relationship(hasBoth ? "" : task.featureId || task.techModuleId, task.featureTitle || task.techModule);
            dates();
        } catch (xhr) {
            toastr.error(message(xhr));
        }
    }

    $search.on("input", filter);
    $("[data-add]").on("click", function () { add(this.dataset.add); });
    $("#AppId").on("change", function () { $("#Source").val(""); relationship(); });
    $("#Source").on("change", () => relationship());
    $("#AssignTo").on("input change", dates);
    $("#StatusId,#ActualStartDate,#ActualEndDate,#EstimatedStartDate,#EstimatedEndDate").on("change", dates);

    $(".task-card").on("click keydown", function (e) {
        if ($(e.target).closest("button,.dropdown-menu").length || (e.type === "keydown" && e.key !== "Enter")) return;
        openTask(this.dataset.taskId, "edit");
    });

    $("[data-action]").on("click", async function (e) {
        e.stopPropagation();
        const id = $(this).closest(".task-card").data("task-id"), action = this.dataset.action;
        if (action !== "delete") { openTask(id, action); return; }
        if (pending || !window.confirm("Delete task #" + id + "?")) return;
        pending = true;
        try {
            const response = await post("Delete", { taskId: id });
            reloadWithSuccess(response.message || "Task deleted successfully.");
        } catch (xhr) {
            toastr.error(message(xhr));
            pending = false;
        }
    });

    $form.on("submit", async function (e) {
        e.preventDefault(); dates();
        if (pending || mode === "view" || !this.reportValidity()) return;
        if (!$("#FeatureId").val() && !$("#TechModuleId").val()) {
            error("Select a Feature or Technical Module.");
            toastr.warning("Select a Feature or Technical Module.");
            return;
        }
        pending = true;
        $("#saveTask").prop("disabled", true);
        $("#taskError").prop("hidden", true);
        const data = Object.fromEntries($form.serializeArray().map(item => [item.name, item.value]));
        data.AssignTo = (data.AssignTo || "").trim();
        try {
            const response = await post(mode === "create" ? "Create" : "Update", data);
            reloadWithSuccess(response.message || (mode === "create" ? "Task created successfully." : "Task updated successfully."));
        } catch (xhr) {
            error(message(xhr));
            toastr.error(message(xhr));
            pending = false;
            $("#saveTask").prop("disabled", false);
        }
    });

    $(".task-card").on("dragstart", function (e) {
        if (pending) { e.preventDefault(); return; }
        e.originalEvent.dataTransfer.setData("text/plain", this.dataset.taskId);
        $(this).addClass("dragging");
    });

    $(".task-card").on("dragend", function () {
        $(this).removeClass("dragging");
        $(".task-column-body").removeClass("drag-over");
    });

    $(".task-column-body").on("dragover", function (e) {
        e.preventDefault();
        $(this).addClass("drag-over");
    }).on("dragleave dragend", function () {
        $(this).removeClass("drag-over");
    }).on("drop", async function (e) {
        e.preventDefault();
        $(".task-column-body").removeClass("drag-over");
        const id = e.originalEvent.dataTransfer.getData("text/plain"), status = Number(this.dataset.status);
        const card = $(".task-card").filter(function () { return this.dataset.taskId === id; })[0];
        if (!card || pending || Number(card.dataset.status) === status) return;
        const missing = [];
        if (status === 2 && card.dataset.assigned !== "true") missing.push("Assign To");
        if ((status === 2 || status === 5) && !card.dataset.start) missing.push("Actual Start Date");
        if (status === 5 && !card.dataset.end) missing.push("Actual End Date");
        if (missing.length) {
            toastr.warning(missing.join(" and ") + (missing.length === 1 ? " is required." : " are required."));
            openTask(id, "edit", String(status));
            return;
        }
        pending = true;
        try {
            const response = await post("UpdateStatus", { taskId: id, statusId: status });
            reloadWithSuccess(response.message || "Task status updated successfully.");
        } catch (xhr) {
            toastr.error(message(xhr));
            pending = false;
        }
    });

    $("#taskDrawer").on("hide.bs.offcanvas", function (e) {
        if (pending) { e.preventDefault(); return; }
        ++openVersion; ++lookupVersion;
    }).on("hidden.bs.offcanvas", function () {
        reset("create");
    }).on("shown.bs.offcanvas", function () {
        $(this).find(".offcanvas-body").scrollTop(0);
    });

    filter();
});