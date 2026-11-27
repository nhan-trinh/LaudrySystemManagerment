using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Laundry.IntegrationTests.Endpoints;

public sealed class SwaggerEndpointTests
{
    [Fact]
    public async Task GetSwaggerJson_InDevelopment_ExposesBearerScheme()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        using var response = await client.GetAsync("/swagger/v1/swagger.json");
        var document = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("\"bearer\"", document);
        Assert.Contains("\"Laundry API\"", document);
    }
}
