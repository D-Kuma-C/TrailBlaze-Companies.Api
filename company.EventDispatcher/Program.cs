using company.EventDispatcher;
using company.Infrastructure;
using company.Shared;
using Shared.Backend.Dispatcher;
using company.Shared.Events;
using Shared.Backend.Extensions;
using Dafda.Configuration;
using Dafda.Consuming;
using Microsoft.EntityFrameworkCore;
using Serilog;


internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder([]).ConfigureServices((hostBuilderContext, services) =>
        {
            services.BootstrapApplication(Settings.companyEventDispatcherName, "dafda", "dafda-extentions", "outbox");

            services.AddDbContext<CompanyDbContext>(options =>
            {
                options.UseNpgsql(hostBuilderContext.Configuration.GetConnectionString("Marten")!).UseSnakeCaseNamingConvention();
            });
            services.AddTransient<IDispatchService, DispatchService>();
            services.AddTransient<IOutboxRepository, OutboxRepository>();
            services.AddHostedService<PollingDispatcher>();
            services.AddProducerFor<IKafkaPublisher, KafkaPublisher>(options =>
            {
                options.WithConfigurationSource(hostBuilderContext.Configuration);
                options.WithBootstrapServers("host.docker.internal:9093");
                options.WithConfiguration("security.protocol", "PLAINTEXT");
                options.Register<CompanyCreated>("company-dev", "company-created", x => x.Id.ToString());
                options.Register<SkillsUpdated>("company-dev", "company_skills_recieved", x => Guid.CreateVersion7().ToString());
            });
        }).UseSerilog().UseEnvironment("Development");


        var app = builder.Build();

        await app.RunAsync();
    }
}
