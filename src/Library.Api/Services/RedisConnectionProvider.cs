using Library.Contracts.Options;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Library.Api.Services;

public sealed class RedisConnectionProvider : IDisposable
{
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(5);

    private readonly RedisOptions _options;
    private readonly ILogger<RedisConnectionProvider> _logger;
    private readonly object _sync = new();
    private IConnectionMultiplexer? _connection;
    private DateTime _lastAttemptUtc = DateTime.MinValue;

    public RedisConnectionProvider(IOptions<RedisOptions> options, ILogger<RedisConnectionProvider> logger)
    {
        _options = options.Value;
        _logger = logger;
    }

    public IConnectionMultiplexer? TryGetConnection()
    {
        if (!_options.Enabled || string.IsNullOrWhiteSpace(_options.ConnectionString))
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
                    var config = ConfigurationOptions.Parse(_options.ConnectionString);
                    config.AbortOnConnectFail = false;
                    config.ConnectTimeout = Math.Max(100, _options.ConnectTimeoutMs);
                    config.SyncTimeout = Math.Max(100, _options.ConnectTimeoutMs);
                    config.AsyncTimeout = Math.Max(100, _options.ConnectTimeoutMs);
                    config.ConnectRetry = 0;
                    _connection = ConnectionMultiplexer.Connect(config);
                }

                if (_connection.IsConnected)
                {
                    return _connection;
                }

                _logger.LogWarning("Redis chưa kết nối được; tạm thời bỏ qua cache/rate limit.");
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Không kết nối được Redis; tạm thời bỏ qua cache/rate limit.");
                return null;
            }
        }
    }

    public bool IsEnabled => _options.Enabled;

    public string InstanceName => _options.InstanceName;

    public void Dispose() => _connection?.Dispose();
}
