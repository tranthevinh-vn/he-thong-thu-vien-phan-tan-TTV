using Library.Client.Web.Extensions;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

[Authorize]
public class ReservationsController : Controller
{
    private readonly LibraryApiClient _api;

    public ReservationsController(LibraryApiClient api) => _api = api;

    public async Task<IActionResult> Index(string? status, CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Challenge();
        }

        var reservations = new List<ReservationDto>();
        try
        {
            reservations = await _api.GetUserReservationsAsync(userId.Value, status, ct)
                ?? new List<ReservationDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được danh sách đơn đặt mượn. Vui lòng thử lại sau.";
        }

        return View(new ReservationsIndexViewModel
        {
            Status = status,
            Reservations = reservations
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Guid bookId, Guid? branchId, CancellationToken ct = default)
    {
        var userId = User.GetUserId();
        if (userId is null)
        {
            return Challenge();
        }

        var created = await _api.CreateReservationAsync(userId.Value, bookId, branchId, ct);
        if (!created.Success)
        {
            TempData["Error"] = created.Error ?? "Không tạo được đơn đặt mượn.";
            return RedirectToAction("Details", "Books", new { id = bookId });
        }

        var waitlisted = created.Reservation?.Status == ReservationStatus.Waitlisted;
        TempData["Message"] = waitlisted
            ? "Sách hiện đang hết bản sẵn có. Yêu cầu của bạn đã được xếp vào danh sách chờ."
            : "Đã gửi yêu cầu đặt mượn. Đơn đang chờ worker xử lý.";
        return RedirectToAction(nameof(Details), new { id = created.Reservation!.Id });
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct = default)
    {
        ReservationDto? reservation;
        try
        {
            reservation = await _api.GetReservationAsync(id, ct);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được đơn đặt mượn. Vui lòng thử lại sau.";
            return RedirectToAction(nameof(Index));
        }

        if (reservation is null)
        {
            return NotFound();
        }

        var userId = User.GetUserId();
        if (!User.IsLibrarian() && reservation.UserId != userId)
        {
            return Forbid();
        }

        var model = new ReservationDetailsViewModel
        {
            Reservation = reservation,
            CanRenew = reservation.Status == ReservationStatus.Borrowed
                && reservation.RenewCount < 1
                && reservation.DueDate >= DateTime.UtcNow
                && reservation.WaitlistPosition is null
        };
        if (User.IsLibrarian())
        {
            try
            {
                model.AuditLogs = await _api.GetReservationAuditAsync(id, ct) ?? new();
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
                TempData["Error"] = "Không tải được lịch sử xử lý của đơn.";
            }
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct = default)
    {
        var result = await _api.CancelAsync(id, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? "Đã hủy đơn đặt mượn."
            : result.Error ?? "Không thể hủy đơn.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Renew(Guid id, CancellationToken ct = default)
    {
        var result = await _api.RenewAsync(id, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? "Đã gia hạn sách thành công."
            : result.Error ?? "Không thể gia hạn sách.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize(Roles = "Librarian")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Borrow(Guid id, CancellationToken ct = default)
    {
        var result = await _api.BorrowAsync(id, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? "Đã ghi nhận mượn sách."
            : result.Error ?? "Không thể mượn sách. Kiểm tra trạng thái đơn.";

        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [Authorize(Roles = "Librarian")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Return(Guid id, CancellationToken ct = default)
    {
        var result = await _api.ReturnAsync(id, ct);
        TempData[result.Success ? "Message" : "Error"] = result.Success
            ? "Đã ghi nhận trả sách."
            : result.Error ?? "Không thể trả sách. Kiểm tra trạng thái đơn.";

        return RedirectToAction(nameof(Details), new { id });
    }
}
