using gymus_server.GymusApp.Memberships.Models;
using gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

namespace gymus_server.GymusApp.Memberships;

public static class MemberMappers
{
    public static MemberResponseDto ToDto(this Member member) => new(
        member.Id,
        member.FirstName,
        member.LastName,
        member.Email,
        member.PhoneNumber,
        member.Address,
        member.Birthdate,
        member.PersonalPhoto,
        member.EndDate,
        member.CreatedAt,
        member.UpdatedAt
    );
}
