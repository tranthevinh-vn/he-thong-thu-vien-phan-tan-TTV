using System.Diagnostics;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

public class HomeController : Controller
{
    private readonly LibraryApiClient _api;

    public HomeController(LibraryApiClient api) => _api = api;

    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var model = MockLibraryData.Build();

        try
        {
            var shelvesTask = _api.GetShelvesAsync(ct);
            var booksTask = _api.GetBooksAsync(null, 1, 8, ct: ct);
            await Task.WhenAll(shelvesTask, booksTask);

            var shelves = shelvesTask.Result;
            if (shelves is { Count: > 0 })
            {
                model.Shelves = shelves.Select(ToShelf).ToList();
            }

            var books = booksTask.Result;
            if (books is { Items.Count: > 0 })
            {
                model.FeaturedBooks = books.Items.Select(BookCardViewModel.FromDto).ToList();
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // API chưa sẵn sàng: giữ dữ liệu mẫu để landing page vẫn hoạt động.
        }

        return View(model);
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult ErrorStatus(int code)
    {
        Response.StatusCode = code;
        ViewData["StatusCode"] = code;
        return View();
    }

    private static ThematicShelfViewModel ToShelf(ShelfDto shelf) => new()
    {
        Id = shelf.Id.ToString(),
        Name = shelf.Name,
        AreaCode = shelf.AreaCode,
        Description = shelf.Description,
        Animal = shelf.Animal,
        IsRestocking = shelf.IsRestocking
    };
}
