using gymus_server.Shared.Dtos;
using gymus_server.Shared.Utlis;
using Microsoft.AspNetCore.Authorization;

namespace gymus_server.GymusApp.Reports;

public static class RevenueReportsEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapRevenueReportsEndpoints()
        {
            var group = endpoints.MapGroup("api/reports")
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner" }
                );

            group.MapGet("total-revenue", GetTotalRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-revenue", GetMonthlyRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-store-revenue", GetTotalStoreRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-store-revenue", GetMonthlyStoreRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-sessions-revenue", GetTotalSessionRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-sessions-revenue", GetMonthlySessionRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet(
                    "total-memberships-revenue",
                    GetTotalMembershipsRevenue
                )
                .Produces(StatusCodes.Status200OK);
            group.MapGet(
                    "monthly-memberships-revenue",
                    GetMonthlyMembershipsRevenue
                )
                .Produces(StatusCodes.Status200OK);
            group.MapGet(
                    "total-active-memberships-revenue",
                    GetTotalActiveMembershipsRevenue
                )
                .Produces(StatusCodes.Status200OK);
            group.MapGet(
                    "monthly-active-memberships-revenue",
                    GetMonthlyActiveMembershipsRevenue
                )
                .Produces(StatusCodes.Status200OK);
            group.MapGet("today-revenue", GetTodayRevenue)
                .Produces(StatusCodes.Status200OK);
        }
    }

    private static async Task<IResult> GetTotalRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.TotalRevenue(activeUserId) switch
        {
            Success<decimal> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetMonthlyRevenue(
        IRevenueReportsService revenueReportsService,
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
        return await revenueReportsService.MonthlyRevenue(activeUserId) switch
        {
            Success<decimal> success => Results.Ok(success),
            Error<ErrorResponseDto> error => Results.InternalServerError(error)
        };
    }

    private static async Task<IResult> GetTotalStoreRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.TotalStoreRevenue(activeUserId)
            switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetMonthlyStoreRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.MonthlyStoreRevenue(activeUserId)
            switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetTotalSessionRevenue(
        IRevenueReportsService revenueReportsService,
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
        return await revenueReportsService.TotalSessionRevenue(activeUserId)
            switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetMonthlySessionRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.MonthlySessionRevenue(activeUserId)
            switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetTotalMembershipsRevenue(
        IRevenueReportsService revenueReportsService,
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
        return await revenueReportsService.TotalMembershipsRevenue(activeUserId)
            switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetMonthlyMembershipsRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.MonthlyMembershipsRevenue(
                activeUserId
            ) switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetTotalActiveMembershipsRevenue(
        IRevenueReportsService revenueReportsService,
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
        return await revenueReportsService.TotalActiveMembershipsRevenue(
                activeUserId
            ) switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetMonthlyActiveMembershipsRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.MonthlyActiveMembershipsRevenue(
                activeUserId
            ) switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    private static async Task<IResult> GetTodayRevenue(
        IRevenueReportsService revenueReportsService,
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
        /**/
        return await revenueReportsService.TodayRevenue(
                activeUserId
            ) switch
            {
                Success<decimal> success => Results.Ok(success),
                Error<ErrorResponseDto> error => Results.InternalServerError(error)
            };
    }

    public static async Task<IResult> GetFromYearToYearRevenue(
        IRevenueReportsService revenueReportsService,
        HttpContext context
    )
    {
        throw new NotImplementedException();
    }

    public static async Task<IResult> GetFromMonthToMonthRevenue(
        IRevenueReportsService revenueReportsService,
        HttpContext context
    )
    {
        throw new NotImplementedException();
    }

    public static async Task<IResult> GetFromDayToDayRevenue(
        IRevenueReportsService revenueReportsService,
        HttpContext context
    )
    {
        throw new NotImplementedException();
    }
}