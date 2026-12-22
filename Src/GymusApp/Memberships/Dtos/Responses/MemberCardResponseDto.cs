using Newtonsoft.Json;

namespace gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

public record MemberCardResponseDto(
    [JsonProperty("member_card_id")] int MemberCardId,
    [JsonProperty("member_id")] int MemberId,
    [JsonProperty("first_name")] string FirstName,
    [JsonProperty("last_name")] string LastName,
    DateOnly Birthdate,
    [JsonProperty("join_date")] DateOnly JoinDate,
    [JsonProperty("start_date")] DateOnly StartDate,
    [JsonProperty("end_date")] DateOnly EndDate,
    [JsonProperty("personal_photo")] string PersonalPhoto,
    [JsonProperty("check_date")] DateOnly? CheckDate,
    [JsonProperty("last_renewal")] DateOnly? LastRenewal
)
{
    [JsonProperty("active")]
    public bool IsActive => EndDate > DateOnly.FromDateTime(DateTime.Today);

    [JsonProperty("checked")]
    public bool IsChecked => CheckDate == DateOnly.FromDateTime(DateTime.Today);
}