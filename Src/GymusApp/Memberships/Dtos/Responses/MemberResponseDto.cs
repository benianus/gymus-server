namespace gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

using System.Text.Json.Serialization;

public record MemberResponseDto(
    int Id,
    [property: JsonPropertyName("first_name")]
    string FirstName,
    [property: JsonPropertyName("last_name")]
    string LastName,
    string Email,
    [property: JsonPropertyName("phone_number")]
    string PhoneNumber,
    string Address,
    DateOnly Birthdate,
    [property: JsonPropertyName("personal_photo")]
    string PersonalPhoto,
    [property: JsonPropertyName("end_date")]
    DateOnly EndDate,
    [property: JsonPropertyName("created_at")]
    DateTime CreatedAt,
    [property: JsonPropertyName("updated_at")]
    DateTime UpdatedAt
)
{
    [property: JsonPropertyName("active")]
    public bool IsActive => EndDate > DateOnly.FromDateTime(DateTime.Today);
}
