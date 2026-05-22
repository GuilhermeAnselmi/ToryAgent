using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ToryAgent.Application.Services.MemoryScriptTaskQueue;

namespace ToryAgent.Application.Background.ScriptExecution
{
    public class ScriptExecutionWorker : BackgroundService
    {
        private readonly ILogger<ScriptExecutionWorker> _logger;
        private readonly IMemoryScriptTaskQueueService _memoryScriptQueue;

        public ScriptExecutionWorker(ILogger<ScriptExecutionWorker> logger, IMemoryScriptTaskQueueService memoryScriptQueue)
        {
            _logger = logger;
            _memoryScriptQueue = memoryScriptQueue;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var item = await _memoryScriptQueue.RemoveQueueAsync(stoppingToken);

                    if (item != default)
                    {

                    }

                    await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred while executing the script.");
                }
            }
        }
    }
}
