using company.Infrastructure;
using Marten;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace company.Tests.Fixture
{
    [CollectionDefinition("integration")]
    public class ApiKeyCollection : ICollectionFixture<ApiClassFixture>
    {
        // This class is used to define a collection fixture for the API tests.
        // It allows sharing the same instance of ApiClassFixture across multiple test classes.
    }

    public class ApiClassFixture : IDisposable
    {
        public IServiceScope Scope { get; set; }
        public IDocumentStore Store { get; set; }
        public IQuerySession QuerySession { get; set; }
        public WebApplicationFactory<Program> WebApplicationFactory { get; set; }
        public HttpClient DefaultHttpClient
        {
            get
            {
                _defaultHttpClient ??= WebApplicationFactory.CreateClient();
                return _defaultHttpClient;
            }
        }

        private HttpClient? _defaultHttpClient;

        public HttpClient AuthHttpClient // Is to when we have authentication
        {
            get
            {
                if (_authHttpClient == null)
                {
                    _authHttpClient = WebApplicationFactory.CreateClient();
                    _authHttpClient.DefaultRequestHeaders.Add("x-api-key", "1234");
                }
                return _authHttpClient;
            }
        }

        private HttpClient? _authHttpClient;

        public ApiClassFixture()
        {
            WebApplicationFactory = new WebApplicationFactory<Program>();
            Scope = WebApplicationFactory.Services.CreateScope();
            Store = Scope.ServiceProvider.GetRequiredService<IDocumentStore>();
            QuerySession = Scope.ServiceProvider.GetRequiredService<IQuerySession>();

            // Apply EF Core migrations to create the outbox table
            var dbContext = Scope.ServiceProvider.GetRequiredService<CompanyDbContext>();
            dbContext.Database.Migrate();
        }

        public void Dispose()
        {
            WebApplicationFactory.Dispose();
            Scope.Dispose();
        }
    }
}
