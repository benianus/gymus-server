using gymus_server.GymusApp.Memberships.Dtos.Requests;
using gymus_server.GymusApp.Memberships.Models;
using gymus_server.Shared.Enums;

namespace gymus_server.GymusApp.Memberships.Mappers;

public static class UpdateMemberMapper
{
    public static UpdateMemberEntity ToEntity(
        this UpdateMemberRequestDto dto,
        Dictionary<FilesNames, string> files
    )
    {
        return new UpdateMemberEntity
        {
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            MedicalCertificate = files[FilesNames.MedicalCertificate],
            BirthCertificate = files[FilesNames.BirthCertificate],
            PersonalPhoto = files[FilesNames.PersonalPhoto],
            ParentalAuthorization = files[FilesNames.ParentalAuthorization],
            MembershipType = dto.MembershipType
        };
    }
}