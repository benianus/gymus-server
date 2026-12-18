using Dapper;
using Npgsql;

namespace gymus_server.GymusApp.Auth.Models;

public class RefreshTokenRepository(NpgsqlDataSource db)
{
    public async Task<string?> SaveRefreshToken(string refreshToken, int userId)
    {
        const string query = """
                             insert into refresh_tokens (token, created_at, updated_at, user_id,
                                                         revoked_at, expires_at)
                             values (@token, @createdAt, @updatedAt, @userId,null, @expiresAt)
                             returning token;
                             """;

        await using var connection = await db.OpenConnectionAsync();
        return await connection.ExecuteScalarAsync<string>(
            query,
            new
            {
                token = refreshToken, createdAt = DateTime.Now,
                updatedAt = DateTime.Now, userId,
                expiresAt = DateTime.Now.AddDays(7)
            }
        );
    }

    public async Task<int> UpdateRefreshToken(
        int userId,
        string? token
    )
    {
        const string query = """
                             update refresh_tokens set token = @token,
                                                       revoked_at = @revokedAt,
                                                       expires_at = @expiresAt
                                                   where user_id = @userId;
                             """;

        await using var connection = await db.OpenConnectionAsync();
        return await connection.ExecuteAsync(
            query,
            new
            {
                token, revokedAt = DateTime.Now, expiresAt = DateTime.Now.AddDays(7), userId
            }
        );
    }

    public async Task<RefreshTokenEntity?> FindByRefreshToken(string token, int userId)
    {
        const string query = """
                             select * from refresh_tokens 
                             where user_id = @userId and token = @token;
                             """;

        await using var connection = await db.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        return await connection.QuerySingleOrDefaultAsync<RefreshTokenEntity>(
            query,
            new { token, userId }
        );
    }

    public async Task<int> RevokeRefreshToken(string token, int userId)
    {
        const string query = """
                             update refresh_tokens set revoked_at = @revokedAt
                             where token = @token and user_id = @userId;
                             """;

        await using var connection = await db.OpenConnectionAsync();
        return await connection.ExecuteAsync(
            query,
            new { revokedAt = DateTime.Now, token, userId }
        );
    }
}