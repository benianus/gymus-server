using gymus_server.GymusApp.Auth.Models;
using gymus_server.Src.Shared.Database.Data;
using gymus_server.Src.Shared.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace gymus_server.GymusApp.Auth;

public class UserRepository(NpgsqlDataSource pgDb, GymusDbContext db)
{
    public async Task<UserEntity?> FindByUsername(string username)
    {
        try
        {
            return await db.Users
                .Where(user => user.Username == username)
                .Select(user => new UserEntity
                    {
                        Id = user.Id,
                        Username = user.Username,
                        Password = user.Password,
                        Role = user.Role,
                        CreatedAt = user.CreatedAt,
                        UpdatedAt = user.UpdatedAt
                    }
                )
                .FirstOrDefaultAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<(UserEntity?, string?)> Create(CreateUserEntity entity)
    {
        var transaction = await db.Database.BeginTransactionAsync();
        /*
         * insert new user
         */
        try
        {
            var user = new User
            {
                Username = entity.Username,
                Password = entity.Password
            };
            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();

            /*
             * save new refresh token for first register
             */
            var refreshToken = new RefreshToken
            {
                Token = Guid.NewGuid().ToString(),
                UserId = user.Id,
                ExpiresAt = DateTime.Now.AddDays(7),
                RevokedAt = null
            };
            await db.RefreshTokens.AddAsync(refreshToken);
            await db.SaveChangesAsync();

            await transaction.CommitAsync();

            return (
                new UserEntity
                {
                    Id = user.Id,
                    Username = user.Username,
                    Password = user.Password,
                    Role = user.Role,
                    CreatedAt = user.CreatedAt,
                    UpdatedAt = user.UpdatedAt
                },
                refreshToken.Token
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            await transaction.RollbackAsync();
            throw;
        }
    }
}