using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Reports;

public class SalesReportsService(SalesReportsRepository salesReportsRepository)
    : ISalesReportsService
{
    public async Task<Result<int, ErrorResponseDto>> TotalSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalSales(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlySales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlySales(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> TotalStoreSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalStoreSales(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlyStoreSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlyStoreSales(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> TotalSessions(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalSessions(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlySessions(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlySessions(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> TotalMemberships(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlyMemberships(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlyMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> TotalActiveMemberships(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalActiveMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlyActiveMemberships(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlyActiveMemberships(userId)
        );
    }
}