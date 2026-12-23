using Library.Contracts.Enums;
using Library.Contracts.Options;
using Library.Data;
using Library.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Library.Api.Services;

public sealed class ReminderService : BackgroundService
{
    private const int BatchSize = 100;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ReminderOptions _options;
    private readonly ILogger<ReminderService> _logger;

    public ReminderService(
        IServiceScopeFactory scopeFactory,
        IOptions<ReminderOptions> options,
        ILogger<ReminderService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("Nhắc hạn trả sách đang tắt");
            return;
        }

        var interval = TimeSpan.FromMinutes(Math.Max(1, _options.CheckMinutes));
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CheckAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi gửi nhắc hạn trả sách");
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

    private async Task CheckAsync(CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var now = DateTime.UtcNow;
        var soonCutoff = now.AddHours(Math.Max(1, _options.DueSoonHours));
        var cutoff = now.AddHours(-24);

        var items = await db.Reservations
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Book)
            .Where(r => r.Status == ReservationStatus.Borrowed
                && r.DueDate != null
                && r.DueDate <= soonCutoff
                && !db.Notifications.Any(n => n.ReservationId == r.Id
                    && (n.Type == NotificationType.DueSoon || n.Type == NotificationType.Overdue)
                    && n.CreatedAt > cutoff))
            .OrderBy(r => r.DueDate)
            .Take(BatchSize)
            .ToListAsync(ct);

        foreach (var reservation in items)
        {
            var overdue = reservation.DueDate < now;
            var type = overdue ? NotificationType.Overdue : NotificationType.DueSoon;
            var title = overdue ? "Sách đã quá hạn trả" : "Sách sắp đến hạn trả";
            var dueText = reservation.DueDate!.Value.ToString("dd/MM/yyyy");
            var message = overdue
                ? $"Cuốn \"{reservation.Book.Title}\" đã quá hạn trả (hạn {dueText}). Vui lòng liên hệ thư viện để trả sách."
                : $"Cuốn \"{reservation.Book.Title}\" sẽ đến hạn trả vào ngày {dueText}. Vui lòng sắp xếp trả sách đúng hạn.";

            db.Notifications.Add(new Notification
            {
                Id = Guid.NewGuid(),
                UserId = reservation.UserId,
                Title = title,
                Message = message,
                Type = type,
                ReservationId = reservation.Id,
                CreatedAt = now
            });

            await db.SaveChangesAsync(ct);

            if (!string.IsNullOrWhiteSpace(reservation.User.Email))
            {
                await emailSender.SendAsync(reservation.User.Email, reservation.User.Name, $"[Thư viện PTUDPT] {title}", message, ct);
            }
        }

        if (items.Count > 0)
        {
            _logger.LogInformation("Đã tạo {Count} thông báo nhắc hạn trả sách", items.Count);
        }
    }
}
