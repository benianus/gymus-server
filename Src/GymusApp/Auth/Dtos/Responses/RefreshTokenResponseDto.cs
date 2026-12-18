using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Auth.Dtos.Responses;

public record RefreshTokenResponseDto(
    [property: JsonPropertyName("access_token")]
    string AccessToken,
    [property: JsonPropertyName("refresh_token")]
    string RefreshToken
);