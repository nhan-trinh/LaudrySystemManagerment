using Laundry.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Laundry.IntegrationTests.Infrastructure;

/// <summary>
/// Recreates the Laundry_Test database once per test run and shares it across tests.
/// </summary>
public sealed class ApiDatabaseFixture : IAsyncLifetime
{
    private static readonly TimeSpan StartupTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(2);

    public LaundryApiFactory Factory { get; } = new();

    public async Task InitializeAsync()
    {
        using var scope = Factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<LaundryDbContext>();

        var deadline = DateTime.UtcNow + StartupTimeout;

        while (true)
        {
            try
            {
                await dbContext.Database.EnsureDeletedAsync();
                await dbContext.Database.MigrateAsync();
                return;
            }
            catch (SqlException) when (DateTime.UtcNow < deadline)
            {
                // CI starts SQL Server as a service container; wait until it accepts connections.
                await Task.Delay(RetryDelay);
            }
        }
    }

    public async Task DisposeAsync()
    {
        await Factory.DisposeAsync();
    }
}
