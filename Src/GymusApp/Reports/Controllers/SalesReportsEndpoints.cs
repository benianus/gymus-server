using gymus_server.Shared.Dtos;
using gymus_server.Shared.Utlis;
using Microsoft.AspNetCore.Authorization;

namespace gymus_server.GymusApp.Reports;

public static class SalesReportsEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapSalesReportsEndpoints()
        {
            var group = endpoints.MapGroup("api/reports")
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner" });

            group.MapGet("total-sales", GetTotalSales)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-sales", GetMonthlySales)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-store-sales", GetTotalStoreSales)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-store-sales", GetMonthlyStoreSales)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-sessions-sales", GetTotalSessions)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-sessions-sales", GetMonthlySessions)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-memberships-sales", GetTotalMemberships)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-memberships-sales", GetMonthlyMemberships)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-active-memberships-sales", GetTotalActiveMemberships)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-active-memberships-sales", GetMonthlyActiveMemberships)
                .Produces(StatusCodes.Status200OK);
        }
    }

    private static async Task<IResult> GetTotalSales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.TotalSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetMonthlySales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.MonthlySales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetTotalStoreSales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.TotalStoreSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetMonthlyStoreSales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.MonthlyStoreSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetTotalSessions(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.TotalSessionsSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetMonthlySessions(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.MonthlySessionsSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetTotalMemberships(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.TotalMembershipsSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetMonthlyMemberships(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.MonthlyMembershipsSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetTotalActiveMemberships(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.TotalActiveMembershipsSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetMonthlyActiveMemberships(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        var activeUserId = Helpers.GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        return await salesReportsService.MonthlyActiveMembershipsSales(activeUserId) switch
        {
            Success<int> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    public static async Task<IResult> FromYearToYearSales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        throw new NotImplementedException();
    }

    public static async Task<IResult> FromMonthToMonthSales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        throw new NotImplementedException();
    }

    public static async Task<IResult> FromDayToDaySales(
        ISalesReportsService salesReportsService,
        HttpContext context
    )
    {
        throw new NotImplementedException();
    }
}