// Nhận thông báo thời gian thực về thay đổi trạng thái đơn đặt mượn qua SignalR.
(function () {
  "use strict";

  if (typeof signalR === "undefined") {
    return;
  }

  var container = document.getElementById("notification-toasts");

  var statusLabels = {
    Pending: "Chờ xử lý",
    Reserved: "Đã giữ sách",
    Rejected: "Từ chối",
    Borrowed: "Đang mượn",
    Returned: "Đã trả",
    Cancelled: "Đã hủy",
    Waitlisted: "Chờ sách"
  };

  var statusBadges = {
    Pending: "text-bg-warning",
    Reserved: "text-bg-info",
    Rejected: "text-bg-danger",
    Borrowed: "text-bg-primary",
    Returned: "text-bg-success",
    Cancelled: "text-bg-secondary",
    Waitlisted: "text-bg-dark"
  };

  function removeToast(toast) {
    if (toast.parentNode) {
      toast.parentNode.removeChild(toast);
    }
  }

  function showToast(payload) {
    if (!container || !payload) {
      return;
    }

    var toast = document.createElement("div");
    toast.className = "lib-toast";
    toast.setAttribute("role", "status");

    var body = document.createElement("div");
    body.className = "lib-toast__body";

    var title = document.createElement("strong");
    title.textContent = payload.bookTitle || "Đơn đặt mượn";

    var detail = document.createElement("small");
    var label = statusLabels[payload.status] || payload.status;
    detail.textContent = "Trạng thái mới: " + label;

    body.appendChild(title);
    body.appendChild(detail);

    var close = document.createElement("button");
    close.type = "button";
    close.className = "lib-toast__close";
    close.setAttribute("aria-label", "Đóng thông báo");
    close.textContent = "\u00d7";
    close.addEventListener("click", function () {
      removeToast(toast);
    });

    toast.appendChild(body);
    toast.appendChild(close);
    container.appendChild(toast);

    function schedule(delay) {
      return window.setTimeout(function () {
        removeToast(toast);
      }, delay);
    }

    var timeoutId = schedule(8000);

    function pause() {
      window.clearTimeout(timeoutId);
    }

    function resume() {
      window.clearTimeout(timeoutId);
      timeoutId = schedule(4000);
    }

    toast.addEventListener("mouseenter", pause);
    toast.addEventListener("mouseleave", resume);
    toast.addEventListener("focusin", pause);
    toast.addEventListener("focusout", resume);
  }

  function applyStatusUpdate(payload) {
    if (!payload || !payload.id) {
      return;
    }

    var node = document.querySelector('[data-reservation-id="' + payload.id + '"]');
    if (!node) {
      return;
    }

    var badge = node.querySelector("[data-status-badge]");
    if (badge) {
      badge.textContent = statusLabels[payload.status] || payload.status;
      badge.className = "badge " + (statusBadges[payload.status] || "text-bg-secondary");
    }

    if (node.hasAttribute("data-reservation-details")) {
      window.setTimeout(function () {
        window.location.reload();
      }, 900);
    }
  }

  var connection = new signalR.HubConnectionBuilder()
    .withUrl("/hubs/notifications")
    .withAutomaticReconnect()
    .configureLogging(signalR.LogLevel.Warning)
    .build();

  connection.on("reservationUpdated", function (payload) {
    applyStatusUpdate(payload);
    showToast(payload);
  });

  connection.on("adminReservationUpdated", function () {
    var banner = document.getElementById("admin-live-banner");
    if (banner) {
      banner.hidden = false;
    }
  });

  connection.start().catch(function () {
    // Khách chưa đăng nhập hoặc API realtime chưa sẵn sàng: bỏ qua.
  });
})();
