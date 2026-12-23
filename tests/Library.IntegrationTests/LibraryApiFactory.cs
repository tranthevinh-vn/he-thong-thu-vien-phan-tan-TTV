using Library.Api.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;

namespace Library.IntegrationTests;

public sealed class LibraryApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder("postgres:16")
        .WithDatabase("library_test")
        .WithUsername("library")
        .WithPassword("library_pass")
        .Build();

    private bool _started;

    public async Task InitializeAsync()
    {
        await _postgres.StartAsync();
        _started = true;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = _postgres.GetConnectionString(),
                ["Database:AutoMigrate"] = "true",
                ["ApiKey:Value"] = "test-api-key",
                ["Redis:Enabled"] = "false",
                ["RateLimit:Enabled"] = "false",
                ["Reminders:Enabled"] = "false"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            var backgroundServices = services
                .Where(d => d.ServiceType == typeof(IHostedService)
                    && d.ImplementationType is { } type
                    && (type == typeof(OutboxPublisher)
                        || type == typeof(ReservationExpiryService)
                        || type == typeof(ReminderService)
                        || type == typeof(MaintenanceService)))
                .ToList();

            foreach (var descriptor in backgroundServices)
            {
                services.Remove(descriptor);
            }
        });
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        if (_started)
        {
            await _postgres.DisposeAsync();
        }

        Dispose();
    }
}
