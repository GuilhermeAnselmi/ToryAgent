using MediatR;
using ToryAgent.Application.Features.ScriptService.Commands.RefreshScripts;
using ToryAgent.Domain.Interfaces;

namespace ToryAgent.Application.Features.ScriptService.Queries.GetScript
{
    public record GetScriptQuery() : IRequest<List<ScriptViewModel>>;

    public record ScriptViewModel(
        string Name,
        string Type,
        string Description,
        string Arguments
    );

    public class GetScriptQueryHandler : IRequestHandler<GetScriptQuery, List<ScriptViewModel>>
    {
        private readonly IMediator _mediator;
        private readonly IScriptRepository _scriptRepository;

        public GetScriptQueryHandler(IMediator mediator, IScriptRepository scriptRepository)
        {
            _mediator = mediator;
            _scriptRepository = scriptRepository;
        }

        public async Task<List<ScriptViewModel>> Handle(GetScriptQuery request, CancellationToken cancellationToken)
        {
            List<ScriptViewModel> scripts = new();

            await _mediator.Send(new RefreshScriptsCommand(), cancellationToken);

            var dbScripts = await _scriptRepository.GetAllScriptsAsync(cancellationToken);

            foreach (var dbScript in dbScripts)
            {
                scripts.Add(new ScriptViewModel(
                    Name: dbScript.Script,
                    Type: dbScript.ScriptType.ToString(),
                    Description: dbScript.Description,
                    Arguments: dbScript.Arguments
                ));
            }

            return scripts;
        }
    }
}
