using System.Net;
using System.Text;
using Library.Client.Web.Controllers;
using Library.Client.Web.Models;
using Library.Client.Web.Services;
using Library.Contracts.Options;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Library.Tests;

public class HomeControllerTests
{
    [Fact]
    public async Task Index_UsesFeaturedBooksPublicStatisticsAndOpeningHours()
    {
        var handler = new RoutingHandler(request =>
        {
            var path = request.RequestUri!.AbsolutePath;
            if (path == "/shelves")
            {
                return Json("""[{"id":"44444444-4444-4444-4444-444444444401","name":"Văn học Việt Nam","areaCode":"Khu A","description":"Mô tả","animal":"deer","isRestocking":false}]""");
            }

            if (path == "/books")
            {
                Assert.Contains("featuredOnly=true", request.RequestUri.Query);
                return Json("""{"items":[{"id":"22222222-2222-2222-2222-222222222201","title":"Chí Phèo","author":"Nam Cao","coverTheme":"architecture","coverImageUrl":"/images/covers/chi-pheo.jpg","shelfName":"Văn học Việt Nam","totalCopies":3,"availableCopies":2,"isFeatured":true}],"page":1,"pageSize":8,"total":1}""");
            }

            if (path == "/statistics/public")
            {
                return Json("""{"totalTitles":100,"totalCopies":300,"availableCopies":266,"totalShelves":7}""");
            }

            return new HttpResponseMessage(HttpStatusCode.NotFound);
        });
        var api = new LibraryApiClient(new HttpClient(handler) { BaseAddress = new Uri("http://api.local") });
        var controller = new HomeController(
            api,
            Options.Create(new LibraryInfoOptions { OpeningHours = "08:00–17:00", OpeningDays = "Thứ 2 – Thứ 6" }));

        var result = Assert.IsType<ViewResult>(await controller.Index());
        var model = Assert.IsType<HomeLandingViewModel>(result.Model);

        Assert.False(model.IsFallback);
        Assert.Equal(100, model.TotalTitles);
        Assert.Equal(300, model.TotalCopies);
        Assert.Equal(266, model.AvailableCopies);
        Assert.Equal(7, model.TotalShelves);
        Assert.Equal("08:00–17:00", model.OpeningHours);
        Assert.Equal("Thứ 2 – Thứ 6", model.OpeningDays);
        Assert.Single(model.Shelves);
        var book = Assert.Single(model.FeaturedBooks);
        Assert.Equal("Chí Phèo", book.Title);
    }

    private static HttpResponseMessage Json(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

    private sealed class RoutingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _handler;

        public RoutingHandler(Func<HttpRequestMessage, HttpResponseMessage> handler) => _handler = handler;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_handler(request));
    }
}
