using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Library.Contracts.Dtos;
using Library.Contracts.Enums;
using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Library.IntegrationTests;

[Collection("api")]
public sealed class AdvancedFeaturesApiTests : IClassFixture<LibraryApiFactory>, IAsyncLifetime
{
    private static readonly Guid SeedUser = new("11111111-1111-1111-1111-111111111101");
    private static readonly Guid SeedAdmin = new("11111111-1111-1111-1111-111111111104");
    private static readonly Guid SeedBook = new("22222222-2222-2222-2222-222222222201");
    private static readonly Guid CenterBranch = new("55555555-5555-5555-5555-555555555501");

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly LibraryApiFactory _factory;
    private readonly List<Guid> _branches = new();

    public AdvancedFeaturesApiTests(LibraryApiFactory factory) => _factory = factory;

    public Task InitializeAsync() => Task.CompletedTask;

    public async Task DisposeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        await db.TransferRequests.ExecuteDeleteAsync();
        await db.Notifications.ExecuteDeleteAsync();
        await db.AuditLogs.ExecuteDeleteAsync();
        await db.Reservations.ExecuteDeleteAsync();
        await db.BookCopies.ExecuteUpdateAsync(s => s
            .SetProperty(c => c.BranchId, CenterBranch)
            .SetProperty(c => c.Status, BookCopyStatus.Available));
        if (_branches.Count > 0)
        {
            await db.Branches.Where(b => _branches.Contains(b.Id)).ExecuteDeleteAsync();
        }
    }

    [IntegrationFact]
    public async Task Branches_SeedCentralBranch_WithInventory()
    {
        var client = CreateClient();
        var branches = await client.GetFromJsonAsync<List<BranchDto>>("/branches", JsonOptions);

        Assert.NotNull(branches);
        var center = Assert.Single(branches!, b => b.Code == "TT");
        Assert.Equal(CenterBranch, center.Id);
        Assert.True(center.CopyCount > 0);
    }

    [IntegrationFact]
    public async Task Transfer_RejectAndComplete_UpdatesCopyLifecycle()
    {
        var admin = CreateClient(SeedAdmin);
        var branchResponse = await admin.PostAsJsonAsync("/branches", new BranchUpsertRequest
        {
            Code = "T" + Guid.NewGuid().ToString("N")[..8],
            Name = "Chi nhanh test",
            Address = "Dia chi test",
            Phone = "0900000000",
            IsActive = true
        });
        branchResponse.EnsureSuccessStatusCode();
        var branch = await branchResponse.Content.ReadFromJsonAsync<BranchDto>(JsonOptions);
        _branches.Add(branch!.Id);

        var copies = await admin.GetFromJsonAsync<List<AdminBookCopyDto>>("/admin/copies?includeArchived=false", JsonOptions);
        var copy = copies!.First(c => c.Status == BookCopyStatus.Available && c.BranchId == CenterBranch);

        var first = await admin.PostAsJsonAsync("/transfers", new CreateTransferRequest
        {
            BookCopyId = copy.Id,
            ToBranchId = branch.Id,
            Note = "test"
        });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        var created = await first.Content.ReadFromJsonAsync<TransferDto>(JsonOptions);
        Assert.Equal(TransferStatus.Pending, created!.Status);

        var rejected = await admin.PostAsync($"/transfers/{created.Id}/reject", null);
        rejected.EnsureSuccessStatusCode();
        var rejectedDto = await rejected.Content.ReadFromJsonAsync<TransferDto>(JsonOptions);
        Assert.Equal(TransferStatus.Rejected, rejectedDto!.Status);

        var second = await admin.PostAsJsonAsync("/transfers", new CreateTransferRequest { BookCopyId = copy.Id, ToBranchId = branch.Id });
        second.EnsureSuccessStatusCode();
        var secondDto = await second.Content.ReadFromJsonAsync<TransferDto>(JsonOptions);
        (await admin.PostAsync($"/transfers/{secondDto!.Id}/approve", null)).EnsureSuccessStatusCode();
        var completed = await admin.PostAsync($"/transfers/{secondDto.Id}/complete", null);
        completed.EnsureSuccessStatusCode();
        var completedDto = await completed.Content.ReadFromJsonAsync<TransferDto>(JsonOptions);
        Assert.Equal(TransferStatus.Completed, completedDto!.Status);

        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var moved = await db.BookCopies.AsNoTracking().FirstAsync(c => c.Id == copy.Id);
        Assert.Equal(branch.Id, moved.BranchId);
        Assert.Equal(BookCopyStatus.Available, moved.Status);
    }

    [IntegrationFact]
    public async Task Renew_WhenBorrowed_ExtendsOnceThenRejectsSecondAttempt()
    {
        var reader = CreateClient(SeedUser);
        var create = await reader.PostAsJsonAsync("/reservations", new CreateReservationRequest { UserId = SeedUser, BookId = SeedBook });
        create.EnsureSuccessStatusCode();
        var reservation = await create.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            var booked = await db.Reservations.FirstAsync(r => r.Id == reservation!.Id);
            booked.Status = ReservationStatus.Borrowed;
            booked.BorrowedAt = DateTime.UtcNow.AddDays(-1);
            booked.DueDate = DateTime.UtcNow.AddDays(13);
            await db.SaveChangesAsync();
        }

        var renew = await reader.PostAsync($"/reservations/{reservation!.Id}/renew", null);
        Assert.Equal(HttpStatusCode.OK, renew.StatusCode);
        var renewed = await renew.Content.ReadFromJsonAsync<ReservationDto>(JsonOptions);
        Assert.Equal(1, renewed!.RenewCount);
        Assert.NotNull(renewed.RenewedAt);
        Assert.True(renewed.DueDate > DateTime.UtcNow.AddDays(25));

        var second = await reader.PostAsync($"/reservations/{reservation.Id}/renew", null);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [IntegrationFact]
    public async Task Notifications_ListMarkReadAndUnreadCount()
    {
        var notificationId = Guid.NewGuid();
        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            db.Notifications.Add(new Notification
            {
                Id = notificationId,
                UserId = SeedUser,
                Title = "Test notification",
                Message = "Noi dung",
                Type = NotificationType.General,
                CreatedAt = DateTime.UtcNow
            });
            await db.SaveChangesAsync();
        }

        var reader = CreateClient(SeedUser);
        var list = await reader.GetFromJsonAsync<List<NotificationDto>>("/notifications", JsonOptions);
        Assert.Contains(list!, n => n.Id == notificationId && !n.IsRead);

        var read = await reader.PostAsync($"/notifications/{notificationId}/read", null);
        read.EnsureSuccessStatusCode();
        var dto = await read.Content.ReadFromJsonAsync<NotificationDto>(JsonOptions);
        Assert.True(dto!.IsRead);

        var unread = await reader.GetFromJsonAsync<JsonElement>("/notifications/unread-count", JsonOptions);
        Assert.Equal(0, unread.GetProperty("count").GetInt32());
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
}
