using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Reports;

public interface ISalesReportsService
{
    public Task<Result<int, ErrorResponseDto>> TotalSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlySales(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalStoreSales(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlyStoreSales(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalSessions(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlySessions(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalMemberships(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlyMemberships(int userId);
    public Task<Result<int, ErrorResponseDto>> TotalActiveMemberships(int userId);
    public Task<Result<int, ErrorResponseDto>> MonthlyActiveMemberships(int userId);
}