using Microsoft.Data.SqlClient;

namespace Laundry.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the real API against a dedicated test database.
/// The base connection comes from LAUNDRY_TEST_CONNECTION_STRING, then
/// ConnectionStrings__LaundryDb, and finally local SQL Server with Windows auth.
/// </summary>
public sealed class LaundryApiFactory : ApiFactoryBase
{
    public const string TestDatabaseName = "Laundry_Test";

    protected override string ConnectionString { get; } = BuildTestConnectionString();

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
