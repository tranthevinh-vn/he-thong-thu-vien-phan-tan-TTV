using System.Net;
using System.Text;
using Library.Client.Web.Services;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;

namespace Library.Tests;

public class LibraryApiClientTests
{
    [Fact]
    public async Task GetBooksAsync_BuildsAllFilterParameters()
    {
        var handler = JsonHandler("""{"items":[],"page":2,"pageSize":12,"total":0}""");
        var client = CreateClient(handler);
        var shelfId = Guid.NewGuid();

        var result = await client.GetBooksAsync("distributed", 2, 12, "Network", shelfId, true);

        Assert.NotNull(result);
        var uri = handler.Requests[0].RequestUri!.ToString();
        Assert.Contains("page=2", uri);
        Assert.Contains("pageSize=12", uri);
        Assert.Contains("q=distributed", uri);
        Assert.Contains("category=Network", uri);
        Assert.Contains($"shelfId={shelfId}", uri);
        Assert.Contains("availableOnly=true", uri);
    }

    [Fact]
    public async Task GetAllReservationsAsync_IncludesStatusAndTake()
    {
        var handler = JsonHandler("[]");
        var client = CreateClient(handler);

        await client.GetAllReservationsAsync("Pending", 50);

        var uri = handler.Requests[0].RequestUri!.ToString();
        Assert.Contains("/reservations?take=50", uri);
        Assert.Contains("status=Pending", uri);
    }

    [Fact]
    public async Task GetBookAsync_ReturnsNull_OnNotFound()
    {
        var client = CreateClient(JsonHandler("{}", HttpStatusCode.NotFound));

        Assert.Null(await client.GetBookAsync(Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateReservationAsync_ReturnsNull_OnApiError()
    {
        var client = CreateClient(JsonHandler("""{"error":"bad"}""", HttpStatusCode.BadRequest));

        Assert.Null(await client.CreateReservationAsync(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public async Task CreateReservationAsync_PostsUserAndBook()
    {
        var reservationId = Guid.NewGuid();
        var handler = JsonHandler(
            $$"""{"id":"{{reservationId}}","userId":"{{Guid.NewGuid()}}","bookId":"{{Guid.NewGuid()}}","bookTitle":"Book","status":"Pending","createdAt":"2026-01-01T00:00:00Z"}""",
            HttpStatusCode.Accepted);
        var client = CreateClient(handler);
        var userId = Guid.NewGuid();
        var bookId = Guid.NewGuid();

        var result = await client.CreateReservationAsync(userId, bookId);

        Assert.NotNull(result);
        Assert.Equal(reservationId, result!.Id);
        Assert.Equal(ReservationStatus.Pending, result.Status);

        var request = handler.Requests[0];
        Assert.Equal(HttpMethod.Post, request.Method);
        var body = await request.Content!.ReadAsStringAsync();
        Assert.Contains(userId.ToString(), body);
        Assert.Contains(bookId.ToString(), body);
    }

    [Fact]
    public async Task CancelAsync_ReturnsNull_WhenTransportFails()
    {
        var handler = new TestHttpHandler(_ => throw new HttpRequestException("down"));
        var client = CreateClient(handler);

        Assert.Null(await client.CancelAsync(Guid.NewGuid()));
    }

    private static LibraryApiClient CreateClient(TestHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://api.local") });

    private static TestHttpHandler JsonHandler(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
}
