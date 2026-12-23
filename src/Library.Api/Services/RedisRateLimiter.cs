using Library.Contracts.Options;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Library.Api.Services;

public interface IRateLimiter
{
    Task<bool> IsAllowedAsync(string bucket, string identifier, int limit, TimeSpan window, CancellationToken ct = default);
}

public sealed class RedisRateLimiter : IRateLimiter
{
    private readonly RedisConnectionProvider _connectionProvider;
    private readonly RedisOptions _redisOptions;
    private readonly RateLimitOptions _rateLimitOptions;
    private readonly ILogger<RedisRateLimiter> _logger;

    public RedisRateLimiter(
        RedisConnectionProvider connectionProvider,
        IOptions<RedisOptions> redisOptions,
        IOptions<RateLimitOptions> rateLimitOptions,
        ILogger<RedisRateLimiter> logger)
    {
        _connectionProvider = connectionProvider;
        _redisOptions = redisOptions.Value;
        _rateLimitOptions = rateLimitOptions.Value;
        _logger = logger;
    }

    public async Task<bool> IsAllowedAsync(string bucket, string identifier, int limit, TimeSpan window, CancellationToken ct = default)
    {
        if (!_rateLimitOptions.Enabled)
        {
            return true;
        }

        var connection = _connectionProvider.TryGetConnection();
        if (connection is null)
        {
            return true;
        }

        var key = $"{_redisOptions.InstanceName}rl:{bucket}:{identifier}";

        try
        {
            var db = connection.GetDatabase();
            var count = await db.StringIncrementAsync(key);
            if (count == 1)
            {
                await db.KeyExpireAsync(key, window);
            }

            return count <= limit;
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Bỏ qua rate limit Redis cho bucket {Bucket}.", bucket);
            return true;
        }
    }
}
