using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Store.Dtos.Responses;

public record ProductResponseDto(
    int Id,
    [property: JsonPropertyName("product_name")]
    string ProductName,
    [property: JsonPropertyName("product_image")]
    string ProductImage,
    [property: JsonPropertyName("product_description")]
    string ProductDescription,
    int Quantity,
    decimal Price,
    [property: JsonPropertyName("added_by")]
    int AddedBy,
    [property: JsonPropertyName("created_at")]
    DateTime CreatedAt,
    [property: JsonPropertyName("updated_at")]
    DateTime UpdatedAt
);