namespace company.Tests.Fixture
{
    /*To prevent spinning up the entire host (and database setup) for every test (in parallel) you could create a collection fixture to share between your tests*/
    [CollectionDefinition("integration")]
    public class IntegrationCollection : ICollectionFixture<ApiClassFixture>
    {
    }
}
