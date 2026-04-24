
using company.Infrastructure;
using company.Infrastructure.Projection;
using company.Shared;
using company.Shared.Events;
using Shared.Backend.Extensions;
using company.Subscriber;
using company.Subscriber.Service;
using Dafda.Configuration;
using Dafda.Consuming;
using JasperFx.Events.Projections;
using Marten;
using Microsoft.EntityFrameworkCore;
using Serilog;


internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = Host.CreateDefaultBuilder([]).ConfigureServices((hostBuilderContext, services) =>
        {
            services.BootstrapApplication(Settings.companySubscriberName, "dafda", "dafda-extentions", "outbox");
            services.AddScoped<SkillService>();
            services.AddScoped<SkillsHandler>();
            services.AddSingleton<NoOpHandler>();
            services.AddMarten(options =>
            {
                options.AutoCreateSchemaObjects = JasperFx.AutoCreate.All;
                options.Connection(hostBuilderContext.Configuration.GetConnectionString("Marten")!);
                options.UseSystemTextJsonForSerialization();
                options.Projections.Add<CompanyProjection>(ProjectionLifecycle.Inline);

            });
            services.AddDbContext<CompanyDbContext>();
            services.AddDbContext<CompanyDbContext>(options =>
            {
                options.UseNpgsql(hostBuilderContext.Configuration.GetConnectionString("Marten")!).UseSnakeCaseNamingConvention();
            });

            services.AddConsumer(options =>
            {
                options.WithConfiguration("auto.offset.reset", "earliest");
                options.WithConfigurationSource(hostBuilderContext.Configuration);
                options.WithEnvironmentStyle("COMPANY_KAFKA");
                options.WithConfiguration("enable.auto.commit", "false");
                options.WithGroupId("company-subscriber");
                options.RegisterMessageHandler<StudentSkillsReceived, SkillsHandler>("student-dev", "student_skills_recieved");
                options.WithUnconfiguredMessageHandlingStrategy<UseNoOpHandler>();
                options.RegisterMessageHandler<StudentCompanyConnected, EmployeeHandler>("employee-dev", "student_company_connected");
            });
        }).UseSerilog()
        .UseEnvironment("Development");


        var app = builder.Build();

        await app.RunAsync();
    }
}
