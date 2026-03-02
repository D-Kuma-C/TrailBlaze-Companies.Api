using company.EventDispatcher;
using company.Infrastructure;
using company.Shared;
using company.Shared.Dispatcher;
using company.Shared.Events;
using company.Shared.Extensions;
using Dafda.Configuration;
using Dafda.Consuming;
using Microsoft.EntityFrameworkCore;
using Serilog; 


internal class Program{
//var builder = WebApplication.CreateBuilder(args); 
private static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder([]).ConfigureServices((hostBuilderContext, services) =>
        {
            services.BootstrapApplication(Settings.companySubscriberName);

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
               
                //here events are registered with the topic name and the name of the event.
                //The last parameter is a function that generates the key for the event. In this case, we are using the company id as the key for the CompanyCreated event and a random guid for the SkillsUpdated event.
            });
        }).UseSerilog().UseEnvironment("Development");
    

        var app = builder.Build();

        // Configure the HTTP request pipeline.


        await app.RunAsync();
    
}
}