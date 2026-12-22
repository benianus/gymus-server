using Dapper;
using gymus_server.GymusApp.Store.Dtos.Requests;
using gymus_server.GymusApp.Store.Dtos.Responses;
using gymus_server.GymusApp.Store.Models;
using gymus_server.Src.Shared.Database.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using static gymus_server.Shared.Utlis.Helpers;

namespace gymus_server.GymusApp.Store;

public class StoreRepository(NpgsqlDataSource pgDb, GymusDbContext db)
{
    public async Task<List<ProductEntity>> ViewProducts(
        int page,
        int pageSize,
        int userId
    )
    {
        const string query = """
                             select
                                 id,
                                 product_name,
                                 product_description,
                                 product_image,
                                 quantity,
                                 price,
                                 added_by,
                                 created_at,
                                 updated_at,
                                 count(products.id) over () as total_items
                             from products
                             where added_by = @userId
                             order by id desc
                             limit @pageSize
                             offset (@page - 1) * @pageSize;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return
            [
                .. await connection.QueryAsync<ProductEntity>(
                    query,
                    new { page, pageSize, userId }
                )
            ];
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<ProductResponseDto?> ViewProduct(
        int productId,
        int userId
    )
    {
        const string query = """
                             select
                                 id,
                                 product_name,
                                 product_image,
                                 product_description,
                                 quantity,
                                 price,
                                 added_by,
                                 created_at,
                                 updated_at
                             from products where id = @productId
                             and added_by = @userId
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection.QuerySingleOrDefaultAsync<ProductResponseDto?>(
                query,
                new { productId, userId }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> AddNewProduct(ProductEntity dto, int userId)
    {
        const string query = """
                                insert into products (product_name, quantity, 
                                                      price, added_by, product_image,
                                                      product_description, 
                                                      created_at, updated_at) 
                                values (@productName, @quantity, @price, @addedBy,
                                        @productImage, @productDescription,
                                        @createdAt, @updatedAt)
                                returning id;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    productName = dto.ProductName,
                    quantity = dto.Quantity,
                    price = dto.Price,
                    addedBy = userId,
                    productImage = dto.ProductImage,
                    productDescription = dto.ProductDescription,
                    createdAt = DateTime.Now,
                    updatedAt = DateTime.Now
                }
            );
        }
        catch (Exception e)
        {
            DeleteFile(dto.ProductImage);
            Console.WriteLine(e.Message);
            throw;
        }
    }

    public async Task<int> RegisterNewSale(
        int productId,
        int userId,
        SaleRegisterRequestDto dto
    )
    {
        const string query = """
                                insert into sales(product_id, quantity, 
                                                  total_price, made_by, 
                                                  created_at, updated_at) 
                                VALUES (@productId, @quantity, @totalPrice,
                                        @madeBy, @createdAt, @updatedAt)
                                returning id;
                             """;
        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection.ExecuteScalarAsync<int>(
                query,
                new
                {
                    productId, quantity = dto.Quantity, totalPrice = dto.TotalPrice,
                    madeBy = userId, createdAt = DateTime.Now,
                    updatedAt = DateTime.Now
                }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> DeleteProduct(int productId, int userId)
    {
        const string query = """
                                delete from products
                                where id = @productId and added_by = @userId;
                             """;

        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection.ExecuteAsync(
                query,
                new { productId, userId }
            );
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<int> UpdateProduct(
        int productId,
        int userId,
        UpdateProductEntity entity
    )
    {
        const string query = """
                             update products
                             set product_name = @name, product_description = @description,
                                 quantity = @quantity, price = @price, 
                                 product_image = @image
                             where id = @productId and added_by = @userId;
                             """;

        await using var connection = await pgDb.OpenConnectionAsync();
        DefaultTypeMap.MatchNamesWithUnderscores = true;
        try
        {
            return await connection.ExecuteAsync(
                query,
                new
                {
                    name = entity.ProductName,
                    description = entity.ProductDescription,
                    quantity = entity.Quantity,
                    price = entity.Price,
                    image = entity.ProductImage,
                    productId,
                    userId,
                    updatedAt = DateTime.Now
                }
            );
        }
        catch (Exception e)
        {
            DeleteFile(entity.ProductImage);
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<string?> GetOldProductImage(int productId, int userId)
    {
        /*
         * get old product image
         */
        var oldProductImage = await db.Products
            .Where(p => p.Id == productId && p.AddedBy == userId)
            .Select(p => p.ProductImage)
            .FirstOrDefaultAsync();
        return oldProductImage;
    }

    public async Task<bool> IsUserOwnProduct(int productId, int userId)
    {
        const string query = """
                             select * from products where id = @productId and added_by = @userId
                             """;

        await using var connection = await pgDb.OpenConnectionAsync();
        return await connection.ExecuteScalarAsync<bool>(
            query,
            new { productId, userId }
        );
    }
}