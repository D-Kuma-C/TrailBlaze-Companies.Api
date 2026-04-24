using company.API.Services;
using company.Infrastructure;
using company.Infrastructure.Projection;
using Shared.Backend.Extensions;
using Shared.Backend.Models;
using JasperFx.Events.Projections;
using Marten;
using Microsoft.AspNetCore.Diagnostics;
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

        builder.Services.BootstrapApplication(company.Shared.Settings.companyApiName, "dafda", "dafda-extentions", "outbox");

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
        app.UseExceptionHandler(err => err.Run(async ctx =>
        {
            //exception handling middleware that maps exceptions to appropriate HTTP status codes and messages
            var exception = ctx.Features.Get<IExceptionHandlerFeature>()?.Error;
            var (status, message) = exception switch
            {
                CompanyNotFoundException e => (StatusCodes.Status404NotFound, e.Message),
                InvalidPaymentInformationException e => (StatusCodes.Status422UnprocessableEntity, e.Message),
                KeyNotFoundException e => (StatusCodes.Status404NotFound, e.Message),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred")
            };
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/json";
            await ctx.Response.WriteAsJsonAsync(new { error = message });
        }));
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
