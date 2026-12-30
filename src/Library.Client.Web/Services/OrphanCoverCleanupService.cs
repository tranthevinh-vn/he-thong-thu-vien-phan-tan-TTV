using Microsoft.Extensions.Options;

namespace Library.Client.Web.Services;

public sealed class OrphanCoverCleanupService : BackgroundService
{
    private const int MaxCatalogPages = 1000;
    private const int FetchPageSize = 100;

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IWebHostEnvironment _environment;
    private readonly IOptions<UploadMaintenanceOptions> _options;
    private readonly ILogger<OrphanCoverCleanupService> _logger;
    private readonly TimeProvider _timeProvider;

    public OrphanCoverCleanupService(
        IServiceScopeFactory scopeFactory,
        IWebHostEnvironment environment,
        IOptions<UploadMaintenanceOptions> options,
        ILogger<OrphanCoverCleanupService> logger,
        TimeProvider timeProvider)
    {
        _scopeFactory = scopeFactory;
        _environment = environment;
        _options = options;
        _logger = logger;
        _timeProvider = timeProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var options = _options.Value;
        if (!options.Enabled)
        {
            _logger.LogInformation("Dọn ảnh bìa upload mồ côi đang tắt.");
            return;
        }

        var interval = TimeSpan.FromMinutes(Math.Max(1, options.IntervalMinutes));
        var retention = TimeSpan.FromHours(Math.Max(1, options.OrphanRetentionHours));
        var startupDelay = TimeSpan.FromSeconds(Math.Max(0, options.StartupDelaySeconds));

        try
        {
            await Task.Delay(startupDelay, stoppingToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await RunOnceAsync(retention, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không chạy được tác vụ dọn ảnh bìa upload mồ côi.");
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

    public async Task<OrphanCoverCleanupResult> RunOnceAsync(TimeSpan retention, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var api = scope.ServiceProvider.GetRequiredService<LibraryApiClient>();
        var referencedFiles = await FetchReferencedFilesAsync(api, ct);

        var webRoot = string.IsNullOrWhiteSpace(_environment.WebRootPath)
            ? Path.Combine(_environment.ContentRootPath, "wwwroot")
            : _environment.WebRootPath;
        var directory = Path.Combine(webRoot, "uploads", "covers");

        var result = OrphanCoverCleaner.Cleanup(
            directory,
            referencedFiles,
            _timeProvider.GetUtcNow().UtcDateTime,
            retention);

        if (result.Deleted > 0 || result.Failed > 0)
        {
            _logger.LogInformation(
                "Dọn ảnh bìa upload mồ côi: đã xóa {Deleted}, lỗi {Failed}.",
                result.Deleted,
                result.Failed);
        }

        if (result.Failed > 0)
        {
            _logger.LogWarning("Có {Failed} tệp ảnh bìa upload mồ côi không xóa được.", result.Failed);
        }

        return result;
    }

    private static async Task<HashSet<string>> FetchReferencedFilesAsync(LibraryApiClient api, CancellationToken ct)
    {
        var referencedFiles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var totalPages = 1;

        for (var page = 1; page <= totalPages; page++)
        {
            var result = await api.GetBooksAsync(
                null,
                page,
                FetchPageSize,
                includeArchived: true,
                ct: ct);

            if (result?.Items is null)
            {
                throw new InvalidOperationException("Library API trả về danh mục sách không hợp lệ khi dọn ảnh bìa.");
            }

            if (result.Total > 0 && result.Items.Count == 0)
            {
                throw new InvalidOperationException(
                    $"Library API trả về trang {page} rỗng dù tổng số sách là {result.Total}; bỏ qua lần dọn để tránh xóa nhầm ảnh.");
            }

            foreach (var book in result.Items)
            {
                OrphanCoverCleaner.AddReferencedFileName(referencedFiles, book.CoverImageUrl);
            }

            var pageSize = result.PageSize > 0 ? Math.Min(result.PageSize, FetchPageSize) : FetchPageSize;
            totalPages = result.Total <= 0 ? 1 : (int)Math.Ceiling(result.Total / (double)pageSize);
            if (totalPages > MaxCatalogPages)
            {
                throw new InvalidOperationException(
                    $"Danh mục sách vượt quá {MaxCatalogPages} trang; bỏ qua lần dọn để bảo đảm an toàn.");
            }
        }

        return referencedFiles;
    }
}
