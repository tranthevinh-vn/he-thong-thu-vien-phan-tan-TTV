using Library.Contracts.Options;
using Library.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Library.Api.Services;

public sealed class MaintenanceService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly MaintenanceOptions _options;
    private readonly ILogger<MaintenanceService> _logger;

    public MaintenanceService(
        IServiceScopeFactory scopeFactory,
        IOptions<MaintenanceOptions> options,
        ILogger<MaintenanceService> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = TimeSpan.FromMinutes(Math.Max(1, _options.IntervalMinutes));
        var retention = TimeSpan.FromDays(Math.Max(1, _options.RetentionDays));

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await CleanupAsync(retention, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi khi dọn dẹp dữ liệu tạm");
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

    private async Task CleanupAsync(TimeSpan retention, CancellationToken ct)
    {
        var cutoff = DateTime.UtcNow - retention;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

        var outboxDeleted = await db.OutboxMessages
            .Where(m => m.ProcessedAt != null && m.ProcessedAt < cutoff)
            .ExecuteDeleteAsync(ct);

        var processedDeleted = await db.ProcessedMessages
            .Where(m => m.ProcessedAt < cutoff)
            .ExecuteDeleteAsync(ct);

        if (outboxDeleted > 0 || processedDeleted > 0)
        {
            _logger.LogInformation(
                "Dọn dẹp định kỳ: xóa {Outbox} outbox và {Processed} processed message cũ hơn {Days} ngày",
                outboxDeleted, processedDeleted, retention.TotalDays);
        }
    }
}
