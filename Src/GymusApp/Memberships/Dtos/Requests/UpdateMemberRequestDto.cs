using System.Text.Json.Serialization;

namespace gymus_server.GymusApp.Memberships.Dtos.Requests;

public record MemberUpdateRequestDto(
        string Email,
        [property: JsonPropertyName("phone_number")]
        string PhoneNumber,
        string Address,
        [property: JsonPropertyName("medical_certificate")]
        IFormFile MedicalCertificate,
        [property: JsonPropertyName("birth_certificate")]
        IFormFile BirthCertificate,
        [property: JsonPropertyName("personal_photo")]
        IFormFile PersonalPhoto,
        [property: JsonPropertyName("parental_authorization")]
        IFormFile? ParentalAuthorization,
        [property: JsonPropertyName("membership_type")]
        string MembershipType
);
