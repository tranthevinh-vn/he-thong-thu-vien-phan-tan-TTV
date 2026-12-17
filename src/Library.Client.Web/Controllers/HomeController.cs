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
        var model = new HomeLandingViewModel();

        try
        {
            var shelvesTask = _api.GetShelvesAsync(ct);
            var booksTask = _api.GetBooksAsync(null, 1, 8, ct: ct);
            await Task.WhenAll(shelvesTask, booksTask);

            var shelves = shelvesTask.Result;
            var books = booksTask.Result;

            if (shelves is null || books is null)
            {
                model = MockLibraryData.Build();
                model.IsFallback = true;
            }
            else
            {
                model.Shelves = shelves.Select(ToShelf).ToList();
                model.FeaturedBooks = books.Items?.Select(BookCardViewModel.FromDto).ToList() ?? new();
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // API chưa sẵn sàng: dùng dữ liệu mẫu và báo rõ trên giao diện.
            model = MockLibraryData.Build();
            model.IsFallback = true;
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
