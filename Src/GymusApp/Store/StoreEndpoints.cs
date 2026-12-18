using FluentValidation;
using gymus_server.GymusApp.Store.Dtos.Requests;
using gymus_server.GymusApp.Store.Dtos.Responses;
using gymus_server.Shared.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static gymus_server.Shared.Utlis.Helpers;

namespace gymus_server.GymusApp.Store;

public static class StoreEndpoints
{
    extension(IEndpointRouteBuilder endpoints)
    {
        public void MapStoreEndpoints()
        {
            var group = endpoints.MapGroup("api/products")
                .RequireAuthorization();

            group.MapGet("", ViewProducts)
                .AllowAnonymous()
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapGet("{productId}", ViewProduct)
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner, Employee" })
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("", AddNewProduct)
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner" })
                .Produces(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status409Conflict);

            group.MapPost("{productId}/sales", RegisterNewSale)
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner, Employee" })
                .Produces(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status409Conflict);

            group.MapDelete("{productId}", DeleteProduct)
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner" });

            group.MapPut("{productId}", UpdateProduct)
                .RequireAuthorization(new AuthorizeAttribute { Roles = "Owner" });
        }
    }

    private static async Task<IResult> ViewProducts(
        IStoreService storeService,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 9
    )
    {
        var pagedResponse = await storeService.ViewProducts(page, pageSize);
        return Results.Ok(pagedResponse);
    }

    private static async Task<IResult> ViewProduct(
        [FromRoute] int productId,
        IStoreService storeService,
        IAuthorizationService authorizationService,
        HttpContext httpContext
    )
    {
        await authorizationService.AuthorizeAsync(httpContext.User, productId, "StoreOwner");
        if (IsIdValid(productId)) Results.BadRequest("Invalid product id");
        var product = await storeService.ViewProduct(productId);
        return Results.Ok(new ApiResponse<ProductResponseDto>(product));
    }

    private static async Task<IResult> AddNewProduct(
        [FromForm] ProductCreateRequestDto dto,
        IStoreService storeService,
        IValidator<ProductCreateRequestDto> createProductRequestValidator
    )
    {
        await createProductRequestValidator.ValidateAndThrowAsync(dto);
        await storeService.AddNewProduct(dto);
        return Results.StatusCode(StatusCodes.Status201Created);
    }

    private static async Task<IResult> RegisterNewSale(
        [FromRoute] int productId,
        [FromBody] SaleRegisterRequestDto dto,
        IStoreService storeService,
        IValidator<SaleRegisterRequestDto> registerSaleRequestValidator,
        IAuthorizationService authorizationService,
        HttpContext httpContext
    )
    {
        await authorizationService.AuthorizeAsync(httpContext.User, productId, "StoreOwner");
        await registerSaleRequestValidator.ValidateAndThrowAsync(dto);
        await storeService.RegisterNewSale(productId, dto);
        return Results.StatusCode(StatusCodes.Status201Created);
    }

    private static async Task<IResult> DeleteProduct(
        [FromRoute] int productId,
        IAuthorizationService authorizationService,
        HttpContext httpContext
    )
    {
        await authorizationService.AuthorizeAsync(httpContext.User, productId, "StoreOwner");
        return Results.NoContent();
    }

    private static async Task<IResult> UpdateProduct(
        [FromRoute] int productId,
        [FromBody] ProductUpdateRequestDto dto,
        IValidator<ProductUpdateRequestDto> updateProductRequestValidator,
        IStoreService storeService,
        IAuthorizationService authorizationService,
        HttpContext httpContext
    )
    {
        await authorizationService.AuthorizeAsync(httpContext.User, productId, "StoreOwner");
        await updateProductRequestValidator.ValidateAndThrowAsync(dto);
        await storeService.UpdateProduct(productId, dto);
        return Results.NoContent();
    }
}
