using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace Laundry.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the real API against a dedicated test database.
/// The base connection comes from LAUNDRY_TEST_CONNECTION_STRING, then
/// ConnectionStrings__LaundryDb, and finally local SQL Server with Windows auth.
/// </summary>
public sealed class LaundryApiFactory : WebApplicationFactory<Program>
{
    public const string TestDatabaseName = "Laundry_Test";

    public string ConnectionString { get; } = BuildTestConnectionString();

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

    private static string BuildTestConnectionString()
    {
        var configured =
            Environment.GetEnvironmentVariable("LAUNDRY_TEST_CONNECTION_STRING")
            ?? Environment.GetEnvironmentVariable("ConnectionStrings__LaundryDb")
            ?? "Server=.;Database=master;Trusted_Connection=True;TrustServerCertificate=True";

        return new SqlConnectionStringBuilder(configured)
        {
            InitialCatalog = TestDatabaseName
        }.ConnectionString;
    }
}
