// Client-side helpers: carousel điều khiển cuộn ngang cho các danh sách thẻ.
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

  document.querySelectorAll("[data-carousel]").forEach(setupCarousel);
})();
