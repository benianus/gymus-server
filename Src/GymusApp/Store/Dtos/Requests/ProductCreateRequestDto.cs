using Microsoft.AspNetCore.Mvc;

namespace gymus_server.GymusApp.Store.Dtos.Requests;

public record ProductCreateRequestDto
{
    public decimal Price { get; init; }

    [property: FromForm(Name = "product_name")]
    public string ProductName { get; init; }

    public int Quantity { get; init; }

    [property: FromForm(Name = "product_description")]
    public string ProductDescription { get; init; }

    [property: FromForm(Name = "product_image")]
    public IFormFile ProductImage { get; set; }
}