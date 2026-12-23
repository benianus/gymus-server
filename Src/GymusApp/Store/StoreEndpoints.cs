using FluentValidation;
using gymus_server.GymusApp.Store.Dtos.Requests;
using gymus_server.GymusApp.Store.Dtos.Responses;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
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
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee" }
                )
                .Produces(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError);

            group.MapPost("", AddNewProduct)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner" }
                )
                .Produces(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status409Conflict);

            group.MapPost("{productId}/sales", RegisterNewSale)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner, Employee" }
                )
                .Produces(StatusCodes.Status201Created)
                .Produces(StatusCodes.Status400BadRequest)
                .Produces(StatusCodes.Status500InternalServerError)
                .Produces(StatusCodes.Status409Conflict);

            group.MapDelete("{productId}", DeleteProduct)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner" }
                );

            group.MapPut("{productId}", UpdateProduct)
                .RequireAuthorization(
                    new AuthorizeAttribute { Roles = "Owner" }
                );
        }
    }

    private static async Task<IResult> ViewProducts(
        IStoreService storeService,
        HttpContext httpContext,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 9
    )
    {
        /*
         * get authenticated user
         */
        var activeUserId = GetActiveUserId(httpContext);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );

        /*
         * call service layer
         */
        var result = await storeService.ViewProducts(
            page,
            pageSize,
            activeUserId
        );
        return result switch
        {
            Success<PagedResponse<List<ProductResponseDto>>> success =>
                TypedResults.Ok(success),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    private static async Task<IResult> ViewProduct(
        [FromRoute] int productId,
        IStoreService storeService,
        IAuthorizationService authorizationService,
        HttpContext httpContext
    )
    {
        /*
         * get authenticated user
         */
        var activeUserId = GetActiveUserId(httpContext);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );
        /*
         *
         */
        if (IsIdValid(productId)) Results.BadRequest("Invalid product id");
        /*
         *
         */
        var authorizationResult = await authorizationService.AuthorizeAsync(
            httpContext.User,
            productId,
            nameof(AuthorizationPolicies.StoreOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors = authorizationResult.Failure
                             .FailureReasons
                             .Select(e => e.Message)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);
            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var result = await storeService.ViewProduct(productId, activeUserId);
        return result switch
        {
            Success<ProductResponseDto> success => TypedResults.Ok(success),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    private static async Task<IResult> AddNewProduct(
        HttpRequest request,
        IStoreService storeService,
        IValidator<ProductCreateRequestDto> createProductRequestValidator,
        HttpContext context
    )
    {
        /*
         * get request form data
         */
        var dto = new ProductCreateRequestDto
        {
            Price = Convert.ToDecimal(request.Form["price"]),
            ProductName = request.Form["product_name"],
            Quantity = Convert.ToInt32(request.Form["quantity"]),
            ProductDescription = request.Form["product_description"],
            ProductImage = request.Form.Files["product_image"]
        };
        /*
         * get authenticated user
         */
        var activeUserId = GetActiveUserId(context);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );
        /*
         *
         */
        var validationResult =
            await createProductRequestValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(error => error.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var result = await storeService.AddNewProduct(dto, activeUserId);
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status201Created
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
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
        /*
         * get authenticated user
         */
        var activeUserId = GetActiveUserId(httpContext);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );
        /*
         *
         */
        var authorizationResult = await authorizationService.AuthorizeAsync(
            httpContext.User,
            productId,
            nameof(AuthorizationPolicies.StoreOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors =
                authorizationResult.Failure
                    .FailureReasons
                    .Select(e => e.Message
                    )
                    .ToString()
                ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var validationResult =
            await registerSaleRequestValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(error => error.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var result = await storeService.RegisterNewSale(
            productId,
            activeUserId,
            dto
        );
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status201Created
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    private static async Task<IResult> DeleteProduct(
        [FromRoute] int productId,
        IAuthorizationService authorizationService,
        IStoreService storeService,
        HttpContext httpContext
    )
    {
        /*
         * get authenticated user
         */
        var activeUserId = GetActiveUserId(httpContext);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );
        /*
         *
         */
        var authorizationResult = await authorizationService.AuthorizeAsync(
            httpContext.User,
            productId,
            nameof(AuthorizationPolicies.StoreOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors =
                authorizationResult.Failure
                    .FailureReasons
                    .Select(e => e.Message
                    )
                    .ToString()
                ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var result = await storeService.DeleteProduct(productId, activeUserId);
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status200OK
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }

    private static async Task<IResult> UpdateProduct(
        [FromRoute] int productId,
        HttpRequest request,
        IValidator<ProductUpdateRequestDto> updateProductRequestValidator,
        IStoreService storeService,
        IAuthorizationService authorizationService,
        HttpContext httpContext
    )
    {
        /*
         * get request form data
         */
        var dto = new ProductUpdateRequestDto
        {
            Price = Convert.ToDecimal(request.Form["price"]),
            ProductName = request.Form["product_name"],
            Quantity = Convert.ToInt32(request.Form["quantity"]),
            ProductDescription = request.Form["product_description"],
            ProductImage = request.Form.Files["product_image"]
        };
        /*
         * get authenticated user
         */
        var activeUserId = GetActiveUserId(httpContext);
        if (activeUserId == 0)
            return TypedResults.Json(
                new Error<ErrorResponseDto>(new ErrorResponseDto("Invalid user id")),
                statusCode: StatusCodes.Status401Unauthorized
            );
        /*
         *
         */
        var authorizationResult = await authorizationService.AuthorizeAsync(
            httpContext.User,
            productId,
            nameof(AuthorizationPolicies.StoreOwner)
        );
        if (!authorizationResult.Succeeded)
        {
            var errors =
                authorizationResult.Failure
                    .FailureReasons
                    .Select(e => e.Message
                    )
                    .ToString()
                ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var validationResult =
            await updateProductRequestValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                             .Select(e => e.ErrorMessage)
                             .ToString()
                         ?? nameof(ErrorMessages.UnknownError);

            return TypedResults.BadRequest(
                new Error<ErrorResponseDto>(new ErrorResponseDto(errors))
            );
        }

        /*
         *
         */
        var result = await storeService.UpdateProduct(productId, activeUserId, dto);
        return result switch
        {
            Success<string> success => TypedResults.Json(
                success,
                statusCode: StatusCodes.Status200OK
            ),
            Error<ErrorResponseDto> error => TypedResults.InternalServerError(error)
        };
    }
}