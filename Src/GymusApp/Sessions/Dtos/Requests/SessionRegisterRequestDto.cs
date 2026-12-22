using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Sessions.Dtos.Requests;

public record SessionRegisterRequestDto(
    [property: JsonPropertyName("full_name")]
    string FullName,
    [property: JsonPropertyName("session_type_name")]
    string SessionTypeName
);