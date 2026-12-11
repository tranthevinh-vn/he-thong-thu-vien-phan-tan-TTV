using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

[Authorize(Roles = "Librarian")]
public class AdminController : Controller
{
    private readonly LibraryApiClient _api;

    public AdminController(LibraryApiClient api) => _api = api;

    public async Task<IActionResult> Index(string? status, CancellationToken ct = default)
    {
        var model = new AdminDashboardViewModel { Status = status };

        try
        {
            var statisticsTask = _api.GetReservationStatisticsAsync(ct);
            var reservationsTask = _api.GetAllReservationsAsync(status, 100, ct);
            var booksTask = _api.GetBooksAsync(null, 1, 1, ct: ct);
            var usersTask = _api.GetUsersAsync(ct);
            var shelvesTask = _api.GetShelvesAsync(ct);

            await Task.WhenAll(statisticsTask, reservationsTask, booksTask, usersTask, shelvesTask);

            model.Statistics = statisticsTask.Result ?? new();
            model.Reservations = reservationsTask.Result ?? new();
            model.TotalBooks = booksTask.Result?.Total ?? 0;
            model.TotalUsers = usersTask.Result?.Count ?? 0;
            model.TotalShelves = shelvesTask.Result?.Count ?? 0;
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            model.Error = "Không tải được dữ liệu quản trị. Vui lòng kiểm tra API và thử lại.";
        }

        return View(model);
    }
}
