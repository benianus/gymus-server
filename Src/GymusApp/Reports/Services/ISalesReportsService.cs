using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Reports;

public interface ISalesReportsService
{
    public Task<Result<int, ErrorResponseDto>> TotalSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlySales(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalStoreSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlyStoreSales(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalSessionsSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlySessionsSales(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalMembershipsSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlyMembershipsSales(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalActiveMembershipsSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlyActiveMembershipsSales(int userId);
    public Task<Result<int, ErrorResponseDto>> FromYearToYearSales(int userId);
    public Task<Result<int, ErrorResponseDto>> FromMonthToMonthSales(int userId);
    public Task<Result<int, ErrorResponseDto>> FromDayToDaySales(int userId);
}