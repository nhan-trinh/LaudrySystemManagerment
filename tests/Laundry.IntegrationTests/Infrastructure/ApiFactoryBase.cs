using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Laundry.IntegrationTests.Infrastructure;

/// <summary>
/// Shared host configuration for integration-test API instances.
/// </summary>
public abstract class ApiFactoryBase : WebApplicationFactory<Program>
{
    protected abstract string ConnectionString { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:LaundryDb"] = ConnectionString
            });
        });
    }
}
