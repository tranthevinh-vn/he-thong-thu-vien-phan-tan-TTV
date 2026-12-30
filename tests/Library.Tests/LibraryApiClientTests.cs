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
    public async Task GetBooksAsync_AppendsFeaturedOnly()
    {
        var handler = JsonHandler("""{"items":[],"page":1,"pageSize":8,"total":0}""");
        var client = CreateClient(handler);

        await client.GetBooksAsync(null, 1, 8, featuredOnly: true);

        var uri = handler.Requests[0].RequestUri!.ToString();
        Assert.Contains("featuredOnly=true", uri);
    }

    [Fact]
    public async Task GetPublicStatisticsAsync_ReadsPublicStatistics()
    {
        var handler = JsonHandler("""{"totalTitles":100,"totalCopies":300,"availableCopies":260,"totalShelves":7}""");
        var client = CreateClient(handler);

        var result = await client.GetPublicStatisticsAsync();

        Assert.NotNull(result);
        Assert.Equal(100, result!.TotalTitles);
        Assert.Equal(300, result.TotalCopies);
        Assert.Equal(260, result.AvailableCopies);
        Assert.Equal(7, result.TotalShelves);
        Assert.Equal("/statistics/public", handler.Requests[0].RequestUri!.AbsolutePath);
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
    public async Task CreateReservationAsync_ReturnsApiError_OnApiError()
    {
        var client = CreateClient(JsonHandler("""{"error":"bad"}""", HttpStatusCode.BadRequest));

        var result = await client.CreateReservationAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.False(result.Success);
        Assert.Null(result.Reservation);
        Assert.Equal("bad", result.Error);
    }

    [Fact]
    public async Task CreateReservationAsync_UsesDefaultError_WhenErrorBodyMissing()
    {
        var client = CreateClient(JsonHandler("", HttpStatusCode.InternalServerError));

        var result = await client.CreateReservationAsync(Guid.NewGuid(), Guid.NewGuid());

        Assert.False(result.Success);
        Assert.Equal("Không tạo được đơn đặt mượn.", result.Error);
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

        Assert.True(result.Success);
        Assert.NotNull(result.Reservation);
        Assert.Null(result.Error);
        Assert.Equal(reservationId, result.Reservation!.Id);
        Assert.Equal(ReservationStatus.Pending, result.Reservation.Status);

        var request = handler.Requests[0];
        Assert.Equal(HttpMethod.Post, request.Method);
        var body = await request.Content!.ReadAsStringAsync();
        Assert.Contains(userId.ToString(), body);
        Assert.Contains(bookId.ToString(), body);
    }

    [Fact]
    public async Task CancelAsync_ReturnsError_WhenTransportFails()
    {
        var handler = new TestHttpHandler(_ => throw new HttpRequestException("down"));
        var client = CreateClient(handler);

        var result = await client.CancelAsync(Guid.NewGuid());

        Assert.False(result.Success);
        Assert.Null(result.Reservation);
        Assert.Equal("Không kết nối được Library API. Vui lòng thử lại sau.", result.Error);
    }

    [Fact]
    public async Task BorrowAsync_ReturnsServerError_FromApi()
    {
        var handler = JsonHandler(
            """{"error":"Chỉ thủ thư mới được thực hiện thao tác này."}""",
            HttpStatusCode.Forbidden);
        var client = CreateClient(handler);

        var result = await client.BorrowAsync(Guid.NewGuid());

        Assert.False(result.Success);
        Assert.Equal("Chỉ thủ thư mới được thực hiện thao tác này.", result.Error);
        Assert.Equal(HttpMethod.Post, handler.Requests[0].Method);
    }

    private static LibraryApiClient CreateClient(TestHttpHandler handler) =>
        new(new HttpClient(handler) { BaseAddress = new Uri("http://api.local") });

    private static TestHttpHandler JsonHandler(string json, HttpStatusCode status = HttpStatusCode.OK) =>
        new(_ => new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
}
