namespace gymus_server.GymusApp.Memberships.Models;

public record MemberEntity(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Address,
    DateOnly Birthdate,
    DateOnly EndDate,
    string PersonalPhoto,
    int CreatedBy,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    long TotalItems
);