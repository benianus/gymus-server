using gymus_server.GymusApp.Memberships.Dtos.Requests;
using gymus_server.GymusApp.Memberships.Models;
using gymus_server.Shared.Enums;

namespace gymus_server.GymusApp.Memberships.Mappers;

public static class RegisterMemberMapper
{
    public static RegisterMemberEntity ToEntity(
        this RegisterMemberRequestDto dto,
        Dictionary<FilesNames, string> files
    )
    {
        return new RegisterMemberEntity
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            Birthdate = dto.Birthdate,
            MedicalCertificate = files[FilesNames.MedicalCertificate],
            BirthCertificate = files[FilesNames.BirthCertificate],
            PersonalPhoto = files[FilesNames.PersonalPhoto],
            ParentalAuthorization = files[FilesNames.ParentalAuthorization],
            MembershipType = dto.MembershipType
        };
    }
}