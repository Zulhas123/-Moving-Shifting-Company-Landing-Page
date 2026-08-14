/* ============================================================================
   Pixel Pivot BD — Landing Page Interaction Layer
   ----------------------------------------------------------------------------
   Modules are independent and defensive: each looks for its own hooks and exits
   quietly when they are absent, so partial pages (blog, error, docs) reuse this
   file without modification.

   Every animation checks prefers-reduced-motion before doing transform work.
   ========================================================================== */

(function ($) {
    'use strict';

    var PPBD = window.PPBD || {};

    /* Honour the OS motion setting for every module in this file. */
    var reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    /* Coarse pointers get no tilt/parallax — it only fights touch scrolling. */
    var isTouch = window.matchMedia('(hover: none), (pointer: coarse)').matches;

    // ======================================================================
    // Utilities
    // ======================================================================

    function throttle(fn, wait) {
        var last = 0, timer = null;
        return function () {
            var now = Date.now(), args = arguments, ctx = this;
            var remaining = wait - (now - last);
            if (remaining <= 0) {
                clearTimeout(timer);
                timer = null;
                last = now;
                fn.apply(ctx, args);
            } else if (!timer) {
                timer = setTimeout(function () {
                    last = Date.now();
                    timer = null;
                    fn.apply(ctx, args);
                }, remaining);
            }
        };
    }

    function onRaf(fn) {
        var ticking = false;
        return function () {
            if (ticking) return;
            ticking = true;
            window.requestAnimationFrame(function () {
                fn();
                ticking = false;
            });
        };
    }

    /** Non-blocking replacement for alert(), used by every form handler. */
    PPBD.toast = function (message, type) {
        var $stack = $('#toastStack');
        if (!$stack.length) {
            $stack = $('<div class="toast-stack" id="toastStack" role="status" aria-live="polite"></div>').appendTo('body');
        }

        var icon = type === 'error' ? 'bi-exclamation-octagon-fill' : 'bi-check-circle-fill';
        var $toast = $('<div class="toast-msg toast-msg--' + (type || 'success') + '">' +
            '<i class="bi ' + icon + '"></i><span></span></div>');

        $toast.find('span').text(message);
        $stack.append($toast);

        setTimeout(function () {
            $toast.addClass('is-leaving');
            setTimeout(function () { $toast.remove(); }, 320);
        }, 6000);
    };

    // ======================================================================
    // Sticky header + mobile navigation + scroll spy
    // ======================================================================

    /**
     * Publishes the fixed top bar's real height as --topbar-height, so section anchors,
     * the hero's top padding and the mobile drawer all clear it. Re-measured whenever the
     * bar changes height: on resize, when the header condenses, and when the announcement
     * bar is dismissed or expires.
     */
    PPBD.measureTopbar = function () {
        var bar = document.getElementById('siteTopbar');
        if (!bar) return;

        function apply() {
            var height = Math.round(bar.getBoundingClientRect().height);
            document.documentElement.style.setProperty('--topbar-height', height + 'px');
        }

        PPBD.remeasureTopbar = apply;

        apply();
        $(window).on('resize', throttle(apply, 150));

        // The header shrinks on scroll and the banner can be removed, both of which change
        // the bar's height without a resize event.
        if ('ResizeObserver' in window) new ResizeObserver(apply).observe(bar);

        // Web fonts land after first paint and can nudge the header height.
        if (document.fonts && document.fonts.ready) document.fonts.ready.then(apply);
    };

    PPBD.header = function () {
        var $header = $('#siteHeader');
        if (!$header.length) return;

        var $toggle = $('#navToggle');
        var $collapse = $('#navCollapse');
        var $links = $('.nav-link[href^="#"]');
        var $progress = $('#readProgress');

        function updateOnScroll() {
            var y = window.pageYOffset;

            $header.toggleClass('is-stuck', y > 40);
            $('#backToTop').toggleClass('is-visible', y > 500);

            if ($progress.length) {
                var height = document.documentElement.scrollHeight - window.innerHeight;
                $progress.css('width', (height > 0 ? (y / height) * 100 : 0) + '%');
            }

            // Scroll spy: highlight whichever section owns the viewport's upper third.
            var marker = y + (window.innerHeight * 0.32);
            var current = null;

            $('section[id]').each(function () {
                var top = this.offsetTop;
                if (marker >= top && marker < top + this.offsetHeight) current = this.id;
            });

            if (current) {
                $links.removeClass('is-active')
                      .filter('[href="#' + current + '"]').addClass('is-active');
            }
        }

        $(window).on('scroll', onRaf(updateOnScroll));
        updateOnScroll();

        $toggle.on('click', function () {
            var open = $collapse.toggleClass('is-open').hasClass('is-open');
            $(this).attr('aria-expanded', open);
            $(this).find('i').attr('class', open ? 'bi bi-x-lg' : 'bi bi-list');

            // Lets the stylesheet hide the floating action buttons behind the open drawer.
            $('body').toggleClass('nav-open', open);

            // Collapse any expanded submenu when the drawer itself closes.
            if (!open) $('.nav-item.has-submenu').removeClass('is-open');
        });

        // Mobile: the chevron expands a submenu; the parent label still navigates.
        $('.submenu-toggle').on('click', function (e) {
            e.preventDefault();
            e.stopPropagation();

            var $item = $(this).closest('.nav-item');
            var opening = !$item.hasClass('is-open');

            // Accordion behaviour: only one submenu open at a time.
            $('.nav-item.has-submenu').not($item).removeClass('is-open')
                .find('> .nav-link').attr('aria-expanded', false);

            $item.toggleClass('is-open', opening)
                 .find('> .nav-link').attr('aria-expanded', opening);
        });

        // Desktop: keep aria-expanded honest for assistive technology on hover/focus.
        $('.nav-item.has-submenu').on('mouseenter focusin', function () {
            $(this).find('> .nav-link').attr('aria-expanded', true);
        }).on('mouseleave focusout', function () {
            $(this).find('> .nav-link').attr('aria-expanded', false);
        });

        // Escape closes an open submenu and returns focus to its parent link.
        $(document).on('keydown', function (e) {
            if (e.key !== 'Escape') return;

            var $open = $('.nav-item.has-submenu.is-open');
            if (!$open.length) return;

            $open.removeClass('is-open').find('> .nav-link').attr('aria-expanded', false).trigger('focus');
        });

        // Smooth-scroll internal anchors, accounting for the sticky header height.
        $(document).on('click', 'a[href^="#"]:not([href="#"]):not([data-bs-toggle])', function (e) {
            var target = document.querySelector(this.getAttribute('href'));
            if (!target) return;

            e.preventDefault();
            $collapse.removeClass('is-open');
            $('body').removeClass('nav-open');
            $('.nav-item.has-submenu').removeClass('is-open');
            $toggle.attr('aria-expanded', false).find('i').attr('class', 'bi bi-list');

            var offset = ($('#siteTopbar').outerHeight() || $header.outerHeight() || 80);
            window.scrollTo({
                top: target.getBoundingClientRect().top + window.pageYOffset - offset + 2,
                behavior: reducedMotion ? 'auto' : 'smooth'
            });

            // Keep the URL shareable without triggering another jump.
            if (history.replaceState) history.replaceState(null, '', this.getAttribute('href'));
        });
    };

    // ======================================================================
    // Reveal-on-scroll
    // ======================================================================

    PPBD.reveal = function () {
        var items = document.querySelectorAll('[data-reveal]');
        if (!items.length) return;

        if (reducedMotion || !('IntersectionObserver' in window)) {
            items.forEach(function (el) { el.classList.add('is-revealed'); });
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;

                // Staggered entry so grids cascade rather than popping in together.
                var delay = parseInt(entry.target.getAttribute('data-reveal-delay') || '0', 10);
                setTimeout(function () { entry.target.classList.add('is-revealed'); }, delay);

                observer.unobserve(entry.target);
            });
        }, { threshold: 0.12, rootMargin: '0px 0px -60px 0px' });

        items.forEach(function (el) { observer.observe(el); });
    };

    // ======================================================================
    // 3D pointer tilt
    // ======================================================================

    PPBD.tilt3d = function () {
        if (reducedMotion || isTouch) return;

        var nodes = document.querySelectorAll('[data-tilt]');
        if (!nodes.length) return;

        nodes.forEach(function (el) {
            var max = parseFloat(el.getAttribute('data-tilt-max')) || 10;
            var scale = parseFloat(el.getAttribute('data-tilt-scale')) || 1.03;
            var frame = null;

            function move(e) {
                if (frame) return;

                frame = window.requestAnimationFrame(function () {
                    var rect = el.getBoundingClientRect();

                    // Normalise the pointer to -0.5..0.5 across the element.
                    var px = (e.clientX - rect.left) / rect.width - 0.5;
                    var py = (e.clientY - rect.top) / rect.height - 0.5;

                    // Y-axis rotation follows horizontal travel; X-axis is inverted so
                    // the card leans *towards* the cursor rather than away from it.
                    el.style.setProperty('--tilt-y', (px * max * 2).toFixed(2) + 'deg');
                    el.style.setProperty('--tilt-x', (-py * max * 2).toFixed(2) + 'deg');
                    el.style.setProperty('--tilt-scale', scale);
                    el.style.setProperty('--gloss-x', ((px + 0.5) * 100).toFixed(1) + '%');
                    el.style.setProperty('--gloss-y', ((py + 0.5) * 100).toFixed(1) + '%');

                    frame = null;
                });
            }

            function reset() {
                if (frame) { window.cancelAnimationFrame(frame); frame = null; }
                el.classList.remove('is-tilting');
                el.style.setProperty('--tilt-x', '0deg');
                el.style.setProperty('--tilt-y', '0deg');
                el.style.setProperty('--tilt-scale', 1);
            }

            el.addEventListener('mouseenter', function () { el.classList.add('is-tilting'); });
            el.addEventListener('mousemove', move);
            el.addEventListener('mouseleave', reset);

            // Keyboard users get the same depth cue without a pointer.
            el.addEventListener('focusin', function () {
                el.style.setProperty('--tilt-scale', scale);
            });
            el.addEventListener('focusout', reset);
        });
    };

    // ======================================================================
    // Depth parallax — layers drift at different rates against the scroll
    // ======================================================================

    PPBD.parallax = function () {
        if (reducedMotion || isTouch) return;

        var layers = Array.prototype.slice.call(document.querySelectorAll('[data-parallax]'));
        if (!layers.length) return;

        function update() {
            var viewportH = window.innerHeight;

            layers.forEach(function (el) {
                var rect = el.getBoundingClientRect();

                // Skip anything comfortably outside the viewport.
                if (rect.bottom < -200 || rect.top > viewportH + 200) return;

                var speed = parseFloat(el.getAttribute('data-parallax')) || 0.15;
                var depth = parseFloat(el.getAttribute('data-parallax-depth')) || 0;

                // Progress is 0 at the viewport centre, ±1 at the edges.
                var progress = (rect.top + rect.height / 2 - viewportH / 2) / viewportH;
                var shift = -progress * speed * 100;

                el.style.transform = depth
                    ? 'translate3d(0,' + shift.toFixed(2) + 'px,' + depth + 'px)'
                    : 'translate3d(0,' + shift.toFixed(2) + 'px,0)';
            });
        }

        $(window).on('scroll resize', onRaf(update));
        update();
    };

    /** Hero art responds to pointer position across the whole hero block. */
    PPBD.heroPointer = function () {
        if (reducedMotion || isTouch) return;

        var hero = document.querySelector('[data-hero-pointer]');
        if (!hero) return;

        var targets = hero.querySelectorAll('[data-pointer-depth]');
        if (!targets.length) return;

        hero.addEventListener('mousemove', throttle(function (e) {
            var rect = hero.getBoundingClientRect();
            var px = (e.clientX - rect.left) / rect.width - 0.5;
            var py = (e.clientY - rect.top) / rect.height - 0.5;

            targets.forEach(function (el) {
                var depth = parseFloat(el.getAttribute('data-pointer-depth')) || 12;
                el.style.transform =
                    'translate3d(' + (-px * depth).toFixed(2) + 'px,' +
                                     (-py * depth).toFixed(2) + 'px, 0) ' +
                    'rotateY(' + (px * 6).toFixed(2) + 'deg) ' +
                    'rotateX(' + (-py * 6).toFixed(2) + 'deg)';
            });
        }, 16));

        hero.addEventListener('mouseleave', function () {
            targets.forEach(function (el) { el.style.transform = ''; });
        });
    };

    // ======================================================================
    // Animated counters
    // ======================================================================

    PPBD.counters = function () {
        var nodes = document.querySelectorAll('[data-count-to]');
        if (!nodes.length) return;

        function run(el) {
            var target = parseFloat(el.getAttribute('data-count-to')) || 0;
            var duration = parseInt(el.getAttribute('data-count-duration') || '2000', 10);

            if (reducedMotion) {
                el.textContent = target.toLocaleString();
                return;
            }

            var start = null;

            function step(timestamp) {
                if (!start) start = timestamp;

                var progress = Math.min((timestamp - start) / duration, 1);
                // easeOutExpo — fast start, long settle, reads as "counting up".
                var eased = progress === 1 ? 1 : 1 - Math.pow(2, -10 * progress);

                el.textContent = Math.floor(eased * target).toLocaleString();

                if (progress < 1) window.requestAnimationFrame(step);
                else el.textContent = target.toLocaleString();
            }

            window.requestAnimationFrame(step);
        }

        if (!('IntersectionObserver' in window)) {
            nodes.forEach(run);
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (!entry.isIntersecting) return;
                run(entry.target);
                observer.unobserve(entry.target);
            });
        }, { threshold: 0.4 });

        nodes.forEach(function (el) { observer.observe(el); });
    };

    // ======================================================================
    // Hero slider
    // ======================================================================

    PPBD.heroSlider = function () {
        var $slides = $('.hero-slide');
        if ($slides.length < 2) return;

        var index = 0;
        var interval = null;
        var $dots = $('#heroDots');

        $slides.each(function (i) {
            $('<button type="button" aria-label="Go to slide ' + (i + 1) + '"></button>')
                .toggleClass('is-active', i === 0)
                .on('click', function () { go(i); restart(); })
                .appendTo($dots);
        });

        function go(next) {
            $slides.eq(index).removeClass('is-active').attr('aria-hidden', true);
            index = (next + $slides.length) % $slides.length;
            $slides.eq(index).addClass('is-active').attr('aria-hidden', false);
            $dots.children().removeClass('is-active').eq(index).addClass('is-active');
        }

        function restart() {
            clearInterval(interval);
            interval = setInterval(function () { go(index + 1); }, 7000);
        }

        // Pausing on hover keeps the CTA reachable while a visitor is reading it.
        $('.hero').on('mouseenter', function () { clearInterval(interval); })
                  .on('mouseleave', restart);

        restart();
    };

    // ======================================================================
    // Portfolio filter
    // ======================================================================

    PPBD.portfolioFilter = function () {
        var $buttons = $('.filter-btn');
        if (!$buttons.length) return;

        $buttons.on('click', function () {
            var filter = $(this).data('filter');

            $buttons.removeClass('is-active').attr('aria-pressed', false);
            $(this).addClass('is-active').attr('aria-pressed', true);

            $('.portfolio-item').each(function () {
                var match = filter === 'all' || $(this).data('category') === filter;
                $(this).toggleClass('is-hidden', !match);
            });
        });
    };

    // ======================================================================
    // Before / after comparison slider
    // ======================================================================

    PPBD.compare = function () {
        $('[data-compare]').each(function () {
            var el = this;
            var dragging = false;

            function setPosition(clientX) {
                var rect = el.getBoundingClientRect();
                var pct = ((clientX - rect.left) / rect.width) * 100;
                el.style.setProperty('--pos', Math.max(0, Math.min(100, pct)) + '%');
            }

            function start(e) {
                dragging = true;
                setPosition(e.touches ? e.touches[0].clientX : e.clientX);
            }

            function move(e) {
                if (!dragging) return;
                e.preventDefault();
                setPosition(e.touches ? e.touches[0].clientX : e.clientX);
            }

            function end() { dragging = false; }

            el.addEventListener('mousedown', start);
            el.addEventListener('touchstart', start, { passive: true });
            window.addEventListener('mousemove', move);
            window.addEventListener('touchmove', move, { passive: false });
            window.addEventListener('mouseup', end);
            window.addEventListener('touchend', end);

            // Hovering alone should preview the comparison without a click.
            el.addEventListener('mousemove', function (e) {
                if (!dragging && !isTouch) setPosition(e.clientX);
            });
        });
    };

    // ======================================================================
    // Testimonial carousel
    // ======================================================================

    PPBD.testimonials = function () {
        var $track = $('#testimonialTrack');
        if (!$track.length) return;

        var $slides = $track.children();
        var perView = window.innerWidth >= 992 ? 3 : (window.innerWidth >= 768 ? 2 : 1);
        var index = 0;
        var maxIndex = Math.max(0, $slides.length - perView);

        function render() {
            $track.css('transform', 'translateX(-' + (index * (100 / perView)) + '%)');
            $('#testimonialPrev').prop('disabled', index === 0);
            $('#testimonialNext').prop('disabled', index >= maxIndex);
        }

        $slides.css('flex', '0 0 ' + (100 / perView) + '%');

        $('#testimonialPrev').on('click', function () { index = Math.max(0, index - 1); render(); });
        $('#testimonialNext').on('click', function () { index = Math.min(maxIndex, index + 1); render(); });

        $(window).on('resize', throttle(function () {
            var next = window.innerWidth >= 992 ? 3 : (window.innerWidth >= 768 ? 2 : 1);
            if (next === perView) return;

            perView = next;
            maxIndex = Math.max(0, $slides.length - perView);
            index = Math.min(index, maxIndex);
            $slides.css('flex', '0 0 ' + (100 / perView) + '%');
            render();
        }, 200));

        render();
    };

    // ======================================================================
    // FAQ accordion
    // ======================================================================

    PPBD.faq = function () {
        $('.faq-question').on('click', function () {
            var $item = $(this).closest('.faq-item');
            var $answer = $item.find('.faq-answer');
            var isOpen = $item.hasClass('is-open');

            // Single-open accordion: collapse siblings first.
            $('.faq-item').removeClass('is-open')
                .find('.faq-answer').css('max-height', 0)
                .end().find('.faq-question').attr('aria-expanded', false);

            if (!isOpen) {
                $item.addClass('is-open');
                $answer.css('max-height', $answer[0].scrollHeight + 'px');
                $(this).attr('aria-expanded', true);
            }
        });

        // Restore any entry the admin marked as open by default.
        $('.faq-item.is-open').each(function () {
            var $answer = $(this).find('.faq-answer');
            $answer.css('max-height', $answer[0].scrollHeight + 'px');
            $(this).find('.faq-question').attr('aria-expanded', true);
        });
    };

    // ======================================================================
    // AJAX forms (contact, quote, newsletter, exit-intent)
    // ======================================================================

    PPBD.forms = function () {
        $(document).on('submit', 'form[data-ajax-form]', function (e) {
            e.preventDefault();

            var $form = $(this);
            var $button = $form.find('[type="submit"]');
            var originalHtml = $button.html();
            var $alert = $form.find('.alert-inline');

            // Client-side pass first, so obvious mistakes never cost a round trip.
            if (!validateForm($form)) {
                showAlert($alert, 'error', 'Please correct the highlighted fields below.');
                return;
            }

            $button.prop('disabled', true).html(
                '<span class="spinner-border spinner-border-sm" role="status" aria-hidden="true"></span> Sending…');

            $.ajax({
                url: $form.attr('action'),
                type: 'POST',
                data: $form.serialize(),
                headers: {
                    'X-Requested-With': 'XMLHttpRequest',
                    'RequestVerificationToken': $form.find('input[name="__RequestVerificationToken"]').val()
                }
            }).done(function (response) {
                if (response && response.success) {
                    showAlert($alert, 'success', response.message);
                    PPBD.toast(response.message, 'success');
                    $form[0].reset();
                    $form.find('.is-valid, .is-invalid').removeClass('is-valid is-invalid');
                    $form.trigger('ppbd:submitted');
                } else {
                    var message = (response && response.message) || 'Something went wrong. Please try again.';
                    showAlert($alert, 'error', message);
                    PPBD.toast(message, 'error');
                }
            }).fail(function () {
                var message = 'We could not reach the server. Please check your connection and try again.';
                showAlert($alert, 'error', message);
                PPBD.toast(message, 'error');
            }).always(function () {
                $button.prop('disabled', false).html(originalHtml);
            });
        });

        // Live validation once a field has been touched.
        $(document).on('blur', 'form[data-ajax-form] .form-control, form[data-ajax-form] .form-select', function () {
            validateField($(this));
        });

        $(document).on('input', 'form[data-ajax-form] .is-invalid', function () {
            validateField($(this));
        });
    };

    function validateForm($form) {
        var valid = true;

        $form.find('.form-control, .form-select').each(function () {
            if (!validateField($(this))) valid = false;
        });

        // Consent checkbox, where present, is mandatory.
        var $consent = $form.find('[data-require-check]');
        if ($consent.length && !$consent.is(':checked')) {
            $consent.addClass('is-invalid');
            valid = false;
        }

        return valid;
    }

    function validateField($field) {
        // The honeypot must never be validated or flagged to a real user.
        if ($field.closest('.hp-field').length) return true;

        var value = ($field.val() || '').toString().trim();
        var required = $field.prop('required');
        var type = $field.attr('type');
        var message = '';

        if (required && !value) {
            message = 'This field is required.';
        } else if (value && type === 'email' && !/^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/.test(value)) {
            message = 'Please enter a valid email address.';
        } else if (value && type === 'tel' && !/^[+]?[0-9\s\-().]{7,20}$/.test(value)) {
            message = 'Please enter a valid phone number.';
        } else if (value && $field.attr('minlength') && value.length < +$field.attr('minlength')) {
            message = 'Please enter at least ' + $field.attr('minlength') + ' characters.';
        }

        var $error = $field.siblings('.field-error');
        if (!$error.length) $error = $('<span class="field-error"></span>').insertAfter($field);

        if (message) {
            $field.addClass('is-invalid').removeClass('is-valid').attr('aria-invalid', true);
            $error.text(message);
            return false;
        }

        $field.removeClass('is-invalid').attr('aria-invalid', false);
        if (value) $field.addClass('is-valid');
        $error.text('');
        return true;
    }

    function showAlert($alert, type, message) {
        if (!$alert.length) return;

        $alert.removeClass('alert-inline--success alert-inline--error')
              .addClass('alert-inline--' + type)
              .addClass('show')
              .html('<i class="bi ' + (type === 'success' ? 'bi-check-circle-fill' : 'bi-exclamation-triangle-fill') +
                    '"></i><span></span>');

        $alert.find('span').text(message);

        // Move focus context for screen readers without stealing the caret.
        $alert.attr('role', 'alert');
    }

    // ======================================================================
    // Exit-intent popup
    // ======================================================================

    PPBD.exitIntent = function () {
        var $modal = $('#exitModal');
        if (!$modal.length) return;

        var STORAGE_KEY = 'ppbd-exit-shown';
        var shown = false;

        try {
            if (sessionStorage.getItem(STORAGE_KEY)) return;
        } catch (err) {
            // Private browsing can throw on storage access; the popup still works once.
        }

        function open() {
            if (shown) return;
            shown = true;

            $modal.addClass('is-open').attr('aria-hidden', false);
            $modal.find('input:visible').first().trigger('focus');

            try { sessionStorage.setItem(STORAGE_KEY, '1'); } catch (err) { /* ignored */ }
        }

        function close() {
            $modal.removeClass('is-open').attr('aria-hidden', true);
        }

        // Desktop: cursor leaves through the top of the viewport.
        if (!isTouch) {
            $(document).on('mouseleave', function (e) {
                if (e.clientY <= 0) open();
            });
        } else {
            // Touch: fire after sustained engagement instead.
            setTimeout(open, 45000);
        }

        $modal.on('click', function (e) { if (e.target === this) close(); });
        $('#exitModalClose, [data-exit-close]').on('click', close);
        $(document).on('keydown', function (e) { if (e.key === 'Escape') close(); });
        $modal.find('form').on('ppbd:submitted', function () { setTimeout(close, 1800); });
    };

    // ======================================================================
    // Urgency banner countdown
    // ======================================================================

    PPBD.countdown = function () {
        var el = document.getElementById('offerCountdown');
        if (!el) return;

        var deadline = new Date(el.getAttribute('data-deadline')).getTime();
        if (isNaN(deadline)) return;

        function tick() {
            var diff = deadline - Date.now();

            if (diff <= 0) {
                $('#announceBar').slideUp(200, PPBD.remeasureTopbar);
                clearInterval(timer);
                return;
            }

            var days = Math.floor(diff / 86400000);
            var hours = Math.floor((diff % 86400000) / 3600000);
            var minutes = Math.floor((diff % 3600000) / 60000);
            var seconds = Math.floor((diff % 60000) / 1000);

            el.innerHTML =
                '<span>' + days + 'd</span><span>' + pad(hours) + 'h</span>' +
                '<span>' + pad(minutes) + 'm</span><span>' + pad(seconds) + 's</span>';
        }

        function pad(n) { return n < 10 ? '0' + n : n; }

        tick();
        var timer = setInterval(tick, 1000);

        $('#announceClose').on('click', function () {
            $('#announceBar').slideUp(200, PPBD.remeasureTopbar);
            try { sessionStorage.setItem('ppbd-announce-closed', '1'); } catch (err) { /* ignored */ }
        });

        try {
            if (sessionStorage.getItem('ppbd-announce-closed')) {
                $('#announceBar').hide();
                if (PPBD.remeasureTopbar) PPBD.remeasureTopbar();
            }
        } catch (err) { /* ignored */ }
    };

    // ======================================================================
    // Lazy image fade-in
    // ======================================================================

    PPBD.lazyImages = function () {
        document.querySelectorAll('img.lazy-fade').forEach(function (img) {
            if (img.complete && img.naturalWidth > 0) {
                img.classList.add('is-loaded');
            } else {
                img.addEventListener('load', function () { img.classList.add('is-loaded'); });
                // A broken source should still reveal the alt text rather than stay blank.
                img.addEventListener('error', function () { img.classList.add('is-loaded'); });
            }
        });
    };

    // ======================================================================
    // Live chat placeholder
    // ======================================================================

    PPBD.liveChat = function () {
        $('#liveChatBtn').on('click', function () {
            PPBD.toast('Our chat team is being connected — meanwhile, WhatsApp gets the fastest reply.', 'success');
        });
    };

    // ======================================================================
    // Boot
    // ======================================================================

    $(function () {
        PPBD.measureTopbar();
        PPBD.header();
        PPBD.reveal();
        PPBD.tilt3d();
        PPBD.parallax();
        PPBD.heroPointer();
        PPBD.counters();
        PPBD.heroSlider();
        PPBD.portfolioFilter();
        PPBD.compare();
        PPBD.testimonials();
        PPBD.faq();
        PPBD.forms();
        PPBD.exitIntent();
        PPBD.countdown();
        PPBD.lazyImages();
        PPBD.liveChat();
    });

    window.PPBD = PPBD;

})(jQuery);
