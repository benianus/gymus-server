using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Reports;

public interface IRevenueReportsService
{
    public Task<Result<decimal, ErrorResponseDto>> TotalRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> MonthlyRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> TotalStoreRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> MonthlyStoreRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> TotalSessionRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> MonthlySessionRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> TotalMembershipsRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> MonthlyMembershipsRevenue(int userId);

    public Task<Result<decimal, ErrorResponseDto>> TotalActiveMembershipsRevenue(
        int userId
    );

    public Task<Result<decimal, ErrorResponseDto>> MonthlyActiveMembershipsRevenue(
        int userId
    );

    public Task<Result<decimal, ErrorResponseDto>> TodayRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> FromYearToYearRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> FromMonthToMonthRevenue(int userId);
    public Task<Result<decimal, ErrorResponseDto>> FromDayToDayRevenue(int userId);
}