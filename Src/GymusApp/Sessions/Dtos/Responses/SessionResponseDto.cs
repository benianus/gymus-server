using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Sessions.Dtos.Responses;

public record SessionResponseDto(
    int Id,
    [property: JsonPropertyName("full_name")]
    string FullName,
    [property: JsonPropertyName("session_type_name")]
    string SessionTypeName,
    [property: JsonPropertyName("created_at")]
    DateTime CreatedAt
);