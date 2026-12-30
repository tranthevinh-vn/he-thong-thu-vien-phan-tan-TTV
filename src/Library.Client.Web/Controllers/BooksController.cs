using Library.Client.Web.Extensions;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace Library.Client.Web.Controllers;

public class BooksController : Controller
{
    private const int PageSize = 12;
    private readonly LibraryApiClient _api;

    public BooksController(LibraryApiClient api) => _api = api;

    [OutputCache(PolicyName = PublicPageOutputCachePolicy.PolicyName)]
    public async Task<IActionResult> Index(
        string? q,
        Guid? shelfId,
        bool availableOnly,
        string? author,
        string? publisher,
        int? yearFrom,
        int? yearTo,
        Guid? branchId,
        string? sort,
        int page = 1,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;

        var model = new BooksIndexViewModel
        {
            Query = q,
            ShelfId = shelfId,
            AvailableOnly = availableOnly,
            Author = author,
            Publisher = publisher,
            YearFrom = yearFrom,
            YearTo = yearTo,
            BranchId = branchId,
            Sort = sort,
            Result = new PagedResult<BookDto> { Page = page, PageSize = PageSize }
        };

        try
        {
            var booksTask = _api.GetBooksAsync(q, page, PageSize, shelfId: shelfId, availableOnly: availableOnly,
                author: author, publisher: publisher, yearFrom: yearFrom, yearTo: yearTo, branchId: branchId, sort: sort, ct: ct);
            var shelvesTask = _api.GetShelvesAsync(ct);
            var branchesTask = _api.GetBranchesAsync(ct: ct);

            await Task.WhenAll(booksTask, shelvesTask, branchesTask);

            model.Result = booksTask.Result ?? model.Result;
            model.Shelves = shelvesTask.Result ?? new List<ShelfDto>();
            model.Branches = branchesTask.Result ?? new List<BranchDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            TempData["Error"] = "Không tải được danh mục sách từ Library API. Vui lòng thử lại sau.";
        }

        return View(model);
    }

    [OutputCache(PolicyName = PublicPageOutputCachePolicy.PolicyName)]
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

        var model = new BookDetailsViewModel { Book = book };
        try
        {
            var branchesTask = _api.GetBranchesAsync(ct: ct);
            var recommendationsTask = _api.GetBookRecommendationsAsync(id, 4, ct);
            await Task.WhenAll(branchesTask, recommendationsTask);
            model.Branches = branchesTask.Result ?? new List<BranchDto>();
            model.Recommendations = recommendationsTask.Result ?? new List<BookDto>();
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
        }

        var userId = User.GetUserId();
        if (userId is not null)
        {
            try
            {
                var reservations = await _api.GetUserReservationsAsync(userId.Value, null, ct);
                model.ActiveReservation = reservations?.FirstOrDefault(r =>
                    r.BookId == book.Id
                    && r.Status is ReservationStatus.Pending or ReservationStatus.Reserved or ReservationStatus.Borrowed or ReservationStatus.Waitlisted);
            }
            catch (Exception) when (!ct.IsCancellationRequested)
            {
            }
        }

        return View(model);
    }
}
