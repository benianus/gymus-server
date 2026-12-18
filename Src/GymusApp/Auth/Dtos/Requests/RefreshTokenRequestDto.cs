using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Auth.Dtos.Requests;

public record RefreshTokenRequestDto(
    string Username,
    [property: JsonPropertyName("refresh_token")]
    string RefreshToken
);