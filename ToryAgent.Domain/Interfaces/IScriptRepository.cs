using ToryAgent.Domain.Entities;

namespace ToryAgent.Domain.Interfaces
{
    public interface IScriptRepository
    {
        Task<List<ScriptEntity>> GetAllScriptsAsync(CancellationToken cancellationToken = default);
        Task SyncScriptsAsync(IEnumerable<ScriptEntity> scriptsToAdd, IEnumerable<ScriptEntity> scriptsToRemove, CancellationToken cancellationToken = default);
    }
}
