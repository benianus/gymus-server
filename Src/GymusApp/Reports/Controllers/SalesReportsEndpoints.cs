using gymus_server.Shared.Dtos;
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

    private static async Task<IResult> GetTotalSales(ISalesReportsService salesReportsService)
    {
        return Results.Ok(new Success<int>(await salesReportsService.TotalSales()));
    }

    private static async Task<IResult> GetMonthlySales(ISalesReportsService salesReportsService)
    {
        return Results.Ok(new Success<int>(await salesReportsService.MonthlySales()));
    }

    private static async Task<IResult> GetTotalStoreSales(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.TotalStoreSales()));
    }

    private static async Task<IResult> GetMonthlyStoreSales(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.MonthlyStoreSales()));
    }

    private static async Task<IResult> GetTotalSessions(ISalesReportsService salesReportsService)
    {
        return Results.Ok(new Success<int>(await salesReportsService.TotalSessions()));
    }

    private static async Task<IResult> GetMonthlySessions(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.MonthlySessions()));
    }

    private static async Task<IResult> GetTotalMemberships(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.TotalMemberships()));
    }

    private static async Task<IResult> GetMonthlyMemberships(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.MonthlyMemberships()));
    }

    private static async Task<IResult> GetTotalActiveMemberships(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.TotalActiveMemberships()));
    }

    private static async Task<IResult> GetMonthlyActiveMemberships(
        ISalesReportsService salesReportsService
    )
    {
        return Results.Ok(new Success<int>(await salesReportsService.MonthlyActiveMemberships()));
    }
}