using Library.Contracts.Options;
using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace Library.Api.Services;

public interface IDistributedLock
{
    Task<IAsyncDisposable?> AcquireAsync(string key, TimeSpan expiry, CancellationToken ct = default);
}

public sealed class RedisDistributedLock : IDistributedLock
{
    private const string ReleaseScript = """
        if redis.call('get', KEYS[1]) == ARGV[1] then
            return redis.call('del', KEYS[1])
        end
        return 0
        """;

    private readonly RedisConnectionProvider _connectionProvider;
    private readonly RedisOptions _options;
    private readonly ILogger<RedisDistributedLock> _logger;

    public RedisDistributedLock(
        RedisConnectionProvider connectionProvider,
        IOptions<RedisOptions> options,
        ILogger<RedisDistributedLock> logger)
    {
        _connectionProvider = connectionProvider;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<IAsyncDisposable?> AcquireAsync(string key, TimeSpan expiry, CancellationToken ct = default)
    {
        var connection = _connectionProvider.TryGetConnection();
        if (connection is null)
        {
            return NoopAsyncDisposable.Instance;
        }

        var token = Guid.NewGuid().ToString("N");
        var lockKey = $"{_options.InstanceName}lock:{key}";

        try
        {
            var acquired = await connection.GetDatabase().StringSetAsync(
                lockKey,
                token,
                expiry,
                When.NotExists);

            return acquired ? new LockHandle(connection, lockKey, token) : null;
        }
        catch (Exception ex) when (ex is RedisException or TimeoutException)
        {
            _logger.LogWarning(ex, "Không lấy được khóa Redis {LockKey}; tiếp tục theo cơ chế dự phòng DB.", key);
            return NoopAsyncDisposable.Instance;
        }
    }

    private sealed class LockHandle : IAsyncDisposable
    {
        private readonly IConnectionMultiplexer _connection;
        private readonly string _lockKey;
        private readonly string _token;

        public LockHandle(IConnectionMultiplexer connection, string lockKey, string token)
        {
            _connection = connection;
            _lockKey = lockKey;
            _token = token;
        }

        public async ValueTask DisposeAsync()
        {
            try
            {
                await _connection.GetDatabase().ScriptEvaluateAsync(ReleaseScript, new RedisKey[] { _lockKey }, new RedisValue[] { _token });
            }
            catch (Exception)
            {
            }
        }
    }
}

public sealed class NoopAsyncDisposable : IAsyncDisposable
{
    public static readonly NoopAsyncDisposable Instance = new();

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
