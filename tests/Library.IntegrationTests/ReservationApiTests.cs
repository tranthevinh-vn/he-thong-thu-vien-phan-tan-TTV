using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.IntegrationTests;

[Collection("api")]
public sealed class ReservationApiTests : IClassFixture<LibraryApiFactory>, IAsyncLifetime
{
    private static readonly Guid SeedUser = new("11111111-1111-1111-1111-111111111101");
    private static readonly Guid OtherUser = new("11111111-1111-1111-1111-111111111102");
    private static readonly Guid SeedLibrarian = new("11111111-1111-1111-1111-111111111104");
    private static readonly Guid SeedBook = new("22222222-2222-2222-2222-222222222201");

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly LibraryApiFactory _factory;

    public ReservationApiTests(LibraryApiFactory factory)
    {
        _factory = factory;
    }

    public Task InitializeAsync() => CleanupAsync();

    public Task DisposeAsync() => CleanupAsync();

    [IntegrationFact]
    public async Task CreateAndGet_ReturnsPending()
    {
        var client = CreateClient();

        var response = await client.PostAsJsonAsync("/reservations", new CreateReservationRequest
        {
            UserId = SeedUser,
            BookId = SeedBook
        });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);

        var created = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        Assert.NotNull(created);
        Assert.Equal(ReservationStatus.Pending, created!.Status);

