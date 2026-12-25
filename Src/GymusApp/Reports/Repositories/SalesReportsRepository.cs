using gymus_server.Shared.Utlis;
using Npgsql;

namespace gymus_server.GymusApp.Reports;

public class SalesReportsRepository(NpgsqlDataSource db)
{
    public async Task<int> TotalSales(int userId)
    {
        const string query = """
                                with memberships_total_sales as (select count(m.id) as memberships_result
                                                              from memberships m
                                                              where m.created_by = @userId),
                                  sessions_total_sales as (select count(s.id) as sessions_result
                                                           from sessions s
                                                           where s.created_by = @userId),
                                  store_total_sales as (select count(sa.id) as store_result
                                                        from sales sa
                                                        where sa.made_by = @userId)

                                 select memberships_result + sessions_result + store_result as total_sales
                                 from memberships_total_sales,
                                      sessions_total_sales,
                                      store_total_sales;
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> MonthlySales(int userId)
    {
        const string query = """
                             with memberships_monthly_sales as (select count(m.id) as memberships_result
                                                              from memberships m
                                                              where m.created_by = @userId
                                                                and extract(month from current_date) = extract(month from created_at)),
                                  sessions_monthly_sales as (select count(s.id) as sessions_result
                                                           from sessions s
                                                           where s.created_by = @userId
                                                             and extract(month from current_date) = extract(month from created_at)),
                                  store_monthly_sales as (select count(sa.id) as store_result
                                                        from sales sa
                                                        where sa.made_by = @userId
                                                          and extract(month from current_date) = extract(month from created_at))

                             select memberships_result + sessions_result + store_result as total_sales
                             from memberships_monthly_sales,
                                  sessions_monthly_sales,
                                  store_monthly_sales;
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> TotalStoreSales(int userId)
    {
        const string query = """
                             select count(id) as store_result
                             from sales
                             where made_by = @userId
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> MonthlyStoreSales(int userId)
    {
        const string query = """
                             select count(id) as store_result
                             from sales
                             where made_by = @userId
                               and extract(month from current_date) = extract(month from created_at)
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> TotalSessions(int userId)
    {
        const string query = """
                             select count(id) as sessions_result
                             from sessions
                             where created_by = @userId
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> MonthlySessions(int userId)
    {
        const string query = """
                             select count(id) as sessions_result
                             from sessions
                             where created_by = @userId
                               and extract(month from current_date) = extract(month from created_at)
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> TotalMemberships(int userId)
    {
        const string query = """
                             select count(id) as memberships_result
                             from memberships
                             where created_by = @userId;
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> MonthlyMemberships(int userId)
    {
        const string query = """
                             select count(id) as memberships_result
                             from memberships
                             where created_by = @userId
                               and extract(month from current_date) = extract(month from created_at);
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> TotalActiveMemberships(int userId)
    {
        const string query = """
                             select count(id) as memberships_result
                             from memberships
                             where created_by = @userId
                             and end_date > current_date;
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> MonthlyActiveMemberships(int userId)
    {
        const string query = """
                             select count(id) as memberships_result
                             from memberships
                             where created_by = @userId
                             and end_date > current_date
                               and extract(month from current_date) = extract(month from created_at);
                             """;
        await using var connection = await db.OpenConnectionAsync();
        return await Helpers.ExecuteReport<int>(query, userId, connection);
    }

    public async Task<int> FromYearToYearSales(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<int> FromMonthToMonthSales(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<int> FromDayToDaySales(int userId)
    {
        throw new NotImplementedException();
    }
}