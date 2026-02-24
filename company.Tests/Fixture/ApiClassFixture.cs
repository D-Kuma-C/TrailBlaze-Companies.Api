using company.Infrastructure;
using JasperFx;
using Marten;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace company.Tests.Fixture
{
    [CollectionDefinition("integration")]
    public class ApiKeyCollection : ICollectionFixture<ApiClassFixture>
    {
    }

    public class ApiClassFixture : IAsyncLifetime
    {
        public IServiceScope Scope { get; set; }
        public IDocumentStore Store { get; set; }
        public IQuerySession QuerySession { get; set; }
        public WebApplicationFactory<Program> WebApplicationFactory { get; set; }
        
        private PostgreSqlContainer _container;

        public HttpClient DefaultHttpClient
        {
            get
            {
                _defaultHttpClient ??= WebApplicationFactory.CreateClient();
                return _defaultHttpClient;
            }
        }

        private HttpClient? _defaultHttpClient;

        public HttpClient AuthHttpClient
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

        public async Task InitializeAsync()
        {
            _container = new PostgreSqlBuilder()
                .WithDatabase("company")
                .WithUsername("postgres")
                .WithPassword("password")
                .Build();

            await _container.StartAsync();

            var connectionString = _container.GetConnectionString();

            WebApplicationFactory = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Testing");

                    builder.ConfigureServices(services =>
                    {
                        // Remove existing DbContext registration
                        var dbContextDescriptor = services
                            .SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<CompanyDbContext>));

                        if (dbContextDescriptor != null)
                            services.Remove(dbContextDescriptor);
                        
                        // Re-register DbContext with Testcontainer connection string
                        services.AddDbContext<CompanyDbContext>(options =>
                        {
                            options.UseNpgsql(connectionString)
                                   .UseSnakeCaseNamingConvention();
                            Console.WriteLine(connectionString);
                        });



                    });
            
        }
                
           
                ); 
            Scope = WebApplicationFactory.Services.CreateScope();
            Store = Scope.ServiceProvider.GetRequiredService<IDocumentStore>();
            QuerySession = Scope.ServiceProvider.GetRequiredService<IQuerySession>();
            using (var scope = WebApplicationFactory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CompanyDbContext>();
                await db.Database.MigrateAsync();
            }
        }
                    
                    
        public async Task DisposeAsync()
        {
            await Store.Advanced.Clean.DeleteAllEventDataAsync();
            await Store.Advanced.Clean.DeleteAllDocumentsAsync();
            
            if (Scope != null)
            {
                Scope.Dispose();
            }
            
            if (WebApplicationFactory != null)
            {
                await WebApplicationFactory.DisposeAsync();
            }
            
            if (_container != null)
            {
                await _container.StopAsync();
            }
        }
    }
}
