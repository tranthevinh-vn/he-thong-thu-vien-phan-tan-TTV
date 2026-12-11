using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

public class ShelvesController : Controller
{
    private readonly LibraryApiClient _api;

    public ShelvesController(LibraryApiClient api) => _api = api;

    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var shelves = new List<ShelfDto>();
        try
        {
            shelves = await _api.GetShelvesAsync(ct) ?? new List<ShelfDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được danh sách kệ sách. Vui lòng thử lại sau.";
        }

        return View(shelves);
    }

    public async Task<IActionResult> Details(Guid id, int page = 1, CancellationToken ct = default)
    {
        if (page < 1) page = 1;

        try
        {
            var shelvesTask = _api.GetShelvesAsync(ct);
            var booksTask = _api.GetBooksAsync(null, page, 12, shelfId: id, ct: ct);
            await Task.WhenAll(shelvesTask, booksTask);

            var shelf = shelvesTask.Result?.FirstOrDefault(s => s.Id == id);
            if (shelf is null)
            {
                return NotFound();
            }

            return View(new ShelfDetailsViewModel
            {
                Shelf = shelf,
                Books = booksTask.Result ?? new PagedResult<BookDto> { Page = page, PageSize = 12 }
            });
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được kệ sách từ Library API.";
            return RedirectToAction(nameof(Index));
        }
    }
}
