using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Npgsql;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.Grafana.Loki;
using System.Diagnostics;


namespace company.Shared.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection BootstrapApplication(this IServiceCollection services, string serviceName)
    {
        services.AddOpenTelemetry()
            .ConfigureResource(p =>
            {
                p.AddService(serviceName, serviceNamespace: "trailblaze")
                .AddAttributes(
                        new List<KeyValuePair<string, object>>()
                        {
                                new KeyValuePair<string, object>("env", "dev")
                        });
            })
            .WithTracing(builder =>
            {
                builder.AddAspNetCoreInstrumentation();
                builder.AddHttpClientInstrumentation();
                builder.AddNpgsql();
                builder.AddSource(Settings.additionalSources);
                builder.AddOtlpExporter(builder =>
                {
                    builder.Endpoint = new Uri("http://localhost:4317");
                    builder.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.Grpc;
                });
            });

        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.With<TraceIdEnricher>()
            .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
            .MinimumLevel.Override("System.Net.Http.HttpClient", LogEventLevel.Warning)
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
                restrictedToMinimumLevel: LogEventLevel.Information,
                theme: Serilog.Sinks.SystemConsole.Themes.SystemConsoleTheme.Literate
            )
            .WriteTo.GrafanaLoki("http://localhost:3100", new List<LokiLabel>() {
                    new LokiLabel() { Key = "service_name", Value = serviceName },
                    new LokiLabel() { Key = "env", Value = "dev" },
            })
            .WriteTo.OpenTelemetry(options =>
            {
                options.Endpoint = "http://localhost:4317";

                options.ResourceAttributes.Add("traceId", Activity.Current?.TraceId.ToString() ?? "No Trace Started");
                options.ResourceAttributes.Add("service.name", serviceName);
            })

            .CreateLogger();


        var loggerFactory = services.BuildServiceProvider().GetRequiredService<ILoggerFactory>();
        var logger = loggerFactory.CreateLogger("Bootstrap");
        logger.LogInformation("Starting {serviceName}", serviceName);

        return services;
    }
}
