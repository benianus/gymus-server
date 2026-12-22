using Dapper;
using gymus_server.GymusApp.Sessions.Dtos.Requests;
using Npgsql;

namespace gymus_server.GymusApp.Sessions.Repositories;

public class SessionRepository(NpgsqlDataSource db)
{
    public async Task<List<SessionEntity>> ViewSessions(
        int page,
        int pageSize,
        int userId
    )
    {
        const string query = """
                             select
                                 sessions.id ,
                                 sessions.full_name ,
                                 session_types.name as session_type_name ,
                                 sessions.created_at ,
                                 count(sessions.id) over() as total_items
                             from sessions
                             join session_types
                             on sessions.session_type_id = session_types.id
                             where created_by = @createdBy
                             order by sessions.id desc
                             limit @pageSize offset (@page - 1) * @pageSize;
                             """;

        await using var connection = await db.OpenConnectionAsync();

        DefaultTypeMap.MatchNamesWithUnderscores = true;

        try
        {
            return
            [
                .. await connection.QueryAsync<SessionEntity>(
                    query,
                    new { pageSize, page, createdBy = userId }
                )
            ];
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> RegisterSession(SessionRegisterRequestDto session, int userId)
    {
        const string query = """
                                insert into sessions (full_name, session_type_id, created_by) 
                                values (@fullName, 
                                        (select session_types.id
                                         from session_types
                                         where name = @sessionTypeName), 
                                        @createdBy);
                             """;
        await using var connection = await db.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection.ExecuteAsync(
                query,
                new
                {
                    fullName = session.FullName,
                    sessionTypeName = session.SessionTypeName,
                    createdBy = userId
                }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}