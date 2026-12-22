using Microsoft.AspNetCore.Mvc;

namespace gymus_server.GymusApp.Memberships.Dtos.Requests;

public record UpdateMemberRequestDto
{
    public string Address { get; init; }

    [property: FromForm(Name = "birth_certificate")]
    public IFormFile BirthCertificate { get; init; }

    public string Email { get; init; }

    [property: FromForm(Name = "medical_certificate")]
    public IFormFile MedicalCertificate { get; init; }

    [property: FromForm(Name = "parental_authorization")]
    public IFormFile? ParentalAuthorization { get; init; }

    [property: FromForm(Name = "personal_photo")]
    public IFormFile PersonalPhoto { get; init; }

    [property: FromForm(Name = "phone_number")]
    public string PhoneNumber { get; init; }

    [property: FromForm(Name = "membership_type")]
    public string MembershipType { get; init; }
}