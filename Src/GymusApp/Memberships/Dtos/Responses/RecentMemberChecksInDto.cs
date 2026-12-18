namespace gymus_server.Src.GymusApp.Memberships.Dtos.Responses;


using System.Text.Json.Serialization;

public record RecentMemberChecksInDto(
    int Id,

    [property: JsonPropertyName("first_name")]
    string FirstName,

    [property: JsonPropertyName("last_name")]
    string LastName,

    [property: JsonPropertyName("personal_photo")]
    string PersonalPhoto,

    [property: JsonPropertyName("membership_type")]
    string MembershipType,

    bool Status,

    [property: JsonPropertyName("checked_in_at")]
    DateTime CheckedInAt
);
