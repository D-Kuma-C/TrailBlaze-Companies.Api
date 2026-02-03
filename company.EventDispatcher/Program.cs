using company.EventDispatcher;
using company.Infrastructure;
using company.Shared;
using company.Shared.Dispatcher;
using company.Shared.Events;
using company.Shared.Extensions;
using Dafda.Configuration;
using Microsoft.EntityFrameworkCore;
using Serilog;

//var builder = WebApplication.CreateBuilder(args);
var builder = Host.CreateApplicationBuilder(args); 
// Add services to the container.


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddDbContext<CompanyDbContext>(options =>
{
    options.UseNpgsql(builder.Configuration.GetConnectionString("marten")!).UseSnakeCaseNamingConvention();
});
builder.Services.AddSerilog();

builder.Services.BootstrapApplication(Settings.companyEventDispatcherName);

builder.Services.AddLogging();

builder.Services.AddTransient<IDispatchService, DispatchService>();
builder.Services.AddTransient<IOutboxRepository, OutboxRepository>();
builder.Services.AddHostedService<PollingDispatcher>();
builder.Services.AddProducerFor<IKafkaPublisher, KafkaPublisher>(options =>
{
    options.WithConfigurationSource(builder.Configuration);
    options.WithBootstrapServers($"host.docker.internal:9093");
    options.WithConfiguration("security.protocol", "PLAINTEXT");

    options.Register<CompanyCreated>("company-dev", "company_created", x => x.Id.ToString());
});

var app = builder.Build();

// Configure the HTTP request pipeline.


app.Run();
