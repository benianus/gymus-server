using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Auth.Dtos.Responses;

public record AuthResponseDto(
    [property: JsonPropertyName("access_token")]
    string AccessToken,
    [property: JsonPropertyName("refresh_token")]
    string RefreshToken,
    string Username,
    string Role,
    [property: JsonPropertyName("expires_in")]
    long ExpiresIn
);