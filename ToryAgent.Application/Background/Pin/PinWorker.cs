using Microsoft.Extensions.Hosting;
using ToryAgent.Application.Services.Pin;

namespace ToryAgent.Application.Background.Pin
{
    public class PinWorker : BackgroundService
    {
        private readonly IPinService _pinService;

        public PinWorker(IPinService pinService)
        {
            _pinService = pinService;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(1000, stoppingToken);

            Console.WriteLine("\n<========================================>");
            Console.WriteLine("Press \"P\" to generate new pin");
            Console.WriteLine("<========================================>\n");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(intercept: true);

                    if (key.Key == ConsoleKey.P)
                    {
                        var pin = _pinService.GeneratePin();
                        var expirate = _pinService.Expiration;

                        Console.WriteLine("<========================================>");
                        Console.WriteLine($"PIN: {pin}");
                        Console.WriteLine($"Expirate: {expirate.ToString("yyyy-MM-dd HH:mm:ss")}");
                        Console.WriteLine("<========================================>\n");

                        await Task.Delay(1000, stoppingToken);
                    }
                }

                await Task.Delay(100, stoppingToken);
            }
        }
    }
}
