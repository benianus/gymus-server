using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Store.Dtos.Requests;

public record SaleRegisterRequestDto(
    int Quantity,
    [property: JsonPropertyName("total_price")]
    decimal TotalPrice
);