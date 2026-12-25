using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Reports;

public class RevenueReportsService(
    RevenueReportsRepository revenueReportsRepository
) : IRevenueReportsService
{
    public async Task<Result<decimal, ErrorResponseDto>> TotalRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.TotalRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> MonthlyRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.MonthlyRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> TotalStoreRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.TotalStoreRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> MonthlyStoreRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.MonthlyStoreRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> TotalSessionRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.TotalSessionRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> MonthlySessionRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.MonthlySessionRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> TotalMembershipsRevenue(
        int userId
    )
    {
        return new Success<decimal>(
            await revenueReportsRepository.TotalMembershipsRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> MonthlyMembershipsRevenue(
        int userId
    )
    {
        return new Success<decimal>(
            await revenueReportsRepository.MonthlyMembershipsRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> TotalActiveMembershipsRevenue(
        int userId
    )
    {
        return new Success<decimal>(
            await revenueReportsRepository.TotalActiveMembershipsRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> MonthlyActiveMembershipsRevenue(
        int userId
    )
    {
        return new Success<decimal>(
            await revenueReportsRepository.MonthlyActiveMembershipsRevenue(
                userId
            )
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> TodayRevenue(int userId)
    {
        return new Success<decimal>(
            await revenueReportsRepository.TodayRevenue(userId)
        );
    }

    public async Task<Result<decimal, ErrorResponseDto>> FromYearToYearRevenue(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<decimal, ErrorResponseDto>> FromMonthToMonthRevenue(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<decimal, ErrorResponseDto>> FromDayToDayRevenue(int userId)
    {
        throw new NotImplementedException();
    }
}