using gymus_server.GymusApp.Store.Dtos.Requests;
using gymus_server.GymusApp.Store.Dtos.Responses;
using gymus_server.GymusApp.Store.Models;

namespace gymus_server.GymusApp.Store.Mappers;

public static class ProductMappers
{
    public static ProductEntity ToEntity(
        this ProductCreateRequestDto dto,
        string productImageFilePath
    )
    {
        return new ProductEntity
        {
            ProductName = dto.ProductName,
            ProductDescription = dto.ProductDescription,
            ProductImage = productImageFilePath,
            Quantity = dto.Quantity,
            Price = dto.Price
        };
    }

    public static ProductResponseDto ToDto(this ProductEntity entity)
    {
        return new ProductResponseDto(
            entity.Id,
            entity.ProductName,
            entity.ProductImage,
            entity.ProductDescription,
            entity.Quantity,
            entity.Price,
            entity.AddedBy,
            entity.CreatedAt,
            entity.UpdatedAt
        );
    }

    public static UpdateProductEntity ToEntity(
        this ProductUpdateRequestDto dto,
        string imageFileName
    )
    {
        return new UpdateProductEntity
        {
            ProductName = dto.ProductName,
            Quantity = dto.Quantity,
            Price = dto.Price,
            ProductImage = imageFileName,
            ProductDescription = dto.ProductDescription
        };
    }
}