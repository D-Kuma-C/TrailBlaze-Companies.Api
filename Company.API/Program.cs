using company.Api.Projection;
using company.API.Services;
using company.Infrastructure;
using company.Shared.Extensions;
using JasperFx.Events.Projections;
using Marten;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;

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
            /*  options.Events.AddMaskingRuleForProtectedInformation<company.Shared.Events.CompanyPaymentinformationUpdated>(x =>
            {
                x.AccountNumber = "****";
                x.IBAN = "****";
                x.BIC = "****";
                x.EAN = "****";
                x.RegNumber = "****";
                x.VatCode = "****";
            });  */
            options.Events.AddMaskingRuleForProtectedInformation<company.Shared.Events.CompanyDeleted>(x =>
            {
                x.CVR = "****";
                x.IBAN = "****";
                x.BIC = "****";
                x.EAN = "****";
                x.AccountNumber = "****";
                x.RegNumber = "****";
                x.VatCode = "****";
            });
        });

        builder.Services.AddDbContext<CompanyDbContext>(options =>
        {
            options.UseNpgsql(builder.Configuration.GetConnectionString("Marten")!).UseSnakeCaseNamingConvention();
        });

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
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
