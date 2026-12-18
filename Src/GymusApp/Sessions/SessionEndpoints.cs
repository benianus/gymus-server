using FluentValidation;
using gymus_server.GymusApp.Sessions.Dtos.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gymus_server.GymusApp.Sessions;

public static class SessionEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapSessionEndpoints()
        {
            var group = endpoints.MapGroup("api/sessions")
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner, Employee" });

            group.MapGet("", ViewSessions)
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("", RegisterSession)
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);
        }
    }

    private static async Task<IResult> ViewSessions(
        ISessionService sessionService,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 9
    )
    {
        var pagedResponse = await sessionService.ViewSessions(page, pageSize);
        return Results.Ok(pagedResponse);
    }

    private static async Task<IResult> RegisterSession(
        [FromBody] SessionRegisterRequestDto request,
        IValidator<SessionRegisterRequestDto> registerSessionRequestValidator,
        ISessionService sessionService
    )
    {
        await registerSessionRequestValidator.ValidateAndThrowAsync(request);
        await sessionService.RegisterSession(request);
        return Results.StatusCode(StatusCodes.Status201Created);
    }
}
