using Microsoft.AspNetCore.Mvc;

namespace gymus_server.GymusApp.Memberships.Dtos.Requests;

// public record UpdateMemberRequestDto(
//     string Email,
//     [FromForm(Name = "phone_number")]
//     string PhoneNumber,
//     string Address,
//     [FromForm(Name = "medical_certificate")]
//     IFormFile MedicalCertificate,
//     [FromForm(Name = "birth_certificate")]
//     IFormFile BirthCertificate,
//     [FromForm(Name = "personal_photo")]
//     IFormFile PersonalPhoto,
//     [FromForm(Name = "parental_authorization")]
//     IFormFile? ParentalAuthorization,
//     [FromForm(Name = "membership_type")]
//     string MembershipType
// );

public record UpdateMemberRequestDto
{
    public string Address { get; init; }

    [FromForm(Name = "birth_certificate")] public IFormFile BirthCertificate { get; init; }

    public string Email { get; init; }

    [FromForm(Name = "medical_certificate")]
    public IFormFile MedicalCertificate { get; init; }

    [FromForm(Name = "parental_authorization")]
    public IFormFile? ParentalAuthorization { get; init; }

    [FromForm(Name = "personal_photo")] public IFormFile PersonalPhoto { get; init; }

    [FromForm(Name = "phone_number")] public string PhoneNumber { get; init; }

    [FromForm(Name = "membership_type")] public string MembershipType { get; init; }
}