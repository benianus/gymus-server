using Newtonsoft.Json;

namespace gymus_server.GymusApp.Sessions.Dtos.Requests;

public record SessionRegisterRequestDto(
    [JsonProperty("full_name")] string FullName,
    [JsonProperty("session_type_name")] string SessionTypeName
);