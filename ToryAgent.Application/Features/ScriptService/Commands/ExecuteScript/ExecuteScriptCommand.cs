using MediatR;
using ToryAgent.Application.Services.MemoryScriptTaskQueue;
using ToryAgent.Domain.Models.Background;

namespace ToryAgent.Application.Features.ScriptService.Commands.ExecuteScript
{
    public record ExecuteScriptCommand() : IRequest;

    public class ExecuteScriptCommandHandler : IRequestHandler<ExecuteScriptCommand>
    {
        private readonly IMemoryScriptTaskQueueService _memoryScriptQueue;

        public ExecuteScriptCommandHandler(IMemoryScriptTaskQueueService memoryScriptQueue)
        {
            _memoryScriptQueue = memoryScriptQueue;
        }

        public async Task Handle(ExecuteScriptCommand request, CancellationToken cancellationToken)
        {
            await _memoryScriptQueue.AddQueue(new ScriptExecutionItem(), cancellationToken);
        }
    }
}
