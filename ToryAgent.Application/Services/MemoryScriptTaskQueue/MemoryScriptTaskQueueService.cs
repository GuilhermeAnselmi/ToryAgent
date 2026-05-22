using Microsoft.Extensions.Logging;
using System.Threading.Channels;
using ToryAgent.Domain.Models.Background;

namespace ToryAgent.Application.Services.MemoryScriptTaskQueue
{
    public class MemoryScriptTaskQueueService : IMemoryScriptTaskQueueService
    {
        private readonly ILogger<MemoryScriptTaskQueueService> _logger;
        private readonly Channel<ScriptExecutionItem> _channel;

        public MemoryScriptTaskQueueService(ILogger<MemoryScriptTaskQueueService> logger)
        {
            _logger = logger;

            var options = new BoundedChannelOptions(100)
            {
                FullMode = BoundedChannelFullMode.Wait
            };
            _channel = Channel.CreateBounded<ScriptExecutionItem>(options);
        }

        public async ValueTask AddQueue(ScriptExecutionItem item, CancellationToken cancellationToken = default)
        {
            try
            {
                await _channel.Writer.WriteAsync(item);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while adding item to the queue.\nScript: {item.ScriptName}\nArgs: {item.Arguments}");
            }
        }

        public async ValueTask<ScriptExecutionItem> RemoveQueueAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _channel.Reader.ReadAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while removing item from the queue.");
                return default;
            }
        }
    }
}
