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

    public async Task<Result<int, ErrorResponseDto>> TotalSessionsSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalSessions(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlySessionsSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlySessions(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> TotalMembershipsSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlyMembershipsSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlyMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> TotalActiveMembershipsSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.TotalActiveMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> MonthlyActiveMembershipsSales(int userId)
    {
        return new Success<int>(
            await salesReportsRepository.MonthlyActiveMemberships(userId)
        );
    }

    public async Task<Result<int, ErrorResponseDto>> FromYearToYearSales(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<int, ErrorResponseDto>> FromMonthToMonthSales(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<Result<int, ErrorResponseDto>> FromDayToDaySales(int userId)
    {
        throw new NotImplementedException();
    }
}