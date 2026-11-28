namespace Laundry.IntegrationTests.Infrastructure;

/// <summary>
/// Boots the API against a SQL Server endpoint that cannot be reached, so health checks fail fast.
/// </summary>
public sealed class UnreachableDatabaseApiFactory : ApiFactoryBase
{
    protected override string ConnectionString =>
        "Server=127.0.0.1,1;Database=Laundry_Test;User Id=sa;Password=invalid;" +
        "Connect Timeout=1;TrustServerCertificate=True;Encrypt=False";
}
