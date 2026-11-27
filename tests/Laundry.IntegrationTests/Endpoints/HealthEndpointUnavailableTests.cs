using System.Net;
using Laundry.IntegrationTests.Infrastructure;

namespace Laundry.IntegrationTests.Endpoints;

public sealed class HealthEndpointUnavailableTests
{
    [Fact]
    public async Task GetHealth_WhenDatabaseIsUnreachable_ReturnsServiceUnavailable()
    {
        using var factory = new UnreachableDatabaseApiFactory();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
