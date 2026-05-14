using Microsoft.EntityFrameworkCore;
using ToryAgent.Domain.Entities;
using ToryAgent.Domain.Interfaces;

namespace ToryAgent.Infrastructure.Data.Repositories
{
    public class ScriptRepository : IScriptRepository
    {
        private readonly AppDbContext _db;

        public ScriptRepository(AppDbContext db) => _db = db;

        public async Task<List<ScriptEntity>> GetAllScriptsAsync(CancellationToken cancellationToken = default)
        {
            return await _db.Scripts.AsNoTracking().ToListAsync(cancellationToken);
        }

        public async Task SyncScriptsAsync(IEnumerable<ScriptEntity> scriptsToAdd, IEnumerable<ScriptEntity> scriptsToRemove, CancellationToken cancellationToken)
        {
            if (scriptsToAdd.Any())
                await _db.Scripts.AddRangeAsync(scriptsToAdd, cancellationToken);

            if (scriptsToRemove.Any())
                _db.Scripts.RemoveRange(scriptsToRemove);

            await _db.SaveChangesAsync(cancellationToken);
        }
    }
}
