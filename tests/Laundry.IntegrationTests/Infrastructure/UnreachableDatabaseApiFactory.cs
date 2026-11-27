using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Laundry.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the API against a SQL Server endpoint that cannot be reached, so health checks fail fast.
/// </summary>
public sealed class UnreachableDatabaseApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:LaundryDb"] =
                    "Server=127.0.0.1,1;Database=Laundry_Test;User Id=sa;Password=invalid;" +
                    "Connect Timeout=1;TrustServerCertificate=True;Encrypt=False"
            });
        });
    }
}
