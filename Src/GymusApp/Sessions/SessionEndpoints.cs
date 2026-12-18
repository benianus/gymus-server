using FluentValidation;
using gymus_server.GymusApp.Sessions.Dtos.Requests;
using gymus_server.GymusApp.Sessions.Dtos.Responses;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
using gymus_server.Shared.Utlis;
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
        HttpContext context,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 9
    )
    {
        /*
         * get authenticated user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        /*
         * calling service layer
         */
        var result = await sessionService.ViewSessions(page, pageSize, activeUserId);
        return result switch
        {
            Success<PagedResponse<List<SessionResponseDto>>> success => TypedResults.Ok(success),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    private static async Task<IResult> RegisterSession(
        [FromBody] SessionRegisterRequestDto dto,
        IValidator<SessionRegisterRequestDto> registerSessionRequestValidator,
        ISessionService sessionService,
        HttpContext context
    )
    {
        /*
         * get authenticated user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        /*
         * validate coming request body
         */
        var validationResult = await registerSessionRequestValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(x => x.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return TypedResults.BadRequest(new Error<ErrorResponseDto>(new ErrorResponseDto(errors)));
        }

        /*
         * calling service layer
         */
        var result = await sessionService.RegisterSession(dto, activeUserId);
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status201Created
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }
}