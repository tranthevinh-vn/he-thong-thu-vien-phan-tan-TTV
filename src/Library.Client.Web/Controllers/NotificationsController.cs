using Library.Client.Web.Extensions;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

[Authorize]
public class NotificationsController : Controller
{
    private readonly LibraryApiClient _api;

    public NotificationsController(LibraryApiClient api) => _api = api;

    public async Task<IActionResult> Index(bool unreadOnly = false, CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        if (userId is null) return Challenge();

        var notifications = new List<NotificationDto>();
        try
        {
            notifications = await _api.GetNotificationsAsync(unreadOnly, 100, ct) ?? new List<NotificationDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được thông báo.";
        }

        return View(new NotificationsViewModel { Notifications = notifications, UnreadOnly = unreadOnly });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkRead(Guid id, CancellationToken ct = default)
    {
        var result = await _api.MarkNotificationReadAsync(id, ct);
        if (!result.Success) TempData["Error"] = result.Error ?? "Không đánh dấu được thông báo.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct = default)
    {
        var result = await _api.MarkAllNotificationsReadAsync(ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success ? "Đã đánh dấu tất cả thông báo là đã đọc." : result.Error ?? "Không cập nhật được thông báo.";
        return RedirectToAction(nameof(Index));
    }
}
