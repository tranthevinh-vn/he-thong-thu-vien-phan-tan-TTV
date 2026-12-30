using System.Net;
using System.Text;
using Library.Client.Web.Controllers;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.Tests;

public class PublicShelfNavigationTests
{
    [Fact]
    public void ShelvesIndex_RedirectsToBooks()
    {
        var result = Assert.IsType<RedirectToActionResult>(new ShelvesController().Index());

        Assert.Equal("Index", result.ActionName);
        Assert.Equal("Books", result.ControllerName);
        Assert.True(result.Permanent);
        Assert.Null(result.RouteValues);
    }

    [Fact]
    public void ShelvesDetails_RedirectsToBooksWithShelfId()
    {
        var shelfId = Guid.NewGuid();

        var result = Assert.IsType<RedirectToActionResult>(new ShelvesController().Details(shelfId));

        Assert.Equal("Index", result.ActionName);
        Assert.Equal("Books", result.ControllerName);
        Assert.True(result.Permanent);
        Assert.Equal(shelfId, result.RouteValues!["shelfId"]);
        Assert.False(result.RouteValues.ContainsKey("page"));
    }

    [Fact]
    public void ShelvesDetails_RedirectPreservesPage()
    {
        var shelfId = Guid.NewGuid();

        var result = Assert.IsType<RedirectToActionResult>(new ShelvesController().Details(shelfId, 3));

        Assert.Equal(shelfId, result.RouteValues!["shelfId"]);
        Assert.Equal(3, result.RouteValues["page"]);
    }

    [Fact]
    public async Task BooksIndex_LoadsShelvesWithoutCategories()
    {
        var shelfId = Guid.NewGuid();
        var handler = new TestHttpHandler(request => request.RequestUri!.AbsolutePath switch
        {
            "/books" => JsonResponse("""{"items":[],"page":1,"pageSize":12,"total":0}"""),
            "/shelves" => JsonResponse($$"""[{"id":"{{shelfId}}","name":"Tủ sách Bác Hồ","areaCode":"LS"}]"""),
            "/branches" => JsonResponse("[]"),
            _ => new HttpResponseMessage(HttpStatusCode.NotFound)
        });
        var controller = new BooksController(CreateClient(handler));

        var result = Assert.IsType<ViewResult>(
            await controller.Index("hồ", shelfId, true, null, null, null, null, null, null));

        var model = Assert.IsType<BooksIndexViewModel>(result.Model);
        Assert.Equal(shelfId, model.ShelfId);
        Assert.Equal("Tủ sách Bác Hồ", Assert.Single(model.Shelves).Name);
        Assert.Empty(model.Branches);

        Assert.Contains(handler.Requests, r => r.RequestUri!.AbsolutePath == "/shelves");
        Assert.DoesNotContain(handler.Requests, r => r.RequestUri!.AbsolutePath == "/books/categories");

        var booksRequest = handler.Requests.Single(r => r.RequestUri!.AbsolutePath == "/books");
        var query = booksRequest.RequestUri!.Query;
        Assert.Contains($"shelfId={shelfId}", query);
        Assert.Contains("availableOnly=true", query);
        Assert.Contains("q=", query);
        Assert.DoesNotContain("category=", query);
    }

    private static LibraryApiClient CreateClient(TestHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://api.local") });

    private static HttpResponseMessage JsonResponse(string json) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(json, Encoding.UTF8, "application/json")
    };
}
