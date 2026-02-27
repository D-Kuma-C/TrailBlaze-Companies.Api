using company.API.Services;
using company.Infrastructure;
using company.Infrastructure.Projection;
using company.Shared.Extensions;
using JasperFx.Events.Projections;
using Marten;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using company.Shared.Models;
public class Program
{
    private static void Main(string[] args)
    {
        WebApplication app = CreateWebBuilder(args);
        app.Run();
    }

    public static WebApplication CreateWebBuilder(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();
        builder.Host.UseSerilog();

        builder.Services.BootstrapApplication(company.Shared.Settings.companyApiName);

        builder.Services.AddTransient<IOutboxRepository, OutboxRepository>(); 
        builder.Services.AddScoped<ICompanyServiceInterface, CompanyService>();
        builder.Services.AddScoped<ICompanyValidationService, CompanyValidationService>();

        builder.Services.AddMarten(options =>
        {
            options.AutoCreateSchemaObjects = JasperFx.AutoCreate.All;
            options.Connection(builder.Configuration.GetConnectionString("Marten")!);
            options.UseSystemTextJsonForSerialization();
            options.Projections.Add<CompanyProjection>(ProjectionLifecycle.Inline);
            options.Schema.For<Skill>().Identity(x => x.SkillId);
        });

        builder.Services.AddDbContext<CompanyDbContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString("Marten")!).UseSnakeCaseNamingConvention();
        });

        var app = builder.Build();
        
        app.UseRouting();
        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
{
            options.Servers = new[] { new ScalarServer("http://localhost/company") };
});
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }

        app.UseAuthorization();

        app.MapControllers();
        return app;
    }
}
