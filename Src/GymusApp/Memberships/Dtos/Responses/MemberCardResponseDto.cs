namespace gymus_server.Src.GymusApp.Memberships.Dtos.Responses;


using System.Text.Json.Serialization;

public record MemberCardResponseDto(
    [property: JsonPropertyName("member_card_id")]
    int MemberCardId,
    [property: JsonPropertyName("member_id")]
    int MemberId,
    [property: JsonPropertyName("first_name")]
    string FirstName,
    [property: JsonPropertyName("last_name")]
    string LastName,
    DateOnly Birthdate,
    [property: JsonPropertyName("join_date")]
    DateOnly JoinDate,
    [property: JsonPropertyName("start_date")]
    DateOnly StartDate,
    [property: JsonPropertyName("end_date")]
    DateOnly EndDate,
    [property: JsonPropertyName("personal_photo")]
    string PersonalPhoto,
    [property: JsonPropertyName("check_date")]
    DateOnly? CheckDate,
    [property: JsonPropertyName("last_renewal")]
    DateOnly? LastRenewal
)
{
    [property: JsonPropertyName("active")]
    public bool IsActive => EndDate > DateOnly.FromDateTime(DateTime.Today);
    [property: JsonPropertyName("checked")]
    public bool IsChecked => CheckDate == DateOnly.FromDateTime(DateTime.Today);
}
