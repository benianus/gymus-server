using FluentValidation;
using gymus_server.GymusApp.Auth.Dtos.Requests;
using gymus_server.GymusApp.Auth.Dtos.Responses;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace gymus_server.GymusApp.Auth;

public static class UserEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapUserEndpoints()
        {
            var group = endpoints.MapGroup("api/auth");

            group.MapPost("login", Login)
                .AllowAnonymous()
                .RequireRateLimiting(
                    nameof(RateLimiterPolicies.AuthRateLimiter)
                )
                .ProducesProblem(StatusCodes.Status200OK)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status500InternalServerError);

            group.MapPost("register", Register)
                .AllowAnonymous()
                .RequireRateLimiting(
                    nameof(RateLimiterPolicies.AuthRateLimiter)
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("refresh", RefreshToken)
                .RequireAuthorization()
                .RequireRateLimiting(
                    nameof(RateLimiterPolicies.AuthRateLimiter)
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("logout", Logout)
                .RequireAuthorization()
                .RequireRateLimiting(
                    nameof(RateLimiterPolicies.AuthRateLimiter)
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);
        }
    }

    private static async Task<IResult> Login(
        [FromBody] LoginRequestDto loginRequestDto,
        IAuthService authService,
        IValidator<LoginRequestDto> loginRequestValidator,
        ILogger<Program> logger,
        HttpContext httpContext,
        HttpRequest httpRequest
    )
    {
        logger.LogInformation(
            "Starting Login Request {Method} {Host} {Path} {Ip} {Port} {Time}",
            httpRequest.Method,
            httpRequest.Host.Value,
            httpContext.Connection.RemoteIpAddress,
            httpContext.Connection.RemotePort,
            httpRequest.Path.Value,
            DateTime.UtcNow
        );

        var validationResult =
            await loginRequestValidator.ValidateAsync(loginRequestDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(e => e.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);

            logger.LogError(
                "Login request failed {Method} {Host} {Path} {Ip} {Port} {Time}, Validation Errors: {ValidationErrors}",
                httpRequest.Method,
                httpRequest.Host.Value,
                httpContext.Connection.RemoteIpAddress,
                httpContext.Connection.RemotePort,
                httpRequest.Path.Value,
                DateTime.UtcNow,
                errors
            );

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        var result = await authService.Login(loginRequestDto);
        switch (result)
        {
            case Success<AuthResponseDto> success:
            {
                logger.LogInformation(
                    "Login request succeed {Method} {Host} {Path} {Ip} {Port} {Time}",
                    httpRequest.Method,
                    httpRequest.Host.Value,
                    httpContext.Connection.RemoteIpAddress,
                    httpContext.Connection.RemotePort,
                    httpRequest.Path.Value,
                    DateTime.UtcNow
                );
                return Results.Ok(success);
            }
            case Error<ErrorResponseDto> error:
            {
                logger.LogError(
                    "Login request failed {Method} {Host} {Path} {Ip} {Port} {Time}, Errors: {Error}",
                    httpRequest.Method,
                    httpRequest.Host.Value,
                    httpRequest.Path.Value,
                    httpContext.Connection.RemoteIpAddress,
                    httpContext.Connection.RemotePort,
                    DateTime.UtcNow,
                    error
                );

                return Results.InternalServerError(error);
            }
            default:
            {
                logger.LogError(
                    "Login request failed {Method} {Host} {Path} {Ip} {Port} {Time}, Errors: {Error}",
                    httpRequest.Method,
                    httpRequest.Host.Value,
                    httpContext.Connection.RemoteIpAddress,
                    httpContext.Connection.RemotePort,
                    httpRequest.Path.Value,
                    DateTime.UtcNow,
                    ErrorMessages.UnknownError.GetDisplayName()
                );

                return Results.Json(
                    ErrorMessages.UnknownError.GetDisplayName(),
                    statusCode: StatusCodes.Status500InternalServerError
                );
            }
        }
    }

    private static async Task<IResult> Register(
        RegisterRequestDto registerRequestDto,
        IAuthService authService,
        IValidator<RegisterRequestDto> registerRequestValidator,
        HttpContext httpContext,
        ILogger<Program> logger
    )
    {
        var validationResult =
            await registerRequestValidator.ValidateAsync(registerRequestDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(error => error.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return TypedResults
                .BadRequest(
                    new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
                );
        }

        /*
         *
         */
        var result = await authService.Register(registerRequestDto);
        return result switch
        {
            Success<AuthResponseDto> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> RefreshToken(
        RefreshTokenRequestDto refreshTokenRequestDto,
        IAuthService authService,
        IValidator<RefreshTokenRequestDto> refreshTokenRequestValidator
    )
    {
        var validationResult =
            await refreshTokenRequestValidator.ValidateAsync(
                refreshTokenRequestDto
            );
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(e => e.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return Results.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        var result = await authService.RefreshToken(refreshTokenRequestDto);
        return result switch
        {
            Error<ErrorResponseDto> error => Results.InternalServerError(error),
            Success<RefreshTokenResponseDto> success => Results.Ok(success)
        };
    }

    private static async Task<IResult> Logout(
        [FromBody] LogoutRequestDto logoutRequestDto,
        IAuthService authService,
        IValidator<LogoutRequestDto> logoutRequestValidator
    )
    {
        var validationResult =
            await logoutRequestValidator.ValidateAsync(logoutRequestDto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(e => e.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return Results.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        var result = await authService.Logout(logoutRequestDto);
        return result switch
        {
            Success<string> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }
}