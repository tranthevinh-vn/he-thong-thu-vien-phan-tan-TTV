using Library.Api.Services;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Library.Api.Health;

public sealed class RedisHealthCheck : IHealthCheck
{
    private readonly RedisConnectionProvider _connectionProvider;

    public RedisHealthCheck(RedisConnectionProvider connectionProvider) => _connectionProvider = connectionProvider;

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (!_connectionProvider.IsEnabled)
        {
            return Task.FromResult(HealthCheckResult.Healthy("Redis đang tắt theo cấu hình."));
        }

        return Task.FromResult(_connectionProvider.TryGetConnection() is not null
            ? HealthCheckResult.Healthy("Redis kết nối được.")
            : HealthCheckResult.Degraded("Không kết nối được Redis; hệ thống đang chạy fail-open."));
    }
}
