using company.Api.Projection;
using company.Shared;
using company.Shared.Events;
using company.Shared.Extensions;
using company.Subscriber;
using Dafda.Configuration;
using Dafda.Consuming;
using JasperFx.Events.Projections;
using Marten;
using Serilog;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.BootstrapApplication(Settings.companySubscriberName);
builder.Host.UseSerilog();

builder.Services.AddSingleton<NoOpHandler>();
builder.Services.AddMarten(options =>
{
    options.AutoCreateSchemaObjects = JasperFx.AutoCreate.All;
    options.Connection(builder.Configuration.GetConnectionString("Marten")!);
    options.UseSystemTextJsonForSerialization();
    options.Projections.Add<CompanyProjection>(ProjectionLifecycle.Inline);

});

builder.Services.AddConsumer(options =>
{
    options.WithConfiguration("auto.offset.reset", "latest");
    options.WithConfiguration("enable.auto.commit", "false");
    options.WithGroupId("company-subscriber");
    options.WithBootstrapServers($"host.docker.internal:9093");
    options.WithConfiguration("security.protocol", "PLAINTEXT");

    //options.WithUnconfiguredMessageHandlingStrategy<UseNoOpHandler>();

    options.RegisterMessageHandler<StudentCompanyConnected, EmployeeHandler>("employee-dev", "student_company_connected");
});

var app = builder.Build();

// Configure the HTTP request pipeline.


app.Run();
