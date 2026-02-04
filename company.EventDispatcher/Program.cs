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
using Marten;
using JasperFx.Events.Projections;
using company.Api.Projection;
using company.EventDispatcher.Properties;

internal class Program{
//var builder = WebApplication.CreateBuilder(args); 
private static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder([]).ConfigureServices((hostBuilderContext, services) =>
        {
            services.BootstrapApplication(Settings.companySubscriberName);

            services.AddSingleton<NoOpHandler>();
            services.AddMarten(options =>
            {
                options.AutoCreateSchemaObjects = JasperFx.AutoCreate.All;
                options.Connection(hostBuilderContext.Configuration.GetConnectionString("Marten")!);
                options.UseSystemTextJsonForSerialization();
                options.Projections.Add<CompanyProjection>(ProjectionLifecycle.Inline);

            });

            services.AddConsumer(options =>
            {
                options.WithConfiguration("auto.offset.reset", "earliest");
                //options.ReadFromBeginningOfTopics();
                options.WithConfigurationSource(hostBuilderContext.Configuration);
                options.WithEnvironmentStyle("COMPANY_KAFKA");
                options.WithConfiguration("enable.auto.commit", "false");
                options.WithGroupId("company-subscriber");
                //options.WithBootstrapServers($"host.docker.internal:9093");
                //options.WithConfiguration("security.protocol", "PLAINTEXT");
                //options.WithConfiguration("sasl.mechanisms", "PLAIN");
                //options.WithConfiguration("broker.version.fallback", "0.10.0.0");
                //options.WithConfiguration("api.version.fallback.ms", "0");
                //options.WithConfiguration("sasl.username", "123");
                //options.WithConfiguration("sasl.password", "123");

                options.WithUnconfiguredMessageHandlingStrategy<UseNoOpHandler>();

                options.RegisterMessageHandler<StudentCompanyConnected, EmployeeHandler>("employee-dev", "student_company_connected");
            });
        }).UseSerilog()
        .UseEnvironment("Development"); // Change so when pushed to production it uses Production environment


        var app = builder.Build();

        // Configure the HTTP request pipeline.


        await app.RunAsync();
    }
}