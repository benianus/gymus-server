using gymus_server.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;

namespace gymus_server.GymusApp.Reports;

public static class RevenueReportsEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapRevenueReportsEndpoints()
        {
            var group = endpoints.MapGroup("api/reports")
                    .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner" });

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
            group.MapGet("total-memberships-revenue", GetTotalMembershipsRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-memberships-revenue", GetMonthlyMembershipsRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("total-active-memberships-revenue", GetTotalActiveMembershipsRevenue)
                .Produces(StatusCodes.Status200OK);
            group.MapGet("monthly-active-memberships-revenue", GetMonthlyActiveMembershipsRevenue)
                .Produces(StatusCodes.Status200OK);
        }
    }

    private static async Task<IResult> GetTotalRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(new Success<decimal>(await revenueReportsService.TotalRevenue()));
    }

    private static async Task<IResult> GetMonthlyRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(new Success<decimal>(await revenueReportsService.MonthlyRevenue()));
    }

    private static async Task<IResult> GetTotalStoreRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(new Success<decimal>(await revenueReportsService.TotalStoreRevenue()));
    }

    private static async Task<IResult> GetMonthlyStoreRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(new Success<decimal>(await revenueReportsService.MonthlyStoreRevenue()));
    }

    private static async Task<IResult> GetTotalSessionRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(new Success<decimal>(await revenueReportsService.TotalSessionRevenue()));
    }

    private static async Task<IResult> GetMonthlySessionRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(
            new Success<decimal>(await revenueReportsService.MonthlySessionRevenue())
        );
    }

    private static async Task<IResult> GetTotalMembershipsRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(
            new Success<decimal>(await revenueReportsService.TotalMembershipsRevenue())
        );
    }

    private static async Task<IResult> GetMonthlyMembershipsRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(
            new Success<decimal>(await revenueReportsService.MonthlyMembershipsRevenue())
        );
    }

    private static async Task<IResult> GetTotalActiveMembershipsRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(
            new Success<decimal>(await revenueReportsService.TotalActiveMembershipsRevenue())
        );
    }

    private static async Task<IResult> GetMonthlyActiveMembershipsRevenue(
        IRevenueReportsService revenueReportsService
    )
    {
        return Results.Ok(
            new Success<decimal>(await revenueReportsService.MonthlyActiveMembershipsRevenue())
        );
    }
}