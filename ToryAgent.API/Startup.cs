using FluentValidation;
using Hardware.Info;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using ToryAgent.API.Middleware;
using ToryAgent.Application.Background.CpuMonitor;
using ToryAgent.Application.Background.Pin;
using ToryAgent.Application.Background.ScriptExecution;
using ToryAgent.Application.Common;
using ToryAgent.Application.Services.MemoryScriptTaskQueue;
using ToryAgent.Application.Services.Pin;
using ToryAgent.Domain.Interfaces;
using ToryAgent.Domain.Interfaces.Infra.Configuration;
using ToryAgent.Domain.Interfaces.Infra.Services;
using ToryAgent.Infrastructure.Data;
using ToryAgent.Infrastructure.Data.Repositories;
using ToryAgent.Infrastructure.Services;

namespace ToryAgent.API
{
    public static class Startup
    {
        public static void ConfigureMiddleware(this IServiceCollection services)
        {
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();

            const string schemeName = "DeviceAuth";

            services.AddAuthentication(schemeName)
                .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(schemeName, null);
            services.AddAuthorization();
        }

        public static void ConfigureUseCases(this IServiceCollection services)
        {
            var assemblyApplication = AppDomain.CurrentDomain.Load("ToryAgent.Application");
            services.AddValidatorsFromAssembly(assemblyApplication);
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(assemblyApplication);
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            });
        }

        public static void ConfigureServices(this IServiceCollection services)
        {
            services.AddSingleton<IHardwareInfo, HardwareInfo>();

            services.AddSingleton<IPinService, PinService>();
            services.AddSingleton<IMemoryScriptTaskQueueService, MemoryScriptTaskQueueService>();
            services.AddSingleton<IHardwareService, HardwareService>();
        }

        public static void ConfigureData(this IServiceCollection services)
        {
            services.AddDbContext<AppDbContext>((sp, options) =>
            {
                var paths = sp.GetRequiredService<IAppPaths>();
                options.UseSqlite($"Data Source={paths.DatabaseFilePath}");
            });

            services.AddScoped<IDeviceRepository, DeviceRepository>();
            services.AddScoped<IScriptRepository, ScriptRepository>();
        }

        public static void ConfigureBackground(this IServiceCollection services)
        {
            services.AddHostedService<CpuMonitorWorker>();
            services.AddHostedService<PinWorker>();
            services.AddHostedService<ScriptExecutionWorker>();
        }
    }
}