        var fetched = await client.GetFromJsonAsync<ReservationDto>($"/reservations/{created.Id}", JsonOptions);
        Assert.NotNull(fetched);
        Assert.Equal(ReservationStatus.Pending, fetched!.Status);
        Assert.Equal("Chí Phèo", fetched.BookTitle);
    }

    [IntegrationFact]
    public async Task Create_DuplicateActive_ReturnsConflict()
    {
        var client = CreateClient(SeedUser);
        await CreatePendingAsync(client);

        var response = await client.PostAsJsonAsync("/reservations", new CreateReservationRequest
        {
            UserId = SeedUser,
            BookId = SeedBook
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<ApiError>(JsonOptions);
        Assert.Equal("Bạn đã có đơn đặt mượn đang hoạt động cho cuốn sách này.", error!.Error);
    }

    [IntegrationFact]
    public async Task Create_WhenExistingIsCancelled_ReturnsAccepted()
    {
        var client = CreateClient(SeedUser);
        var firstId = await CreatePendingAsync(client);
        (await client.PostAsync($"/reservations/{firstId}/cancel", null)).EnsureSuccessStatusCode();

        var response = await client.PostAsJsonAsync("/reservations", new CreateReservationRequest
        {
            UserId = SeedUser,
            BookId = SeedBook
        });

        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    [IntegrationFact]
    public async Task Borrow_WhenPending_ReturnsConflict()
    {
        var client = CreateClient(SeedLibrarian);
        var id = await CreatePendingAsync(client);

        var response = await client.PostAsync($"/reservations/{id}/borrow", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [IntegrationFact]
    public async Task Borrow_WithoutUser_ReturnsUnauthorized()
    {
        var noUserClient = CreateClient();
        var id = await CreatePendingAsync(noUserClient);
        await MarkReservedAsync(id);

        var response = await noUserClient.PostAsync($"/reservations/{id}/borrow", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [IntegrationFact]
    public async Task Borrow_ByReader_ReturnsForbidden()
    {
        var readerClient = CreateClient(SeedUser);
        var id = await CreatePendingAsync(readerClient);
        await MarkReservedAsync(id);

        var response = await readerClient.PostAsync($"/reservations/{id}/borrow", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [IntegrationFact]
    public async Task Borrow_WhenReserved_MarksBorrowedWithLoanDates()
    {
        var client = CreateClient(SeedLibrarian);
        var id = await CreatePendingAsync(client);
        var copyId = await MarkReservedAsync(id);
        var beforeBorrow = DateTime.UtcNow;

        var response = await client.PostAsync($"/reservations/{id}/borrow", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        Assert.Equal(ReservationStatus.Borrowed, dto!.Status);
        Assert.NotNull(dto.BorrowedAt);
        Assert.NotNull(dto.DueDate);
        Assert.Null(dto.ReturnedAt);
        Assert.Equal(14, (dto.DueDate!.Value - dto.BorrowedAt!.Value).TotalDays, 3);
        Assert.True(dto.BorrowedAt.Value >= beforeBorrow.AddSeconds(-1));

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var copy = await db.BookCopies.AsNoTracking().FirstAsync(c => c.Id == copyId);
        Assert.Equal(BookCopyStatus.Borrowed, copy.Status);
    }

    [IntegrationFact]
    public async Task Return_WhenBorrowed_ReleasesCopyAndSetsReturnedAt()
    {
        var client = CreateClient(SeedLibrarian);
        var id = await CreatePendingAsync(client);
        var copyId = await MarkReservedAsync(id);
        (await client.PostAsync($"/reservations/{id}/borrow", null)).EnsureSuccessStatusCode();

        var response = await client.PostAsync($"/reservations/{id}/return", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        Assert.Equal(ReservationStatus.Returned, dto!.Status);
        Assert.NotNull(dto.ReturnedAt);
        Assert.NotNull(dto.BorrowedAt);
        Assert.NotNull(dto.DueDate);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var copy = await db.BookCopies.AsNoTracking().FirstAsync(c => c.Id == copyId);
        Assert.Equal(BookCopyStatus.Available, copy.Status);
    }

    [IntegrationFact]
    public async Task Return_WhenNotBorrowed_ReturnsConflict()
    {
        var client = CreateClient(SeedLibrarian);
        var id = await CreatePendingAsync(client);

        var response = await client.PostAsync($"/reservations/{id}/return", null);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [IntegrationFact]
    public async Task Return_ByReader_ReturnsForbidden()
    {
        var librarianClient = CreateClient(SeedLibrarian);
        var id = await CreatePendingAsync(librarianClient);
        await MarkReservedAsync(id);
        (await librarianClient.PostAsync($"/reservations/{id}/borrow", null)).EnsureSuccessStatusCode();

        var readerClient = CreateClient(SeedUser);
        var response = await readerClient.PostAsync($"/reservations/{id}/return", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var status = await db.Reservations.Where(r => r.Id == id).Select(r => r.Status).FirstAsync();
        Assert.Equal(ReservationStatus.Borrowed, status);
    }

    [IntegrationFact]
    public async Task Cancel_WhenReserved_ByOwner_ReleasesCopy()
    {
        var client = CreateClient(SeedUser);
        var id = await CreatePendingAsync(client);
        var copyId = await MarkReservedAsync(id);

        var response = await client.PostAsync($"/reservations/{id}/cancel", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        Assert.Equal(ReservationStatus.Cancelled, dto!.Status);
        Assert.Equal("Người đọc hủy đơn", dto.RejectReason);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var copy = await db.BookCopies.AsNoTracking().FirstAsync(c => c.Id == copyId);
        Assert.Equal(BookCopyStatus.Available, copy.Status);
    }

    [IntegrationFact]
    public async Task Cancel_WhenPending_ByOwner_ReturnsCancelled()
    {
        var client = CreateClient(SeedUser);
        var id = await CreatePendingAsync(client);

        var response = await client.PostAsync($"/reservations/{id}/cancel", null);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var dto = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        Assert.Equal(ReservationStatus.Cancelled, dto!.Status);
        Assert.Equal("Người đọc hủy đơn", dto.RejectReason);
    }

    [IntegrationFact]
    public async Task Cancel_ByAnotherUser_ReturnsForbidden()
    {
        var client = CreateClient(SeedUser);
        var id = await CreatePendingAsync(client);

        var otherClient = CreateClient(OtherUser);
        var response = await otherClient.PostAsync($"/reservations/{id}/cancel", null);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [IntegrationFact]
    public async Task AllReservations_IncludeReaderAndFilterByStatus()
    {
        var client = CreateClient(SeedUser);
        var id = await CreatePendingAsync(client);

        var list = await client.GetFromJsonAsync<List<ReservationDto>>(
            "/reservations?status=Pending&take=200",
            JsonOptions);

        Assert.NotNull(list);
        var item = Assert.Single(list!, r => r.Id == id);
        Assert.Equal(ReservationStatus.Pending, item.Status);
        Assert.False(string.IsNullOrWhiteSpace(item.UserName));
        Assert.False(string.IsNullOrWhiteSpace(item.UserEmail));
    }

    [IntegrationFact]
    public async Task ConcurrentUpdate_ThrowsConcurrencyException()
    {
        var client = CreateClient();
        var id = await CreatePendingAsync(client);

        using var scope1 = _factory.Services.CreateScope();
        using var scope2 = _factory.Services.CreateScope();
        var db1 = scope1.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var db2 = scope2.ServiceProvider.GetRequiredService<LibraryDbContext>();

        var first = await db1.Reservations.FirstAsync(r => r.Id == id);
        var second = await db2.Reservations.FirstAsync(r => r.Id == id);

        first.RejectReason = "Cập nhật lần 1";
        second.RejectReason = "Cập nhật lần 2";

        await db1.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => db2.SaveChangesAsync());
    }

    private HttpClient CreateClient(Guid? userId = null)
    {
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-Api-Key", "test-api-key");
        if (userId is not null)
        {
            client.DefaultRequestHeaders.Add("X-User-Id", userId.Value.ToString());
        }

        return client;
    }

    private static async Task<Guid> CreatePendingAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/reservations", new CreateReservationRequest
        {
            UserId = SeedUser,
            BookId = SeedBook
        });
        response.EnsureSuccessStatusCode();

        var dto = await response.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        return dto!.Id;
    }

    private async Task<Guid> MarkReservedAsync(Guid reservationId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

        var copy = await db.BookCopies
            .FirstAsync(c => c.BookId == SeedBook && c.Status == BookCopyStatus.Available);
        copy.Status = BookCopyStatus.Reserved;

        var reservation = await db.Reservations.FirstAsync(r => r.Id == reservationId);
        reservation.Status = ReservationStatus.Reserved;
        reservation.BookCopyId = copy.Id;
        reservation.ProcessedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return copy.Id;
    }

    private async Task CleanupAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        await db.AuditLogs.ExecuteDeleteAsync();
        await db.Reservations.ExecuteDeleteAsync();
        await db.BookCopies.ExecuteUpdateAsync(s => s.SetProperty(c => c.Status, BookCopyStatus.Available));
    }

    private sealed record ApiError(string? Error);
}

