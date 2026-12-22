using Microsoft.AspNetCore.Mvc;

namespace gymus_server.GymusApp.Memberships.Dtos.Requests;

public record RegisterMemberRequestDto
{
    public string Address { get; init; }

    [FromForm(Name = "birth_certificate")] public IFormFile BirthCertificate { get; init; }

    public DateTime Birthdate { get; init; }
    public string Email { get; init; }
    [FromForm(Name = "first_name")] public string FirstName { get; init; }
    [FromForm(Name = "last_name")] public string LastName { get; init; }

    [FromForm(Name = "medical_certificate")]
    public IFormFile MedicalCertificate { get; init; }

    [FromForm(Name = "membership_type")] public string MembershipType { get; init; }

    [FromForm(Name = "parental_authorization")]
    public IFormFile? ParentalAuthorization { get; init; }

    [FromForm(Name = "personal_photo")] public IFormFile PersonalPhoto { get; init; }
    [FromForm(Name = "phone_number")] public string PhoneNumber { get; init; }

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