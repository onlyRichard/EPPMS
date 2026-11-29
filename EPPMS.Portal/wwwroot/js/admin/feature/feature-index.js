/* EPPMS Features & Epics — jQuery frontend */
(function ($) {
    'use strict';
    $(function () {
        const $page = $('#featuresPage');
        if (!$page.length || $page.data('initialized')) return;
        $page.data('initialized', true);
        const $form = $('#featureForm'), $drawer = $('#featureDrawer');
        const drawer = bootstrap.Offcanvas.getOrCreateInstance($drawer[0]);
        const modal = bootstrap.Modal.getOrCreateInstance($('#deleteFeatureModal')[0]);
        const $menu = $('#featureMenu').appendTo('body');
        const $save = $('#btnSaveFeature'), $error = $('#drawerError'), $id = $('#featureId');
        const enhanced = new Map();
        let selectedId = null, $anchor = $(), loading = false, saving = false, version = 0, detailsRequest;
        const types = { RequestTypeId: ['type', 'feature-type-badge'], PriorityId: ['priority', 'feature-priority-badge'], ApprovalStatusId: ['approval', 'feature-approval-badge'], StatusId: ['status', 'feature-status-badge'] };
        const icons = { feature: 'bi-box', epic: 'bi-layers', idea: 'bi-lightbulb', completed: 'bi-check-circle', approved: 'bi-check-circle', pipeline: 'bi-hourglass-split', 'in-progress': 'bi-play-circle', uat: 'bi-clipboard-check', tbd: 'bi-question-circle', 'for-review': 'bi-hourglass-split', cancelled: 'bi-x-circle', rejected: 'bi-x-circle', pending: 'bi-clock' };
        if (window.toastr) $.extend(toastr.options, { closeButton: true, progressBar: true, newestOnTop: true, positionClass: 'toast-top-right', preventDuplicates: true, timeOut: 3000 });
        function notify(type, message) { if (window.toastr) toastr[type](message); }
        function key(value) { return String(value || '').trim().toLowerCase().replace(/\s+/g, '-').replace(/[^a-z0-9-]/g, ''); }
        function fields() { return $form.find('[name^="Feature."]'); }
        function badge($select, $option) {
            const [prefix, cls] = types[$select.attr('data-feature-dropdown')];
            const k = key($option.text());
            const $badge = $('<span>').addClass(`${cls} ${prefix}-${k}`).text($option.text().trim());
            if (prefix !== 'priority') $badge.prepend($('<i>').addClass(`bi ${icons[k] || 'bi-circle'}`).attr('aria-hidden', 'true'));
            return $badge;
        }
        function validation($field, message = '') {
            const custom = enhanced.get($field[0]);
            const $target = custom ? custom.$toggle : $field;
            $target.toggleClass('is-invalid', !!message);
            if (message) $target.attr('aria-invalid', 'true'); else $target.removeAttr('aria-invalid');
            $form.find('[data-valmsg-for]').filter(function () { return $(this).attr('data-valmsg-for') === $field.attr('name'); })
                .text(message).toggleClass('field-validation-error', !!message).toggleClass('field-validation-valid', !message);
        }
        function sync($select) {
            const e = enhanced.get($select[0]); if (!e) return;
            const $option = $select.find('option:selected');
            e.$label.empty();
            if ($option.val()) e.$label.append(badge($select, $option)); else e.$label.text($option.text() || 'Select an option');
            e.$list.find('.feature-dropdown-option').each(function () {
                const active = $(this).attr('data-value') === $select.val();
                $(this).toggleClass('active', active).attr('aria-pressed', String(active));
            });
        }
        function enhance($select) {
            if (!types[$select.attr('data-feature-dropdown')]) return;
            const $wrap = $('<div>').addClass('dropdown feature-custom-dropdown');
            const $toggle = $('<button>', { type: 'button', id: $select.attr('id') + 'Toggle', class: 'feature-dropdown-toggle dropdown-toggle', 'data-bs-toggle': 'dropdown', 'aria-expanded': 'false' });
            const $label = $('<span>').appendTo($toggle), $list = $('<div>').addClass('dropdown-menu');
            $select.find('option').filter(function () { return this.value && !this.disabled; }).each(function () {
                const $option = $(this);
                $('<button>', { type: 'button', class: 'dropdown-item feature-dropdown-option', 'data-value': $option.val() })
                    .append(badge($select, $option), $('<i>').addClass('bi bi-check-lg feature-option-check').attr('aria-hidden', 'true')).appendTo($list);
            });
            if (!$list.children().length) $list.append($('<span>').addClass('dropdown-item-text').text('No options available.'));
            $list.on('click', '.feature-dropdown-option', function () {
                $select.val($(this).attr('data-value')).trigger('change');
                bootstrap.Dropdown.getOrCreateInstance($toggle[0]).hide(); $toggle.trigger('focus');
            });
            $wrap.append($toggle, $list).insertAfter($select); $select.prop('hidden', true);
            $form.find('label').filter(function () { return $(this).attr('for') === $select.attr('id'); }).attr('for', $toggle.attr('id'));
            enhanced.set($select[0], { $toggle, $label, $list }); sync($select);
        }
        $form.find('select[data-feature-dropdown]').each(function () { enhance($(this)); });
        $form.prop('noValidate', true);
        function clearErrors() { $error.prop('hidden', true).empty(); fields().each(function () { validation($(this)); }); }
        function showError(message) { $error.text(message).prop('hidden', false); }
        function busy() { $save.prop('disabled', loading || saving); $form.attr('aria-busy', String(loading || saving)); }
        function closeMenu() { $menu.prop('hidden', true); $anchor.attr('aria-expanded', 'false'); $anchor = $(); selectedId = null; }
        function openMenu($button) {
            if ($anchor[0] === $button[0] && !$menu.prop('hidden')) { closeMenu(); return; }
            closeMenu(); selectedId = $button.attr('data-id'); $anchor = $button;
            $menu.prop('hidden', false); $button.attr('aria-expanded', 'true');
            const r = $button[0].getBoundingClientRect(), w = $menu.outerWidth(), h = $menu.outerHeight();
            $menu.css({ left: Math.max(8, Math.min(r.right - w, window.innerWidth - w - 8)), top: Math.max(8, r.bottom + h + 8 <= window.innerHeight ? r.bottom + 4 : r.top - h - 4) });
        }
        $(document).on('click.featureIndex', function (e) {
            const $button = $(e.target).closest('.feature-action-button');
            if ($button.length && $.contains($page[0], $button[0])) { openMenu($button); return; }
            if (!$(e.target).closest('#featureMenu').length) closeMenu();
        }).on('keydown.featureIndex', function (e) {
            if (e.key === 'Escape' && !$menu.prop('hidden')) { const $previous = $anchor; closeMenu(); $previous.trigger('focus'); }
        });
        $(window).on('resize.featureIndex scroll.featureIndex', closeMenu);
        // Native capture is necessary for scroll events on nested containers.
        window.addEventListener('scroll', closeMenu, true);
        function cancelDetails() { version++; if (detailsRequest) { detailsRequest.abort(); detailsRequest = null; } loading = false; }
        function configure(mode) {
            cancelDetails(); $form[0].reset(); clearErrors();
            const create = mode === 'create';
            $id.prop('disabled', create); $('#featureIdGroup').prop('hidden', create);
            $('#drawerTitle').text(create ? 'Add Feature' : 'Update Feature');
            $('#drawerSubtitle').text(create ? 'Enter feature or epic information.' : 'Update feature or epic information.');
            $('#drawerIcon').attr('class', create ? 'bi bi-plus-lg' : 'bi bi-pencil-square');
            $('#drawerSubmitLabel').text(create ? 'Save Feature' : 'Update Feature');
            $form.attr('action', $form.attr(create ? 'data-create-url' : 'data-update-url'));
            enhanced.forEach((_, select) => sync($(select))); busy();
        }
        function populate(item) {
            const values = new Map(Object.entries(item).map(([k, v]) => [k.toLowerCase(), v]));
            fields().each(function () {
                const $field = $(this), name = this.name.split('.')[1].toLowerCase();
                let value = values.get(name) ?? '';
                if (this.type === 'date') value = String(value).slice(0, 10);
                $field.val(value); sync($field);
            });
        }
        $('#btnNewFeature').on('click', function () { if (saving) return; closeMenu(); configure('create'); drawer.show(); });
        $('#btnEditFeature').on('click', function () {
            const id = selectedId; closeMenu(); if (!id || saving) return;
            configure('update'); $id.val(id); loading = true; busy(); drawer.show();
            const current = version;
            detailsRequest = $.ajax({ url: $form.attr('data-details-url'), method: 'GET', data: { id }, dataType: 'json', cache: false })
                .done(function (item) { if (current !== version) return; populate(item); $id.val(id); loading = false; busy(); })
                .fail(function (xhr, status) { if (current !== version || status === 'abort') return; showError(xhr.responseJSON?.message || 'Unable to load feature details.'); })
                .always(function () { if (current === version) detailsRequest = null; });
        });
        $drawer.on('hide.bs.offcanvas', function (e) { if (saving) { e.preventDefault(); return; } cancelDetails(); busy(); });
        $form.on('input change', '[name^="Feature."]', function (e) { if (e.type === 'change') sync($(this)); validation($(this)); });
        function validate() {
            let $first = $();
            fields().filter(':enabled').each(function () {
                let message = '';
                if (this.required && !String($(this).val() ?? '').trim()) message = 'This field is required.';
                else if (this.validity && !this.validity.valid) message = this.validationMessage;
                if (message) { validation($(this), message); if (!$first.length) $first = enhanced.get(this)?.$toggle || $(this); }
            });
            if ($first.length) { $first.trigger('focus'); notify('warning', 'Please complete all required fields.'); return false; }
            return true;
        }
        function saveError(result) {
            if (result.errors && typeof result.errors === 'object') $.each(result.errors, function (name, messages) {
                const normalized = name.toLowerCase();
                const $field = fields().filter(function () { const n = this.name.toLowerCase(); return n === normalized || n === 'feature.' + normalized; }).first();
                if ($field.length) validation($field, Array.isArray(messages) ? messages.join(' ') : String(messages));
            });
            const message = result.message || 'Unable to save feature. Please review the form.';
            showError(message); notify('error', message);
        }
        $form.on('submit', function (e) {
            e.preventDefault(); if (saving || loading) return; clearErrors(); if (!validate()) return;
            saving = true; busy();
            $.ajax({ url: $form.attr('action'), method: 'POST', data: new FormData(this), processData: false, contentType: false, dataType: 'json' })
                .done(function (result) { if (result.success !== true) { saveError(result); return; } notify('success', result.message || 'Feature saved successfully.'); window.location.reload(); })
                .fail(function (xhr) { saveError(xhr.responseJSON || { message: 'Unable to save feature. Please try again.' }); })
                .always(function () { saving = false; busy(); });
        });
        $('#btnDeleteFeature').on('click', function () { const id = selectedId; closeMenu(); if (!id || saving) return; $('#deleteFeatureId').val(id); modal.show(); });
        $('#deleteForm').on('submit', function (e) { const $button = $('#btnConfirmDelete'); if ($button.prop('disabled') || !$('#deleteFeatureId').val()) { e.preventDefault(); return; } $button.prop('disabled', true); });
        /* ===========================================================
    DATATABLE INITIALIZATION
 =========================================================== */

        if ($.fn.DataTable) {

            const table = $('#featureTable').DataTable({

                pageLength: 10,

                lengthMenu: [10, 20, 30, 50, 100],

                lengthChange: true,

                ordering: true,

                searching: true,

                info: false,

                responsive: true,

                autoWidth: false,

                columnDefs: [
                    {
                        targets: -1,
                        orderable: false,
                        searchable: false,
                        responsivePriority: 1
                    },
                    {
                        targets: 1,
                        responsivePriority: 2
                    }
                ]
            });

            /* Update table summary */
            function summary() {
                const p = table.page.info();
                $('#featureSummary').text(`Showing ${p.recordsDisplay} of ${p.recordsTotal} item(s)`);
                closeMenu();
            }

            /* Adjust DataTable layout */
            function adjustDataTable() {
                table.columns.adjust();
                if (table.responsive) {
                    table.responsive.recalc();
                }
            }

            /* DataTable redraw */
            table.on('draw', summary);
            /* Drawer opening completed */
            $drawer.on('shown.bs.offcanvas', function () {
                adjustDataTable();
            });

            /* Drawer closing completed */
            $drawer.on('hidden.bs.offcanvas', function () {
                adjustDataTable();
            });
            summary();
        }
    });
})(window.jQuery);
