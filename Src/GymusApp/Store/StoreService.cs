using gymus_server.GymusApp.Store.Dtos.Requests;
using gymus_server.GymusApp.Store.Dtos.Responses;
using gymus_server.GymusApp.Store.Mappers;
using gymus_server.Shared.Dtos;
using static gymus_server.Shared.Utlis.Helpers;

namespace gymus_server.GymusApp.Store;

public class StoreService(StoreRepository storeRepository) : IStoreService
{
    public async Task<Result<PagedResponse<List<ProductResponseDto>>, ErrorResponseDto>>
        ViewProducts(
            int page,
            int pageSize,
            int userId
        )
    {
        var products =
            await storeRepository.ViewProducts(page, pageSize, userId);
        var productsDto = products.Select(p => p.ToDto())
            .ToList();
        var totalItems = products.FirstOrDefault()
                             ?.TotalItems
                         ?? 0;
        var pagedResponse = ToPagedResponse(
            page,
            pageSize,
            totalItems,
            productsDto
        );
        return new Success<PagedResponse<List<ProductResponseDto>>>(
            pagedResponse
        );
    }

    public async Task<Result<ProductResponseDto, ErrorResponseDto>> ViewProduct(
        int productId,
        int userId
    )
    {
        var product = await storeRepository.ViewProduct(productId, userId);
        return product == null
            ? new Error<ErrorResponseDto>(new ErrorResponseDto("Product not found"))
            : new Success<ProductResponseDto>(product);
    }

    public async Task<Result<string, ErrorResponseDto>> AddNewProduct(
        ProductCreateRequestDto dto,
        int userId
    )
    {
        var productPhotoFilePath = await UploadFile(dto.ProductImage);
        if (productPhotoFilePath == null)
            return new Error<ErrorResponseDto>(new ErrorResponseDto("product file required"));

        return await storeRepository.AddNewProduct(
                   dto.ToEntity(productPhotoFilePath),
                   userId
               )
               <= 0
            ? new Error<ErrorResponseDto>(new ErrorResponseDto("product not added"))
            : new Success<string>("product added");
    }

    public async Task<Result<string, ErrorResponseDto>> RegisterNewSale(
        int productId,
        int userId,
        SaleRegisterRequestDto dto
    )
    {
        return await storeRepository.RegisterNewSale(productId, userId, dto)
               <= 0
            ? new Error<ErrorResponseDto>(new ErrorResponseDto("sale not added"))
            : new Success<string>("sale added");
    }

    public async Task<Result<string, ErrorResponseDto>> DeleteProduct(
        int productId,
        int userId
    )
    {
        /*
         * get product image file name
         */
        var productImageFileName = await storeRepository.GetOldProductImage(productId, userId);

        /*
         * delete product image from disk
         */
        if (productImageFileName != null) DeleteFile(productImageFileName);

        /*
         * delete product from database
         */
        return await storeRepository.DeleteProduct(productId, userId) <= 0
            ? new Error<ErrorResponseDto>(new ErrorResponseDto("product not deleted"))
            : new Success<string>("product deleted");
    }

    public async Task<Result<string, ErrorResponseDto>> UpdateProduct(
        int productId,
        int userId,
        ProductUpdateRequestDto dto
    )
    {
        var oldProductImageFileName = await storeRepository.GetOldProductImage(productId, userId);
        var newProductImageFileName = await UploadFile(dto.ProductImage);
        if (newProductImageFileName == null)
            return new Error<ErrorResponseDto>(new ErrorResponseDto("product image not updated"));

        var entity = dto.ToEntity(newProductImageFileName);

        /*
         * if operation failed delete new files uploaded
         * without deleting old files
         */
        if (await storeRepository.UpdateProduct(productId, userId, entity) <= 0)
        {
            DeleteFile(newProductImageFileName);
            return new Error<ErrorResponseDto>(new ErrorResponseDto("product not updated"));
        }

        /*
         * delete old files if operation succeed
         */
        DeleteFile(oldProductImageFileName);
        return new Success<string>("product updated");
    }
}