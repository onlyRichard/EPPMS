$(function () {
    const $form = $("#bugForm"), $menu = $("#bugMenu").appendTo("body"), $save = $("#saveBug");
    const drawer = bootstrap.Offcanvas.getOrCreateInstance(document.getElementById("bugDrawer"));
    const modal = bootstrap.Modal.getOrCreateInstance(document.getElementById("deleteBugModal"));
    const token = $("#bugToken input[name='__RequestVerificationToken']").val();
    let mode = "create", selectedId = null, deleteId = null, anchor = null, busy = false, version = 0;
    const notificationKey = "eppms.bug.notification";
    if (window.toastr) {
        const note = sessionStorage.getItem(notificationKey);
        if (note) { sessionStorage.removeItem(notificationKey); toastr.success(note); }
    }
    const post = (handler, data) => $.ajax({ url: location.pathname + "?handler=" + handler, method: "POST", data: { ...data, __RequestVerificationToken: token } });
    const message = xhr => [xhr.responseJSON?.message || "The operation failed. Please try again.", ...Object.values(xhr.responseJSON?.errors || {}).flat()].join("\n");
    const error = text => $("#bugError").text(text).prop("hidden", !text);

    function success(text) {
        sessionStorage.setItem(notificationKey, text);
        location.reload();
    }

    function closeMenu() {
        $menu.prop("hidden", true);
        if (anchor) $(anchor).attr("aria-expanded", "false");
        anchor = null;
    }

    /* DataTable Initialization */
    const table = $("#bugTable").DataTable({
        pageLength: 10,
        lengthMenu: [10, 20, 30, 50, 100],
        paging: true,
        lengthChange: true,
        ordering: true,
        searching: true,
        info: false,
        autoWidth: false,
        responsive: true,
        columnDefs: [
            { targets: -1, orderable: false, searchable: false, responsivePriority: 1 },
            { targets: 0, responsivePriority: 2 }
        ],
        language: {
            search: "Search:",
            searchPlaceholder: "Search bugs...",
            lengthMenu: "Show _MENU_ entries",
            emptyTable: "No bugs or enhancements available.",
            zeroRecords: "No matching bugs or enhancements found."
        },
        drawCallback: function () { closeMenu(); }
    });

    /* Floating Action Menu */
    $(document).on("click", ".bug-menu-toggle", function () {
        if (anchor === this) { closeMenu(); return; }
        closeMenu();
        anchor = this;
        selectedId = this.dataset.id;
        $(this).attr("aria-expanded", "true");
        $menu.prop("hidden", false);
        const r = this.getBoundingClientRect(), w = $menu.outerWidth(), h = $menu.outerHeight();
        $menu.css({ left: Math.max(8, Math.min(r.right - w, innerWidth - w - 8)), top: Math.max(8, r.bottom + h + 8 <= innerHeight ? r.bottom + 4 : r.top - h - 4) });
    });
    $(document).on("click", e => { if (!$(e.target).closest("#bugMenu,.bug-menu-toggle").length) closeMenu(); });
    $(document).on("keydown", e => {
        if (e.key === "Escape" && anchor) { const previous = anchor; closeMenu(); previous.focus(); }
    });
    window.addEventListener("scroll", closeMenu, true);
    $(window).on("resize", closeMenu);

    /* Conditional Validation */
    function conditional() {
        const status = Number($("#StatusId").val()), start = $("#StartDate")[0], end = $("#EndDate")[0], assigned = $("#AssignedTo")[0];
        assigned.required = status === 2;
        start.required = status === 2 || status === 5 || !!end.value;
        end.required = status === 5;
        assigned.setCustomValidity(assigned.required && !assigned.value.trim() ? "Assigned To is required for In Progress." : "");
        end.setCustomValidity(start.value && end.value && end.value < start.value ? "End Date cannot precede Start Date." : "");
        for (const field of [assigned, start, end]) $("[data-required-for='" + field.id + "']").prop("hidden", !field.required || mode === "view");
    }

    /* Configure Drawer */
    function configure(next) {
        mode = next;
        $form[0].reset();
        error("");
        $form.find("[data-legacy]").remove();
        $form.find(":input").prop("disabled", next === "view");
        $("#BugId").prop("disabled", next !== "update");
        $("#bugIdGroup").prop("hidden", next === "create");
        $("#bugDrawerTitle").text(next === "create" ? "Add Bug" : next === "view" ? "View Bug" : "Update Bug");
        $("#bugDrawerIcon").attr("class", next === "create" ? "bi bi-plus-lg" : next === "view" ? "bi bi-eye" : "bi bi-pencil-square");
        $("#bugDrawerSubtitle").text(next === "create" ? "Create a new bug." : next === "view" ? "View bug information." : "Update bug information.");
        $("#closeBug").text(next === "view" ? "Close" : "Cancel");
        $save.prop("hidden", next === "view").prop("disabled", next !== "create");
        $("#saveBugLabel").text(next === "update" ? "Update Bug" : "Save Bug");
        conditional(); syncBadges();
    }

    /* Open Drawer */
    async function open(next, id) {
        if (busy) return;
        const current = ++version;
        configure(next);
        drawer.show();
        if (next === "create") return;
        try {
            const item = await $.getJSON(location.pathname, { handler: "Details", id });
            if (current !== version) return;
            $form.find("[name]").each(function () {
                const key = this.name[0].toLowerCase() + this.name.slice(1), value = item[key] ?? "";
                if (this.tagName === "SELECT" && value !== "" && !Array.from(this.options).some(o => o.value === String(value))) {
                    const option = new Option(String(value), String(value));
                    option.dataset.legacy = "true";
                    option.disabled = true;
                    this.add(option);
                }
                this.value = this.type === "date" ? String(value).slice(0, 10) : String(value);
            });
            conditional(); syncBadges();
            $save.prop("disabled", false);
        } catch (xhr) {
            if (current === version) error(message(xhr));
        }
    }

    /* Add / View Bug */
    $("#newBug").on("click", () => open("create"));
    $(document).on("click", "[data-action='view']", function () { open("view", this.dataset.id); });

    /* Action Menu Events */
    $menu.on("click", "[data-menu]", function () {
        const id = selectedId, action = this.dataset.menu;
        closeMenu();
        if (busy) return;
        if (action === "delete") {
            deleteId = id;
            $("#deleteBugId").text(id);
            modal.show();
        } else {
            open(action, id);
        }
    });
    $form.on("input change", conditional);

    /* Create / Update Bug */
    $form.on("submit", async function (e) {
        e.preventDefault();
        if (busy || mode === "view" || $save.prop("disabled")) return;
        conditional();
        if (!this.reportValidity()) return;
        for (const field of ["BugTitle", "Description"]) {
            if (!$("#" + field).val().trim()) { error(field + " is required."); return; }
        }
        const data = Object.fromEntries($form.serializeArray().map(x => [x.name, x.value]));
        busy = true;
        $save.prop("disabled", true);
        error("");
        try {
            const result = await post(mode === "create" ? "Create" : "Update", data);
            if (!result.success) { error(result.message); return; }
            success(result.message);
        } catch (xhr) {
            error(message(xhr));
        } finally {
            busy = false;
            $save.prop("disabled", false);
        }
    });

    /* Delete Bug */
    $("#confirmDelete").on("click", async function () {
        if (busy || !deleteId) return;
        busy = true;
        $(this).prop("disabled", true);
        try {
            const result = await post("Delete", { bugId: deleteId });
            if (!result.success) throw { responseJSON: result };
            success(result.message);
        } catch (xhr) {
            if (window.toastr) toastr.error(message(xhr));
            else alert(message(xhr));
        } finally {
            busy = false;
            $(this).prop("disabled", false);
        }
    });

    /* Drawer Events */
    $("#bugDrawer").on("hide.bs.offcanvas", e => {
        if (busy) e.preventDefault();
        else version++;
    }).on("shown.bs.offcanvas hidden.bs.offcanvas", () => {
        table.columns.adjust();
        if (table.responsive) table.responsive.recalc();
        closeMenu();
    });

    /* Delete Modal Events */
    $("#deleteBugModal").on("hide.bs.modal", e => { if (busy) e.preventDefault(); });

    // Features & Epics dropdown markup and badge palette; native fields retain validation.
    const enhanced = new Map();
    const statusIcons = {
            feature: 'bi-box',
            epic: 'bi-layers',
            idea: 'bi-lightbulb',
            completed: 'bi-check-circle',
            approved: 'bi-check-circle',
            pipeline: 'bi-clock',
            'in-progress': 'bi-exclamation-triangle',
            uat: 'bi-hourglass-split',
            'for-review': 'bi-hourglass-split',
            cancelled: 'bi-x-circle',
            rejected: 'bi-x-circle',
            pending: 'bi-clock'
        };
    function badge($select, $option) {
        const prefix = $select.attr('data-feature-dropdown') === 'PriorityId' ? 'priority' : 'status';
        const k = String($option.text() || '').trim().toLowerCase().replace(/\s+/g, '-').replace(/[^a-z0-9-]/g, '');
        const $badge = $('<span>').addClass(`feature-${prefix}-badge ${prefix}-${k}`).text($option.text().trim());
        if (prefix !== 'priority') $badge.prepend($('<i>').addClass(`bi ${statusIcons[k] || 'bi-circle'}`).attr('aria-hidden', 'true'));
        return $badge;
    }
    function syncBadges() {
        enhanced.forEach((e, select) => {
            const $select = $(select), $option = $select.find('option:selected');
            e.$label.empty();
            if ($option.val()) e.$label.append(badge($select, $option));
            else e.$label.text($option.text() || select.options[0]?.text || 'Select an option');
            e.$list.find('.feature-dropdown-option').each(function () {
                const active = $(this).attr('data-value') === $select.val();
                $(this).toggleClass('active', active).attr('aria-pressed', String(active));
            });
            e.$toggle.prop('disabled', select.disabled);
            if (select.validity.valid) e.$toggle.removeClass('is-invalid').removeAttr('aria-invalid');
        });
    }
    $form.find('select[data-feature-dropdown]').each(function () {
        const select = this, $select = $(this);
        const $wrap = $('<div>').addClass('dropdown feature-custom-dropdown');
        const $toggle = $('<button>', {type:'button', id:select.id+'Toggle', class:'feature-dropdown-toggle dropdown-toggle', 'data-bs-toggle':'dropdown', 'aria-expanded':'false'});
        const $label = $('<span>').appendTo($toggle), $list = $('<div>').addClass('dropdown-menu');
        $select.find('option').filter(function () { return this.value && !this.disabled; }).each(function () {
            const $option = $(this);
            $('<button>', {type:'button', class:'dropdown-item feature-dropdown-option', 'data-value':$option.val()}).append(badge($select,$option), $('<i>').addClass('bi bi-check-lg feature-option-check').attr('aria-hidden','true')).appendTo($list);
        });
        if (!$list.children().length) $list.append($('<span>').addClass('dropdown-item-text').text('No options available.'));
        $list.on('click','.feature-dropdown-option',function () {
            if (mode === 'view' || select.disabled) return;
            $select.val($(this).attr('data-value')).trigger('change');
            bootstrap.Dropdown.getOrCreateInstance($toggle[0]).hide(); $toggle.trigger('focus');
        });
        $wrap.append($toggle,$list).insertAfter($select);
        $select.addClass('visually-hidden').attr('tabindex','-1');
        $form.find('label').filter(function () { return $(this).attr('for') === select.id; }).attr('for',$toggle.attr('id'));
        enhanced.set(select, {$toggle,$label,$list});
        $select.on('change',syncBadges);
        select.addEventListener('invalid', event => { event.preventDefault(); $toggle.addClass('is-invalid').attr('aria-invalid','true'); if (!$form[0].querySelector(':invalid') || $form[0].querySelector(':invalid') === select) $toggle.trigger('focus'); });
    });
    syncBadges();
});
