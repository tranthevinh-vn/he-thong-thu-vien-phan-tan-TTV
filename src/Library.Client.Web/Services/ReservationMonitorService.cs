using Library.Client.Web.Hubs;
using Library.Client.Web.Services;
using Library.Contracts.Enums;
using Microsoft.AspNetCore.SignalR;

namespace Library.Client.Web.Services;

public sealed class ReservationMonitorService : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(5);

    private readonly IHubContext<NotificationHub> _hub;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ReservationMonitorService> _logger;

    private readonly Dictionary<Guid, ReservationStatus> _snapshot = new();

    public ReservationMonitorService(
        IHubContext<NotificationHub> hub,
        IServiceScopeFactory scopeFactory,
        ILogger<ReservationMonitorService> logger)
    {
        _hub = hub;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await DetectChangesAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "Không kiểm tra được thay đổi đơn đặt mượn");
            }

            try
            {
                await Task.Delay(PollInterval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task DetectChangesAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<LibraryApiClient>();

        var recent = await api.GetRecentReservationsAsync(50, ct);
        if (recent is null)
        {
            return;
        }

        foreach (var reservation in recent)
        {
            if (!_snapshot.TryGetValue(reservation.Id, out var previous))
            {
                _snapshot[reservation.Id] = reservation.Status;
                continue;
            }

            if (previous == reservation.Status)
            {
                continue;
            }

            _snapshot[reservation.Id] = reservation.Status;

            var payload = new
            {
                id = reservation.Id,
                userId = reservation.UserId,
                bookTitle = reservation.BookTitle,
                status = reservation.Status.ToString(),
                processedAt = reservation.ProcessedAt,
                rejectReason = reservation.RejectReason
            };

            await _hub.Clients.Group(NotificationHub.UserGroup(reservation.UserId))
                .SendAsync("reservationUpdated", payload, ct);

            await _hub.Clients.Group(NotificationHub.LibrariansGroup)
                .SendAsync("adminReservationUpdated", payload, ct);

            _logger.LogInformation(
                "Thông báo thay đổi reservation {ReservationId}: {Old} -> {New}",
                reservation.Id, previous, reservation.Status);
        }
    }
}
