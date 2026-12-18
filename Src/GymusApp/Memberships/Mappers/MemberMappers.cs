using gymus_server.GymusApp.Memberships.Models;
using gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

namespace gymus_server.GymusApp.Memberships;

public static class MemberMappers
{
    public static MemberResponseDto ToDto(this MemberEntity memberEntity)
    {
        return new MemberResponseDto(
            memberEntity.Id,
            memberEntity.FirstName,
            memberEntity.LastName,
            memberEntity.Email,
            memberEntity.PhoneNumber,
            memberEntity.Address,
            memberEntity.Birthdate,
            memberEntity.PersonalPhoto,
            memberEntity.EndDate,
            memberEntity.CreatedAt,
            memberEntity.UpdatedAt
        );
    }
}