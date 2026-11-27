using System.Net;
using Laundry.IntegrationTests.Infrastructure;

namespace Laundry.IntegrationTests.Endpoints;

[Collection(ApiCollection.Name)]
public sealed class HealthEndpointTests(ApiDatabaseFixture fixture)
{
    [Fact]
    public async Task GetHealth_WhenDatabaseIsReachable_ReturnsHealthy()
    {
        using var client = fixture.Factory.CreateClient();

        using var response = await client.GetAsync("/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
    }
}
