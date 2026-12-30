using System.Diagnostics;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Options;

namespace Library.Client.Web.Controllers;

public class HomeController : Controller
{
    private readonly LibraryApiClient _api;
    private readonly LibraryInfoOptions _libraryInfo;

    public HomeController(LibraryApiClient api, IOptions<LibraryInfoOptions> libraryInfo)
    {
        _api = api;
        _libraryInfo = libraryInfo.Value;
    }

    [OutputCache(PolicyName = PublicPageOutputCachePolicy.PolicyName)]
    public async Task<IActionResult> Index(CancellationToken ct = default)
    {
        var model = new HomeLandingViewModel();

        try
        {
            var shelvesTask = _api.GetShelvesAsync(ct);
            var booksTask = _api.GetBooksAsync(null, 1, 8, featuredOnly: true, ct: ct);
            var statisticsTask = _api.GetPublicStatisticsAsync(ct);
            await Task.WhenAll(shelvesTask, booksTask, statisticsTask);

            var shelves = shelvesTask.Result;
            var books = booksTask.Result;
            var statistics = statisticsTask.Result;

            if (shelves is null || books is null || statistics is null)
            {
                model = MockLibraryData.Build();
                model.IsFallback = true;
            }
            else
            {
                model.Shelves = shelves.Select(ToShelf).ToList();
                model.FeaturedBooks = books.Items?.Select(BookCardViewModel.FromDto).ToList() ?? new();
                model.TotalTitles = statistics.TotalTitles;
                model.TotalCopies = statistics.TotalCopies;
                model.AvailableCopies = statistics.AvailableCopies;
                model.TotalShelves = statistics.TotalShelves;
            }
        }
        catch (Exception) when (!ct.IsCancellationRequested)
        {
            // API chưa sẵn sàng: dùng dữ liệu mẫu và báo rõ trên giao diện.
            model = MockLibraryData.Build();
            model.IsFallback = true;
        }

        model.OpeningHours = _libraryInfo.OpeningHours;
        model.OpeningDays = _libraryInfo.OpeningDays;

        return View(model);
    }

    [OutputCache(PolicyName = PublicPageOutputCachePolicy.PolicyName)]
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
