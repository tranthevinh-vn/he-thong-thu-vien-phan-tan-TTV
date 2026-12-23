using Library.Contracts.Options;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Library.Client.Web.Services;

public interface IClientRateLimiter
{
    Task<bool> IsAllowedAsync(string bucket, string identifier, int limit, TimeSpan window);
}

public sealed class ClientRateLimiter : IClientRateLimiter, IDisposable
{
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(5);

    private readonly RedisOptions _redisOptions;
    private readonly RateLimitOptions _rateLimitOptions;
    private readonly ILogger<ClientRateLimiter> _logger;
    private readonly object _sync = new();
    private IConnectionMultiplexer? _connection;
    private DateTime _lastAttemptUtc = DateTime.MinValue;

    public ClientRateLimiter(
        IOptions<RedisOptions> redisOptions,
        IOptions<RateLimitOptions> rateLimitOptions,
        ILogger<ClientRateLimiter> logger)
    {
        _redisOptions = redisOptions.Value;
        _rateLimitOptions = rateLimitOptions.Value;
        _logger = logger;
    }

    public async Task<bool> IsAllowedAsync(string bucket, string identifier, int limit, TimeSpan window)
    {
        if (!_rateLimitOptions.Enabled || !_redisOptions.Enabled)
        {
            return true;
        }

        var connection = TryGetConnection();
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

    private IConnectionMultiplexer? TryGetConnection()
    {
        if (!_redisOptions.Enabled || string.IsNullOrWhiteSpace(_redisOptions.ConnectionString))
        {
            return null;
        }

        if (_connection is { IsConnected: true })
        {
            return _connection;
        }

        lock (_sync)
        {
            if (_connection is { IsConnected: true })
            {
                return _connection;
            }

            if (DateTime.UtcNow - _lastAttemptUtc < RetryInterval)
            {
                return null;
            }

            _lastAttemptUtc = DateTime.UtcNow;

            try
            {
                if (_connection is null)
                {
                    var config = ConfigurationOptions.Parse(_redisOptions.ConnectionString);
                    config.AbortOnConnectFail = false;
                    config.ConnectTimeout = Math.Max(100, _redisOptions.ConnectTimeoutMs);
                    config.SyncTimeout = Math.Max(100, _redisOptions.ConnectTimeoutMs);
                    config.AsyncTimeout = Math.Max(100, _redisOptions.ConnectTimeoutMs);
                    config.ConnectRetry = 0;
                    _connection = ConnectionMultiplexer.Connect(config);
                }

                if (_connection.IsConnected)
                {
                    return _connection;
                }

                _logger.LogWarning("Redis chưa kết nối được; tạm thời bỏ qua rate limit.");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không kết nối được Redis; tạm thời bỏ qua rate limit.");
                return null;
            }
        }
    }

    public void Dispose() => _connection?.Dispose();
}
