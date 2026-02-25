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

        public ApiClassFixture(string? connectionStringOverride = null)
        {
            // When using a test container, run EF Core migrations BEFORE the host starts.
            // Marten's AutoCreate.All runs at host startup and can create schema objects that
            // overlap with EF Core migrations (e.g. "outbox"), causing a 42P07 conflict.
            // Running migrations first ensures EF Core owns those tables before Marten initialises.
            if (connectionStringOverride != null)
            {
                var dbOptions = new DbContextOptionsBuilder<CompanyDbContext>()
                    .UseNpgsql(connectionStringOverride)
                    .UseSnakeCaseNamingConvention()
                    .Options;
                using var tempContext = new CompanyDbContext(dbOptions);
                tempContext.Database.Migrate();
            }

            WebApplicationFactory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    if (connectionStringOverride != null)
                        builder.UseSetting("ConnectionStrings:Marten", connectionStringOverride);
                });
            Scope = WebApplicationFactory.Services.CreateScope();
            Store = Scope.ServiceProvider.GetRequiredService<IDocumentStore>();
            QuerySession = Scope.ServiceProvider.GetRequiredService<IQuerySession>();

            // For the real DB (no override), migrate after the host starts as before
            if (connectionStringOverride == null)
            {
                var dbContext = Scope.ServiceProvider.GetRequiredService<CompanyDbContext>();
                dbContext.Database.Migrate();
            }
        }

        public void Dispose()
        {
            WebApplicationFactory.Dispose();
            Scope.Dispose();
        }
    }
}
