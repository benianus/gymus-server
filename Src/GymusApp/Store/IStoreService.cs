using gymus_server.GymusApp.Store.Dtos.Requests;
using gymus_server.GymusApp.Store.Dtos.Responses;
using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Store;

public interface IStoreService
{
    Task<Result<PagedResponse<List<ProductResponseDto>>, ErrorResponseDto>> ViewProducts(
        int page,
        int pageSize,
        int userId
    );

    Task<Result<ProductResponseDto, ErrorResponseDto>> ViewProduct(
        int productId,
        int userId
    );

    Task<Result<string, ErrorResponseDto>> AddNewProduct(ProductCreateRequestDto dto, int userId);

    Task<Result<string, ErrorResponseDto>> RegisterNewSale(
        int productId,
        int userId,
        SaleRegisterRequestDto dto
    );

    Task<Result<string, ErrorResponseDto>> DeleteProduct(int productId, int userId);

    Task<Result<string, ErrorResponseDto>> UpdateProduct(
        int productId,
        int userId,
        ProductUpdateRequestDto dto
    );
}