using Laundry.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Laundry.Infrastructure.Persistence;

/// <summary>
/// Lets <c>dotnet ef</c> build the model without starting the API or loading user-secrets.
/// The connection string is only used for design-time model generation.
/// </summary>
public sealed class LaundryDbContextFactory : IDesignTimeDbContextFactory<LaundryDbContext>
{
    public LaundryDbContext CreateDbContext(string[] args)
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__LaundryDb")
            ?? "Server=.;Database=Laundry;Trusted_Connection=True;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<LaundryDbContext>()
            .UseSqlServer(connectionString, sqlServer => sqlServer
                .MigrationsAssembly(typeof(LaundryDbContext).Assembly.FullName))
            .Options;

        return new LaundryDbContext(options, new DesignTimeCurrentUser(), TimeProvider.System);
    }

    private sealed class DesignTimeCurrentUser : ICurrentUser
    {
        public bool IsAuthenticated => false;

        public int? UserId => null;

        public string? UserName => null;
    }
}
