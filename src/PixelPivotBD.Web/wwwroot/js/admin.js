/* ============================================================================
   Pixel Pivot BD — Admin Panel Interactions
   Sidebar, confirm-before-delete, inline toggles, drag-to-reorder, uploads,
   slug generation and live image previews.
   ========================================================================== */

(function ($) {
    'use strict';

    var Admin = {};

    /** Anti-forgery token from any form on the page; every POST here needs it. */
    function token() {
        return $('input[name="__RequestVerificationToken"]').first().val();
    }

    function toast(message, type) {
        var $stack = $('#toastStack');
        if (!$stack.length) return;

        var icon = type === 'error' ? 'bi-exclamation-octagon-fill' : 'bi-check-circle-fill';
        var $toast = $('<div class="toast-msg toast-msg--' + (type || 'success') + '">' +
            '<i class="bi ' + icon + '"></i><span></span></div>');

        $toast.find('span').text(message);
        $stack.append($toast);

        setTimeout(function () {
            $toast.addClass('is-leaving');
            setTimeout(function () { $toast.remove(); }, 320);
        }, 5000);
    }

    Admin.toast = toast;

    // ======================================================================
    // Sidebar (mobile)
    // ======================================================================

    Admin.sidebar = function () {
        var $sidebar = $('#adminSidebar');
        var $backdrop = $('#adminBackdrop');

        function close() {
            $sidebar.removeClass('is-open');
            $backdrop.removeClass('is-open');
        }

        $('#adminSidebarToggle').on('click', function () {
            $sidebar.toggleClass('is-open');
            $backdrop.toggleClass('is-open');
        });

        $backdrop.on('click', close);
        $(document).on('keydown', function (e) { if (e.key === 'Escape') close(); });

        // Keep the active nav item in view on a long sidebar.
        var active = document.querySelector('.admin-nav-link.is-active');
        if (active) active.scrollIntoView({ block: 'center' });
    };

    // ======================================================================
    // Destructive actions — confirm, then POST
    // ======================================================================

    Admin.confirmActions = function () {
        $(document).on('click', '[data-confirm]', function (e) {
            e.preventDefault();

            var $btn = $(this);
            var message = $btn.data('confirm') || 'Are you sure? This cannot be undone.';

            if (!window.confirm(message)) return;

            var $form = $btn.closest('form');
            if ($form.length) { $form.trigger('submit'); return; }

            // Standalone button: submit its data-url as a POST with the CSRF token.
            $.ajax({
                url: $btn.data('url'),
                type: 'POST',
                data: { id: $btn.data('id') },
                headers: { 'X-Requested-With': 'XMLHttpRequest', 'RequestVerificationToken': token() }
            }).done(function (r) {
                if (r && r.success) {
                    toast(r.message || 'Deleted.', 'success');
                    $btn.closest('tr, .media-tile, .admin-card').fadeOut(220, function () { $(this).remove(); });
                } else {
                    toast((r && r.message) || 'The action failed.', 'error');
                }
            }).fail(function () {
                toast('Could not reach the server.', 'error');
            });
        });
    };

    // ======================================================================
    // Inline visibility toggle
    // ======================================================================

    Admin.toggleActive = function () {
        $(document).on('change', '[data-toggle-active]', function () {
            var $input = $(this);
            var $row = $input.closest('tr');

            $.ajax({
                url: $input.data('url'),
                type: 'POST',
                data: { id: $input.data('id') },
                headers: { 'X-Requested-With': 'XMLHttpRequest', 'RequestVerificationToken': token() }
            }).done(function (r) {
                if (r && r.success) {
                    toast(r.message, 'success');
                    $row.find('[data-status-pill]')
                        .attr('class', 'pill ' + ($input.is(':checked') ? 'pill--on' : 'pill--off'))
                        .text($input.is(':checked') ? 'Visible' : 'Hidden');
                } else {
                    // Roll the switch back so the UI never lies about server state.
                    $input.prop('checked', !$input.is(':checked'));
                    toast((r && r.message) || 'Could not change visibility.', 'error');
                }
            }).fail(function () {
                $input.prop('checked', !$input.is(':checked'));
                toast('Could not reach the server.', 'error');
            });
        });
    };

    // ======================================================================
    // Drag-and-drop reordering
    // ======================================================================

    Admin.sortable = function () {
        var $body = $('[data-sortable]');
        if (!$body.length) return;

        var dragged = null;

        $body.on('dragstart', '.sortable-row', function (e) {
            dragged = this;
            this.classList.add('is-dragging');
            e.originalEvent.dataTransfer.effectAllowed = 'move';
            // Firefox requires data to be set for the drag to start at all.
            e.originalEvent.dataTransfer.setData('text/plain', '');
        });

        $body.on('dragend', '.sortable-row', function () {
            this.classList.remove('is-dragging');
            $('.sortable-row').removeClass('is-over');
            persistOrder();
        });

        $body.on('dragover', '.sortable-row', function (e) {
            e.preventDefault();
            if (this === dragged) return;

            $('.sortable-row').removeClass('is-over');
            this.classList.add('is-over');

            var rect = this.getBoundingClientRect();
            var after = (e.originalEvent.clientY - rect.top) > rect.height / 2;

            this.parentNode.insertBefore(dragged, after ? this.nextSibling : this);
        });

        function persistOrder() {
            var ids = $body.find('.sortable-row').map(function () { return $(this).data('id'); }).get();

            $.ajax({
                url: $body.data('sortable'),
                type: 'POST',
                traditional: true,
                data: { ids: ids },
                headers: { 'X-Requested-With': 'XMLHttpRequest', 'RequestVerificationToken': token() }
            }).done(function (r) {
                if (r && r.success) toast('Order saved.', 'success');
            }).fail(function () {
                toast('Could not save the new order.', 'error');
            });
        }
    };

    // ======================================================================
    // Slug generation
    // ======================================================================

    Admin.slugify = function () {
        $(document).on('input', '[data-slug-source]', function () {
            var $target = $($(this).data('slug-source'));
            if (!$target.length) return;

            // Never overwrite a slug the editor has already typed or that came from the DB.
            if ($target.data('touched') || ($target.val() && $target.data('existing'))) return;

            $target.val($(this).val()
                .toLowerCase()
                .replace(/[^a-z0-9\s-]/g, '')
                .trim()
                .replace(/[\s-]+/g, '-')
                .substring(0, 160));
        });

        $(document).on('input', '[data-slug-field]', function () {
            $(this).data('touched', true);
        });
    };

    // ======================================================================
    // Image preview + upload from any form
    // ======================================================================

    Admin.imagePicker = function () {
        // Typing a URL updates the thumbnail immediately.
        $(document).on('input change', '[data-image-input]', function () {
            var $preview = $($(this).data('image-input'));
            var value = $(this).val();

            if ($preview.length) {
                $preview.attr('src', value || '/images/placeholder.svg');
            }
        });

        // Uploading writes the resulting URL back into the paired text field.
        $(document).on('change', '[data-quick-upload]', function () {
            var input = this;
            if (!input.files || !input.files.length) return;

            var $target = $($(input).data('quick-upload'));
            var folder = $(input).data('folder') || 'general';

            var form = new FormData();
            form.append('file', input.files[0]);
            form.append('folder', folder);

            var $label = $(input).closest('.image-picker').find('[data-upload-label]');
            var original = $label.html();
            $label.html('<span class="spinner-border spinner-border-sm"></span> Uploading…');

            $.ajax({
                url: '/admin/media/upload',
                type: 'POST',
                data: form,
                processData: false,
                contentType: false,
                headers: { 'X-Requested-With': 'XMLHttpRequest', 'RequestVerificationToken': token() }
            }).done(function (r) {
                if (r && r.success && r.url) {
                    $target.val(r.url).trigger('input');
                    toast('Image uploaded.', 'success');
                } else {
                    toast((r && r.message) || 'Upload failed.', 'error');
                }
            }).fail(function () {
                toast('Upload failed. Check the file size and type.', 'error');
            }).always(function () {
                $label.html(original);
                input.value = '';
            });
        });
    };

    // ======================================================================
    // Icon picker helper
    // ======================================================================

    Admin.iconPreview = function () {
        $(document).on('input change', '[data-icon-input]', function () {
            var $preview = $($(this).data('icon-input'));
            if ($preview.length) $preview.attr('class', 'bi ' + ($(this).val() || 'bi-question'));
        });
    };

    // ======================================================================
    // Auto-submit filters
    // ======================================================================

    Admin.filters = function () {
        $(document).on('change', '[data-auto-submit]', function () {
            $(this).closest('form').trigger('submit');
        });
    };

    // ======================================================================
    // Unsaved-changes guard on admin forms
    // ======================================================================

    Admin.dirtyGuard = function () {
        var $form = $('form[data-dirty-guard]');
        if (!$form.length) return;

        var dirty = false;

        $form.on('change input', ':input', function () { dirty = true; });
        $form.on('submit', function () { dirty = false; });

        $(window).on('beforeunload', function () {
            if (dirty) return 'You have unsaved changes. Leave this page?';
        });
    };

    // ======================================================================
    // Boot
    // ======================================================================

    $(function () {
        Admin.sidebar();
        Admin.confirmActions();
        Admin.toggleActive();
        Admin.sortable();
        Admin.slugify();
        Admin.imagePicker();
        Admin.iconPreview();
        Admin.filters();
        Admin.dirtyGuard();
    });

    window.Admin = Admin;

})(jQuery);
