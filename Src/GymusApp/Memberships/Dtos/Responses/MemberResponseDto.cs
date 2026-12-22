using Newtonsoft.Json;

namespace gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

public record MemberResponseDto(
    int Id,
    [JsonProperty("first_name")] string FirstName,
    [JsonProperty("last_name")] string LastName,
    string Email,
    [JsonProperty("phone_number")] string PhoneNumber,
    string Address,
    DateOnly Birthdate,
    [JsonProperty("personal_photo")] string PersonalPhoto,
    [JsonProperty("end_date")] DateOnly EndDate,
    [JsonProperty("created_at")] DateTime CreatedAt,
    [JsonProperty("updated_at")] DateTime UpdatedAt
)
{
    [JsonProperty("active")]
    public bool IsActive => EndDate > DateOnly.FromDateTime(DateTime.Today);
}