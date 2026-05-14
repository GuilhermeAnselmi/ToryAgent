using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Hosting;
using ToryAgent.Domain.Interfaces.Infra.Services;

namespace ToryAgent.Application.Background.CpuMonitor
{
    public class CpuMonitorWorker : BackgroundService
    {
        private const int _delay = 200;

        private readonly IHubContext<TelemetryHub> _hub;
        private readonly IHardwareService _hardware;

        public CpuMonitorWorker(IHubContext<TelemetryHub> hub, IHardwareService hardware)
        {
            _hub = hub;
            _hardware = hardware;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var infos = await _hardware.GetHardwareInfosAsync();

                await _hub.Clients.All.SendAsync("Telemetry", infos, cancellationToken: stoppingToken);

                await Task.Delay(_delay, stoppingToken);
            }
        }
    }
}
