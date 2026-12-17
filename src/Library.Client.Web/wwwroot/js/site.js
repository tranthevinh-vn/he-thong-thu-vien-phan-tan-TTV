// Client-side helpers: carousel, xác nhận và trạng thái form.
(function () {
  "use strict";

  function setupCarousel(root) {
    var track = root.querySelector("[data-carousel-track]");
    if (!track) return;

    var prev = root.querySelector("[data-carousel-prev]");
    var next = root.querySelector("[data-carousel-next]");
    var reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    function step() {
      var card = track.querySelector(":scope > *");
      if (card) {
        var gap = parseFloat(getComputedStyle(track).columnGap || "16") || 16;
        return card.getBoundingClientRect().width + gap;
      }
      return track.clientWidth * 0.8;
    }

    function scrollByCard(direction) {
      track.scrollBy({ left: direction * step(), behavior: reduceMotion ? "auto" : "smooth" });
    }

    if (prev) prev.addEventListener("click", function () { scrollByCard(-1); });
    if (next) next.addEventListener("click", function () { scrollByCard(1); });

    function update() {
      var max = track.scrollWidth - track.clientWidth - 1;
      if (prev) prev.disabled = track.scrollLeft <= 1;
      if (next) next.disabled = track.scrollLeft >= max;
    }

    track.addEventListener("scroll", update, { passive: true });
    window.addEventListener("resize", update);

    if (window.ResizeObserver) {
      // Cập nhật lại khi carousel đổi kích thước, ví dụ khi tab ẩn được hiển thị.
      new ResizeObserver(update).observe(track);
    }

    update();
  }

  function setupConfirmForms() {
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
      form.addEventListener("submit", function (event) {
        var message = form.getAttribute("data-confirm");
        if (message && !window.confirm(message)) {
          event.preventDefault();
        }
      });
    });
  }

  function setupSubmitOnce() {
    document.querySelectorAll("form[data-submit-once]").forEach(function (form) {
      form.addEventListener("submit", function (event) {
        if (event.defaultPrevented) return;

        var button = event.submitter || form.querySelector("button[type='submit']");
        if (!button) return;

        if (button.getAttribute("data-submitting") === "true") {
          event.preventDefault();
          return;
        }

        button.setAttribute("data-submitting", "true");
        button.disabled = true;

        if (button.tagName === "BUTTON") {
          if (button.getAttribute("data-original-text") === null) {
            button.setAttribute("data-original-text", button.textContent);
          }
          button.textContent = button.getAttribute("data-loading-text") || "Đang xử lý...";
        }
      });
    });
  }

  function setupAutoSubmit() {
    document.querySelectorAll("select[data-auto-submit]").forEach(function (select) {
      select.addEventListener("change", function () {
        var form = select.form;
        if (!form) return;

        if (typeof form.requestSubmit === "function") {
          form.requestSubmit();
        } else {
          form.submit();
        }
      });
    });
  }

  function setupReloadButtons() {
    document.querySelectorAll("[data-reload-page]").forEach(function (button) {
      button.addEventListener("click", function () {
        window.location.reload();
      });
    });
  }

  function setupCoverFallbacks() {
    document.querySelectorAll("img[data-cover-image]").forEach(function (img) {
      function showFallback() {
        var cover = img.closest(".book-cover");
        img.remove();
        if (cover) cover.classList.remove("book-cover--has-image");
      }

      if (img.complete && img.naturalWidth === 0) {
        showFallback();
        return;
      }

      img.addEventListener("error", showFallback, { once: true });
    });
  }

  function init() {
    document.querySelectorAll("[data-carousel]").forEach(setupCarousel);
    setupCoverFallbacks();
    setupConfirmForms();
    setupSubmitOnce();
    setupAutoSubmit();
    setupReloadButtons();
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", init);
  } else {
    init();
  }
})();
