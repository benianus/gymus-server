using FluentValidation;
using gymus_server.GymusApp.Memberships.Dtos.Requests;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
using gymus_server.Shared.Security;
using gymus_server.Shared.Utlis;
using gymus_server.Src.GymusApp.Memberships;
using gymus_server.Src.GymusApp.Memberships.Dtos.Responses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gymus_server.GymusApp.Memberships;

public static class MembershipEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapMembersEndpoints()
        {
            var group = endpoints.MapGroup("api/members");

            group.MapGet("", GetAllMembers)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = nameof(Roles.Owner) }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapGet("{memberId}", GetMemberCard)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee, Member" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapGet("recent-checks", GetRecentChecksInMembers)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapPost("", RegisterMember)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapPost(
                    "record/{memberId}/attendance",
                    RecordMemberAttendance
                )
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapPost("{memberId}/renew", RenewMembership)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapPut("{memberId}", UpdateMember)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);

            group.MapDelete("{memberId}", DeleteMember)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status401Unauthorized)
                .Produces(StatusCodes.Status403Forbidden);
        }
    }

    private static async Task<IResult> GetAllMembers(
        IMembershipService membershipService,
        HttpContext context,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 9
    )
    {
        /*
         *
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );
        /*
         *
         */
        var result = await membershipService.GetAllMembers(
            page,
            pageSize,
            activeUserId
        );
        return result switch
        {
            Success<PagedResponse<List<MemberResponseDto>>> success => TypedResults.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }


    /**
     * Role-Based Authorization Policy
     */
    public static async Task<IResult> GetMemberCard(
        int memberId,
        IMembershipService membershipService,
        IAuthorizationService authorizationService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        if (Helpers.IsIdValid(memberId))
            return Results.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid Id"))
            );

        /***
         * Ownership Authorization Policy
         */
        var authorizationResult = await authorizationService.AuthorizeAsync(
            context.User,
            memberId,
            nameof(AuthorizationPolicies.MembershipsOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors = authorizationResult.Failure
                             ?.FailureReasons
                             .Select(failure => failure.Message)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);

            return Results.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors)),
                statusCode: StatusCodes.Status403Forbidden
            );
        }

        var result =
            await membershipService.GetMemberCard(memberId, activeUserId);
        return result switch
        {
            Success<MemberCardResponseDto> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    public static async Task<IResult> GetRecentChecksInMembers(
        IMembershipService membershipService,
        HttpContext context
    )
    {
        /*
         * get the active user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        /*
         * call service layer
         */
        var result =
            await membershipService.GetRecentChecksInMembers(activeUserId);
        return result switch
        {
            Success<HashSet<RecentMemberChecksInDto>> success => Results.Ok(
                success
            ),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> RegisterMember(
        [FromForm] RegisterMemberRequestDto dto,
        IMembershipService membershipService,
        IValidator<RegisterMemberRequestDto> registerMemberValidator,
        HttpContext context
    )
    {
        /*
         * get the active user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        var validationResult = await registerMemberValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(error => error.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return Results.BadRequest(new Error<ErrorResponseDto>(new ErrorResponseDto(errors)));
        }

        var result =
            await membershipService.RegisterMembership(dto, activeUserId);
        return result switch
        {
            Success<string> success => Results.Json(
                success,
                statusCode: StatusCodes.Status201Created
            ),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    public static async Task<IResult> RecordMemberAttendance(
        [FromRoute] int memberId,
        IMembershipService membershipService,
        SecurityUtils securityUtils,
        IAuthorizationService authorizationService,
        HttpContext context
    )
    {
        /*
         * get the active user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        if (Helpers.IsIdValid(memberId))
            return Results.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid Id"))
            );

        var authorizationResult = await authorizationService.AuthorizeAsync(
            context.User,
            memberId,
            nameof(AuthorizationPolicies.MembershipsOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors = authorizationResult.Failure
                             .FailureReasons
                             .Select(failure => failure.Message)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors)),
                statusCode: StatusCodes.Status403Forbidden
            );
        }

        var result =
            await membershipService.RecordAttendance(memberId, activeUserId);
        return result switch
        {
            Success<string> success => Results.Json(
                success,
                statusCode: StatusCodes.Status201Created
            ),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    public static async Task<IResult> RenewMembership(
        [FromRoute] int memberId,
        IMembershipService membershipService,
        IAuthorizationService authorizationService,
        HttpContext context
    )
    {
        /*
         * get the active user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        /*
         * validate coming id
         */
        if (Helpers.IsIdValid(memberId))
            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid Id"))
            );

        /*
         * validate authorization
         */
        var authorizationResult = await authorizationService.AuthorizeAsync(
            context.User,
            memberId,
            nameof(AuthorizationPolicies.MembershipsOwner)
        );

        if (!authorizationResult.Succeeded)
        {
            var errors =
                authorizationResult.Failure
                    .FailureReasons
                    .Select(failure => failure.Message)
                    .ToString()
                ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors)),
                statusCode: StatusCodes.Status403Forbidden
            );
        }

        /*
         * call service layer
         */
        var result =
            await membershipService.RenewMembership(memberId, activeUserId);
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status201Created
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    public static async Task<IResult> UpdateMember(
        [FromRoute] int memberId,
        [FromBody] UpdateMemberRequestDto dto,
        IMembershipService membershipService,
        IValidator<UpdateMemberRequestDto> memberUpdateRequestValidator,
        IAuthorizationService authorizationService,
        HttpContext context
    )
    {
        /*
         * get the active user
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
        var validationResult =
            await memberUpdateRequestValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(error => error.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return Results.BadRequest(new Error<ErrorResponseDto>(new ErrorResponseDto(errors)));
        }

        /*
         * validate path parameter
         */
        if (Helpers.IsIdValid(memberId))
            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid Id"))
            );

        var authorizationResult = await authorizationService.AuthorizeAsync(
            context.User,
            memberId,
            nameof(AuthorizationPolicies.MembershipsOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors =
                authorizationResult.Failure
                    .FailureReasons
                    .Select(failure => failure.Message)
                    .ToString()
                ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors)),
                statusCode: StatusCodes.Status403Forbidden
            );
        }

        var result = await membershipService.UpdateMember(
            memberId,
            activeUserId,
            dto
        );
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status204NoContent
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    public static async Task<IResult> DeleteMember(
        [FromRoute] int memberId,
        IMembershipService membershipService,
        IAuthorizationService authorizationService,
        HttpContext context
    )
    {
        /*
         * get the active user
         */
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        /*
         *
         */
        if (Helpers.IsIdValid(memberId))
            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid Id"))
            );

        var authorizationResult = await authorizationService.AuthorizeAsync(
            context.User,
            memberId,
            nameof(AuthorizationPolicies.MembershipsOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors =
                authorizationResult.Failure
                    .FailureReasons
                    .Select(failure => failure.Message)
                    .ToString()
                ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors)),
                statusCode: StatusCodes.Status403Forbidden
            );
        }

        var result =
            await membershipService.DeleteMember(memberId, activeUserId);
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status204NoContent
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }
}