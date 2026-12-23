using System.Text.Json;
using Library.Contracts.Enums;
using Library.Contracts.Events;
using Library.Contracts.Messaging;
using Library.Contracts.Options;
using Library.Data;
using Library.Data.Entities;
using Library.Data.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Library.Api.Services;

public sealed class ReservationExpiryService : BackgroundService
{
    private const int BatchSize = 100;
    private const string ExpiryReason = "Hết hạn giữ sách";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ReservationOptions _options;
    private readonly ILogger<ReservationExpiryService> _logger;

    public ReservationExpiryService(
        IServiceScopeFactory scopeFactory,
        IOptions<ReservationOptions> options,
        ILogger<ReservationExpiryService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(1, _options.ExpiryCheckMinutes));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var expired = await ExpireBatchAsync(stoppingToken);
                if (expired > 0)
                {
                    _logger.LogInformation("Đã giải phóng {Count} đơn giữ sách hết hạn", expired);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi xử lý đơn giữ sách hết hạn");
            }

            try
            {
                await Task.Delay(interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private async Task<int> ExpireBatchAsync(CancellationToken ct)
    {
        var holdHours = Math.Max(1, _options.HoldHours);
        var cutoff = DateTime.UtcNow.AddHours(-holdHours);

        List<Guid> ids;
        using (var scope = _scopeFactory.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            ids = await db.Reservations
                .AsNoTracking()
                .Where(r => r.Status == ReservationStatus.Reserved
                    && r.ProcessedAt != null
                    && r.ProcessedAt < cutoff)
                .OrderBy(r => r.ProcessedAt)
                .Take(BatchSize)
                .Select(r => r.Id)
                .ToListAsync(ct);
        }

        var expired = 0;
        foreach (var id in ids)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
            if (await ExpireOneAsync(db, id, cutoff, ct))
            {
                expired++;
            }
        }

        return expired;
    }

    private async Task<bool> ExpireOneAsync(LibraryDbContext db, Guid id, DateTime cutoff, CancellationToken ct)
    {
        var reservation = await db.Reservations
            .Include(r => r.BookCopy)
            .FirstOrDefaultAsync(r => r.Id == id, ct);

        if (reservation is null
            || reservation.Status != ReservationStatus.Reserved
            || reservation.ProcessedAt is null
            || reservation.ProcessedAt >= cutoff)
        {
            return false;
        }

        var now = DateTime.UtcNow;
        var oldStatus = reservation.Status;
        var correlationId = string.IsNullOrWhiteSpace(reservation.CorrelationId)
            ? Guid.NewGuid().ToString("N")
            : reservation.CorrelationId;

        reservation.Status = ReservationStatus.Rejected;
        reservation.RejectReason = ExpiryReason;

        if (reservation.BookCopy is { Status: BookCopyStatus.Reserved } copy)
        {
            copy.Status = BookCopyStatus.Available;
        }

        var entry = await db.WaitlistEntries.FirstOrDefaultAsync(w => w.ReservationId == reservation.Id, ct);
        if (entry is not null && entry.Status == WaitlistStatus.Offered)
        {
            entry.Status = WaitlistStatus.Expired;
            entry.UpdatedAt = now;
        }

        db.Notifications.Add(new Notification
        {
            Id = Guid.NewGuid(),
            UserId = reservation.UserId,
            Title = "Hết hạn giữ sách",
            Message = "Thời gian giữ sách cho bạn đã hết hạn. Bản sách đã được chuyển cho người tiếp theo trong danh sách chờ.",
            Type = NotificationType.General,
            ReservationId = reservation.Id,
            CreatedAt = now
        });

        db.AuditLogs.Add(new AuditLog
        {
            Id = Guid.NewGuid(),
            ReservationId = reservation.Id,
            Event = "reservation.expired",
            Status = reservation.Status.ToString(),
            Timestamp = now,
            CorrelationId = correlationId
        });

        var evt = new ReservationStatusChanged
        {
            MessageId = Guid.NewGuid(),
            ReservationId = reservation.Id,
            OldStatus = oldStatus.ToString(),
            NewStatus = reservation.Status.ToString(),
            Reason = ExpiryReason,
            CorrelationId = correlationId,
            OccurredAt = now
        };

        db.OutboxMessages.Add(new OutboxMessage
        {
            Id = Guid.NewGuid(),
            Type = RoutingKeys.ReservationStatusChanged,
            Payload = JsonSerializer.Serialize(evt, MessagingJson.Options),
            OccurredAt = now,
            CorrelationId = correlationId
        });

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogInformation("Bỏ qua reservation {ReservationId} do thay đổi đồng thời", id);
            return false;
        }

        try
        {
            await WaitlistAllocator.TryAllocateNextAsync(db, reservation.BookId, DateTime.UtcNow, correlationId, _options.HoldHours, ct);
        }
        catch (DbUpdateConcurrencyException)
        {
        }

        return true;
    }
}
