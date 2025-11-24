using company.Api.Projection;
using JasperFx.Events.Projections;
using Marten;
using Scalar.AspNetCore;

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

        builder.Services.AddMarten(options =>
        {
            options.AutoCreateSchemaObjects = JasperFx.AutoCreate.All;
            options.Connection(builder.Configuration.GetConnectionString("Marten")!);
            options.UseSystemTextJsonForSerialization();
            options.Projections.Add<CompanyProjection>(ProjectionLifecycle.Inline);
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
