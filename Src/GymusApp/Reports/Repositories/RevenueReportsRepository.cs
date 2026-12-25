using Dapper;
using gymus_server.Shared.Utlis;
using gymus_server.Src.Shared.Database.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace gymus_server.GymusApp.Reports;

public class RevenueReportsRepository(NpgsqlDataSource pgDb, GymusDbContext db)
{
    public async Task<decimal> TotalRevenue(int userId)
    {
        const string query = """
                               with memberships_total_revenue as (select case
                                                                           when sum(mt.price) is null then 0
                                                                           else sum(mt.price) end as total_memberships_price
                                                                from memberships m
                                                                         join membership_types mt on m.membership_type_id = mt.id
                                                                where m.created_by = @userId),
                                  sessions_total_revenue as (select case
                                                                        when sum(st.price) is null then 0
                                                                        else sum(st.price) end as total_sessions_price
                                                             from sessions s
                                                                      join session_types st on s.session_type_id = s.id
                                                             where s.created_by = @userId),
                                  store_total_revenue as (select case
                                                                     when sum(s.total_price) is null then 0
                                                                     else sum(s.total_price) end as total_store_price
                                                          from sales s
                                                          where s.made_by = @userId)

                             select total_memberships_price + total_sessions_price + total_store_price as total_revenue
                             from memberships_total_revenue,
                                  sessions_total_revenue,
                                  store_total_revenue;

                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> MonthlyRevenue(int userId)
    {
        const string query = """
                                with memberships_monthly_revenue as (select COALESCE(sum(mt.price),0) as monthly_memberships_price
                                                                  from memberships m
                                                                           join membership_types mt on m.membership_type_id = mt.id
                                                                  where m.created_by = @userId
                                                                    and extract(month from current_date) = extract(month from m.created_at)),
                                  sessions_monthly_revenue as (select COALESCE(sum(st.price),0) as monthly_sessions_price
                                                               from sessions s
                                                                        join session_types st on s.session_type_id = s.id
                                                               where s.created_by = @userId
                                                                 and extract(month from current_date) = extract(month from s.created_at)),
                                  store_monthly_revenue as (select COALESCE(sum(s.total_price),0) as monthly_store_price
                                                            from sales s
                                                            where s.made_by = @userId
                                                              and extract(month from current_date) = extract(month from s.created_at))

                             select monthly_memberships_price + monthly_sessions_price + monthly_store_price as total_revenue
                             from memberships_monthly_revenue,
                                  sessions_monthly_revenue,
                                  store_monthly_revenue;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        var result = await Helpers.ExecuteReport<decimal>(query, userId, connection);

        return result;
    }

    public async Task<decimal> TotalStoreRevenue(int userId)
    {
        try
        {
            return await db.Sales
                .Where(s => s.MadeBy == userId)
                .SumAsync(s => s.TotalPrice);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<decimal> MonthlyStoreRevenue(int userId)
    {
        try
        {
            return await db.Sales
                .Where(s => s.MadeBy == userId && s.CreatedAt!.Value.Month == DateTime.Now.Month)
                .SumAsync(s => s.TotalPrice);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<decimal> TotalSessionRevenue(int userId)
    {
        const string query = """
                                select COALESCE(sum(st.price),0) as total_sessions_price
                             from sessions s
                                      join session_types st on s.session_type_id = s.id
                             where s.created_by = @userId;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> MonthlySessionRevenue(int userId)
    {
        const string query = """
                                select COALESCE(sum(st.price),0) as monthly_sessions_price
                                from sessions s
                                      join session_types st on s.session_type_id = s.id
                                where s.created_by = @userId
                                and extract(month from current_date) = extract(month from s.created_at);
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> TotalMembershipsRevenue(int userId)
    {
        const string query = """
                                select COALESCE(sum(mt.price),0) as total_memberships_price
                             from memberships m
                                      join membership_types mt on m.membership_type_id = mt.id
                             where m.created_by = @userId;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> MonthlyMembershipsRevenue(int userId)
    {
        const string query = """
                                select COALESCE(sum(mt.price),0) as total_memberships_price
                             from memberships m
                                      join membership_types mt on m.membership_type_id = mt.id
                             where m.created_by = @userId
                             and extract(month from current_date) = extract(month from m.created_at);
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> TotalActiveMembershipsRevenue(int userId)
    {
        const string query = """
                                select COALESCE(sum(mt.price),0)as total_memberships_price
                             from memberships m
                                      join membership_types mt on m.membership_type_id = mt.id
                             where m.created_by = @userId 
                             and current_date < m.created_at;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> MonthlyActiveMembershipsRevenue(int userId)
    {
        const string query = """
                                select COALESCE(sum(mt.price),0) as total_memberships_price
                             from memberships m
                                      join membership_types mt on m.membership_type_id = mt.id
                             where m.created_by = @userId
                             and extract(month from current_date) = extract(month from m.created_at)
                             and current_date < m.created_at;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> TodayRevenue(int userId)
    {
        const string query = """
                             with membership_today_revenue as (select coalesce(sum(mt.price), 0) as today_revenue
                                                               from memberships m
                                                                        join membership_types mt on m.membership_type_id = mt.id
                                                               where current_date = cast(m.created_at as date)
                                                                 and m.member_id = @userId),
                                  sessions_today_revenue as (select coalesce(sum(st.price), 0) as today_revenue
                                                             from sessions s
                                                                      join session_types st on s.session_type_id = s.id
                                                             where current_date = cast(s.created_at as date)
                                                               and s.created_by = @userId),
                                  store_today_revenue as (select coalesce(sum(sa.total_price), 0) as today_revenue
                                                          from sales sa
                                                          where current_date = cast(sa.created_at as date)
                                                            and sa.made_by = @userId)
                             select mtr.today_revenue + str.today_revenue + ptr.today_revenue
                             from membership_today_revenue mtr,
                                  sessions_today_revenue str,
                                  store_today_revenue ptr;
                             """;

        DefaultTypeMap.MatchNamesWithUnderscores = true;
        await using var connection = await pgDb.OpenConnectionAsync();
        return await Helpers.ExecuteReport<decimal>(query, userId, connection);
    }

    public async Task<decimal> FromYearToYearRevenue(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<decimal> FromMonthToMonthRevenue(int userId)
    {
        throw new NotImplementedException();
    }

    public async Task<decimal> FromDayToDayRevenue(int userId)
    {
        throw new NotImplementedException();
    }
}