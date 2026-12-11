using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

public class BooksController : Controller
{
    private const int PageSize = 12;
    private readonly LibraryApiClient _api;

    public BooksController(LibraryApiClient api) => _api = api;

    public async Task<IActionResult> Index(
        string? q,
        string? category,
        Guid? shelfId,
        bool availableOnly,
        int page = 1,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;

        var model = new BooksIndexViewModel
        {
            Query = q,
            Category = category,
            ShelfId = shelfId,
            AvailableOnly = availableOnly,
            Result = new PagedResult<BookDto> { Page = page, PageSize = PageSize }
        };

        try
        {
            var booksTask = _api.GetBooksAsync(q, page, PageSize, category, shelfId, availableOnly, ct);
            var categoriesTask = _api.GetCategoriesAsync(ct);
            var shelvesTask = _api.GetShelvesAsync(ct);

            await Task.WhenAll(booksTask, categoriesTask, shelvesTask);

            model.Result = booksTask.Result ?? model.Result;
            model.Categories = categoriesTask.Result ?? new List<string>();
            model.Shelves = shelvesTask.Result ?? new List<ShelfDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được danh mục sách từ Library API. Vui lòng thử lại sau.";
        }

        return View(model);
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct = default)
    {
        BookDetailDto? book;
        try
        {
            book = await _api.GetBookAsync(id, ct);
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được thông tin sách. Vui lòng thử lại sau.";
            return RedirectToAction(nameof(Index));
        }

        if (book is null)
        {
            return NotFound();
        }

        return View(new BookDetailsViewModel { Book = book });
    }
}
