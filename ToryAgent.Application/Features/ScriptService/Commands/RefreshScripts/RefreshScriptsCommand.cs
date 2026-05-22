using MediatR;
using ToryAgent.Domain.Entities;
using ToryAgent.Domain.Entities.Enums;
using ToryAgent.Domain.Interfaces;
using ToryAgent.Domain.Interfaces.Infra.Configuration;

namespace ToryAgent.Application.Features.ScriptService.Commands.RefreshScripts
{
    public record RefreshScriptsCommand() : IRequest;

    public class RefreshScriptsCommandHandler : IRequestHandler<RefreshScriptsCommand>
    {
        private readonly IAppPaths _appPaths;
        private readonly IScriptRepository _scriptRepository;

        public RefreshScriptsCommandHandler(IAppPaths appPaths, IScriptRepository scriptRepository)
        {
            _appPaths = appPaths;
            _scriptRepository = scriptRepository;
        }

        public async Task Handle(RefreshScriptsCommand request, CancellationToken cancellationToken)
        {
            var allowedExtensions = new[] { ".py", ".sh", ".bat", ".exe", "" };
            
            var files = Directory.EnumerateFiles(_appPaths.ScriptsDirectory)
                                 .Where(file => allowedExtensions.Contains(Path.GetExtension(file).ToLower()))
                                 .ToList();

            var dbScripts = await _scriptRepository.GetAllScriptsAsync(cancellationToken);
            var scriptsToAdd = new List<ScriptEntity>();
            var scriptsToRemove = new List<ScriptEntity>();

            foreach (var file in files)
            {
                var fileName = Path.GetFileName(file);

                var script = dbScripts.FirstOrDefault(x => x.Script == fileName);

                if (script == default)
                {
                    var extension = Path.GetExtension(file);
                    var scriptType = extension switch
                    {
                        ".py" => ScriptTypeEnum.Python,
                        ".sh" => ScriptTypeEnum.Shell,
                        ".bat" => ScriptTypeEnum.Batch,
                        ".exe" => ScriptTypeEnum.WinExec,
                        "" => ScriptTypeEnum.LinuxExec,
                        _ => ScriptTypeEnum.None
                    };

                    scriptsToAdd.Add(new ScriptEntity
                    {
                        Script = fileName,
                        ScriptType = scriptType
                    });
                }
            }

            foreach (var dbScript in dbScripts)
            {
                var script = files.FirstOrDefault(x => Path.GetFileName(x) == dbScript.Script);

                if (script == default)
                    scriptsToRemove.Add(dbScript);
            }

            if (scriptsToAdd.Any() || scriptsToRemove.Any())
                await _scriptRepository.SyncScriptsAsync(scriptsToAdd, scriptsToRemove, cancellationToken);
        }
    }
}
