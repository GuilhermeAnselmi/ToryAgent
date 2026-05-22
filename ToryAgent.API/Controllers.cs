using MediatR;
using Microsoft.AspNetCore.Mvc;
using ToryAgent.Application.Features.AuthService.Commands.Register;
using ToryAgent.Application.Features.ScriptService.Queries.GetScript;
using ToryAgent.Application.Features.ScriptService.Commands.ExecuteScript;

namespace ToryAgent.API
{
    public static class Controllers
    {
        public static void MapAuthController(this WebApplication app)
        {
            app.MapPost("/auth/register", async (
                HttpContext context, 
                IMediator mediator, 
                [FromBody] RegisterCommand command, 
                CancellationToken cancellationToken
            ) =>
            {
                return await mediator.Send(command, cancellationToken);
            }).AllowAnonymous();
        }

        public static void MapScriptController(this WebApplication app)
        {
            app.MapGet("/scripts", async (
                HttpContext context,
                IMediator mediator,
                CancellationToken cancellationToken
            ) =>
            {
                return await mediator.Send(new GetScriptQuery(), cancellationToken);
            }).RequireAuthorization();

            app.MapPost("/scripts/execute", async (
                HttpContext context,
                IMediator mediator,
                [FromBody] ExecuteScriptCommand command,
                CancellationToken cancellationToken
            ) =>
            {
                await mediator.Send(command, cancellationToken);

                return Results.Ok();
            }).RequireAuthorization();
        }
    }
}
