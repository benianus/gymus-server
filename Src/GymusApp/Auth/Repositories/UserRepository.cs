using Dapper;
using gymus_server.GymusApp.Auth.Models;
using gymus_server.Shared.Enums;
using gymus_server.Src.Shared.Database.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace gymus_server.GymusApp.Auth;

public class UserRepository(NpgsqlDataSource pgDb)
{
    public async Task<UserEntity?> FindByUsername(string username)
    {
        const string query = """
                             SELECT * FROM users where username = @username
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        return await connection.QuerySingleOrDefaultAsync<UserEntity>(
            query,
            new { username }
        );

        // return await db.Users
        //     .Where(user => user.Username == username)
        //     .Select(user => new UserEntity
        //         {
        //             Id = user.Id,
        //             Username = user.Username,
        //             Password = user.Password,
        //             Role = user.Role,
        //             CreatedAt = user.CreatedAt,
        //             UpdatedAt = user.UpdatedAt
        //         }
        //     )
        //     .FirstOrDefaultAsync();
    }

    public async Task<(UserEntity?, string?)> Create(CreateUserEntity entity)
    {
        const string createUserQuery = """
                                       insert into users (username, password, role, created_at, updated_at)  
                                       values (@username, @password,  @role, @createdAt, @updatedAt)
                                       returning *;
                                       """;
        const string saveRefreshTokenQuery = """
                                             insert into refresh_tokens (token, created_at, updated_at, user_id, revoked_at, expires_at)
                                             values (@token, @createdAt, @updatedAt, @userId, null, @expiresAt)
                                             returning token;
                                             """;

        await using var connection = await pgDb.OpenConnectionAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;

        try
        {
            var creatUserParams = new
            {
                username = entity.Username,
                password = entity.Password,
                role = nameof(Roles.Owner),
                createdAt = DateTime.Now,
                updatedAt = DateTime.Now
            };
            var createdUser = await connection.QuerySingleAsync<UserEntity>(
                createUserQuery,
                creatUserParams,
                transaction
            );

            var createRefreshTokenParams = new
            {
                token = Guid.NewGuid().ToString(),
                createdAt = DateTime.Now,
                updatedAt = DateTime.Now,
                userId = createdUser.Id,
                expiresAt = DateTime.Now.AddDays(7)
            };
            var token = await connection.ExecuteScalarAsync<string>(
                saveRefreshTokenQuery,
                createRefreshTokenParams,
                transaction
            );

            await transaction.CommitAsync();
            return (createdUser, token);
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync();
            Console.WriteLine(e);
            throw;
        }
    }
}