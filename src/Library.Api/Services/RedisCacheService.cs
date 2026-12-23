using System.Text.Json;
using System.Text.Json.Serialization;
using Library.Contracts.Options;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Library.Api.Services;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);
    Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default);
    Task RemoveAsync(string key, CancellationToken ct = default);
    Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default);
}

public sealed class RedisCacheService : ICacheService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly RedisConnectionProvider _connectionProvider;
    private readonly RedisOptions _options;
    private readonly ILogger<RedisCacheService> _logger;

    public RedisCacheService(
        RedisConnectionProvider connectionProvider,
        IOptions<RedisOptions> options,
        ILogger<RedisCacheService> logger)
    {
        _connectionProvider = connectionProvider;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        var db = GetDatabase();
        if (db is null)
        {
            return default;
        }

        try
        {
            var value = await db.StringGetAsync(BuildKey(key));
            return value.HasValue ? JsonSerializer.Deserialize<T>(value.ToString(), JsonOptions) : default;
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or JsonException)
        {
            _logger.LogWarning(ex, "Bỏ qua đọc cache Redis cho khóa {CacheKey}.", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? ttl = null, CancellationToken ct = default)
    {
        var db = GetDatabase();
        if (db is null)
        {
            return;
        }

        try
        {
            var payload = JsonSerializer.Serialize(value, JsonOptions);
            var expiry = ttl ?? TimeSpan.FromSeconds(Math.Max(1, _options.CacheTtlSeconds));
            await db.StringSetAsync(BuildKey(key), payload, expiry);
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or JsonException)
        {
            _logger.LogWarning(ex, "Bỏ qua ghi cache Redis cho khóa {CacheKey}.", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        var db = GetDatabase();
        if (db is null)
        {
            return;
        }

        try
        {
            await db.KeyDeleteAsync(BuildKey(key));
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Bỏ qua xóa cache Redis cho khóa {CacheKey}.", key);
        }
    }

    public async Task RemoveByPrefixAsync(string prefix, CancellationToken ct = default)
    {
        var connection = _connectionProvider.TryGetConnection();
        if (connection is null)
        {
            return;
        }

        try
        {
            var db = connection.GetDatabase();
            var endpoints = connection.GetEndPoints();
            if (endpoints.Length == 0)
            {
                return;
            }

            var server = connection.GetServer(endpoints[0]);
            var pattern = $"{BuildKey(prefix)}*";
            var keys = server.Keys(pattern: pattern, pageSize: 250).ToArray();
            if (keys.Length > 0)
            {
                await db.KeyDeleteAsync(keys);
            }
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException or InvalidOperationException)
        {
            _logger.LogWarning(ex, "Bỏ qua xóa cache Redis theo prefix {Prefix}.", prefix);
        }
    }

    private IDatabase? GetDatabase()
    {
        var connection = _connectionProvider.TryGetConnection();
        return connection?.GetDatabase();
    }

    private string BuildKey(string key) => $"{_options.InstanceName}cache:{key}";
}
