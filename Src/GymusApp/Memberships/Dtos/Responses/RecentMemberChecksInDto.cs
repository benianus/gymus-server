using Newtonsoft.Json;

namespace gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

public record RecentMemberChecksInDto(
    int Id,
    [JsonProperty("first_name")] string FirstName,
    [JsonProperty("last_name")] string LastName,
    [JsonProperty("personal_photo")] string PersonalPhoto,
    [JsonProperty("membership_type")] string MembershipType,
    bool Status,
    [JsonProperty("checked_in_at")] DateTime CheckedInAt
);