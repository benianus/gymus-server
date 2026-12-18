using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Memberships.Dtos.Requests;

public record RegisterMemberRequestDto(
    [property:JsonPropertyName("first_name")]
    string FirstName,
    [property:JsonPropertyName("first_name")]
    string LastName,
    string Email,
    [property:JsonPropertyName("first_name")]
    string PhoneNumber,
    string Address,
    DateTime Birthdate,
    [property:JsonPropertyName("medical_certificate")]
    IFormFile MedicalCertificate,
    [property:JsonPropertyName("birth_certificate")]
    IFormFile BirthCertificate,
    [property:JsonPropertyName("personal_photo")]
    IFormFile PersonalPhoto,
    [property:JsonPropertyName("parental_authorization")]
    IFormFile? ParentalAuthorization,
    [property:JsonPropertyName("membership_type")]
    string MembershipType
)
{
    public int Age
    {
        get
        {
            var todayDate = DateTime.Now;
            var actualYearTotalDays = DateTime.IsLeapYear(todayDate.Year) ? 366 : 365;
            var ageTotalDays = todayDate.Subtract(Birthdate).Days;
            return ageTotalDays / actualYearTotalDays;
        }
    }
}
