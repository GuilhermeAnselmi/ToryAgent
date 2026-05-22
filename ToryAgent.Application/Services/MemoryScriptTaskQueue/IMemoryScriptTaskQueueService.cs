using ToryAgent.Domain.Models.Background;

namespace ToryAgent.Application.Services.MemoryScriptTaskQueue
{
    public interface IMemoryScriptTaskQueueService
    {
        ValueTask AddQueue(ScriptExecutionItem item, CancellationToken cancellationToken = default);
        ValueTask<ScriptExecutionItem> RemoveQueueAsync(CancellationToken cancellationToken = default);
    }
}
