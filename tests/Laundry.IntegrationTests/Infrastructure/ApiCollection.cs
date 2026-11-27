namespace Laundry.IntegrationTests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiDatabaseFixture>
{
    public const string Name = "api";
}
