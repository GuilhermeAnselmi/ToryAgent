using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using ToryAgent.Application.Background.CpuMonitor;
using ToryAgent.Domain.Interfaces.Infra.Configuration;
using ToryAgent.Infrastructure.Configuration;
using ToryAgent.Infrastructure.Data;

namespace ToryAgent.API;
public static class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSingleton<IAppPaths, AppPaths>();

        builder.Services.ConfigureMiddleware();
        builder.Services.ConfigureUseCases();
        builder.Services.ConfigureServices();
        builder.Services.ConfigureData();
        builder.Services.ConfigureBackground();

        builder.Logging.ClearProviders();
        builder.Host.UseSerilog((context, configuration) =>
            configuration.ReadFrom.Configuration(context.Configuration));

        builder.Services.AddSignalR(hubOptions =>
        {
            hubOptions.EnableDetailedErrors = true;
            hubOptions.KeepAliveInterval = TimeSpan.FromSeconds(30);
        });

        var app = builder.Build();

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.Migrate();
        }

        app.UseExceptionHandler();

        app.UseAuthentication();
        app.UseAuthorization();

        app.ConfigureRoutes();

        app.Lifetime.ApplicationStarted.Register(() =>
        {
            Console.WriteLine("<========================================>");
            Console.WriteLine("API Started!");
            foreach (var url in app.Urls)
            {
                Console.WriteLine($"URL: {url}");
            }
            Console.WriteLine("<========================================>");
        });

        app.Run();
    }

    private static void ConfigureRoutes(this WebApplication app)
    {
        // SignalR
        app.MapHub<TelemetryHub>("/hub/telemetry")
            .RequireAuthorization(); 

        app.MapGet("/", () => "Hello World!");
        app.MapAuthController();
        app.MapScriptController();
    }
}
