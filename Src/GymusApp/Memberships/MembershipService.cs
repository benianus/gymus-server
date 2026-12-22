using gymus_server.GymusApp.Memberships.Dtos.Requests;
using gymus_server.GymusApp.Memberships.Mappers;
using gymus_server.GymusApp.Memberships.Models;
using gymus_server.GymusApp.Memberships.Repositories;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
using gymus_server.Src.GymusApp.Memberships;
using gymus_server.Src.GymusApp.Memberships.Dtos.Responses;
using static gymus_server.Shared.Utlis.Helpers;

namespace gymus_server.GymusApp.Memberships;

public class MembershipService(
    MembershipRepository membershipRepository,
    IHttpContextAccessor httpContextAccessor,
    ILogger<MembershipService> logger
) : IMembershipService
{
    public async Task<Result<PagedResponse<List<MemberResponseDto>>, ErrorResponseDto>>
        GetAllMembers(
            int page,
            int limit,
            int userId
        )
    {
        var offset = (page - 1) * limit;
        var members =
            await membershipRepository.GetAllMembers(limit, offset, userId);

        var memberDto = members.Select(m => m.ToDto())
            .ToList();
        var totalItems = members.FirstOrDefault()
                             ?.TotalItems
                         ?? 0;
        var pagedResponse = ToPagedResponse(
            page,
            limit,
            totalItems,
            memberDto
        );

        return new Success<PagedResponse<List<MemberResponseDto>>>(
            pagedResponse
        );
    }

    public async Task<Result<MemberCardResponseDto, ErrorResponseDto>> GetMemberCard(
        int memberId,
        int userId
    )
    {
        var memberCard =
            await membershipRepository.GetMemberCard(memberId, userId);

        return memberCard == null
            ? new Error<ErrorResponseDto>(new ErrorResponseDto("memberCard not found"))
            : new Success<MemberCardResponseDto>(memberCard);
    }

    public async Task<Result<HashSet<RecentMemberChecksInDto>, ErrorResponseDto>>
        GetRecentChecksInMembers(
            int activeUserId
        )
    {
        var members =
            await membershipRepository.GetRecentMemberChecks(activeUserId);
        return new Success<HashSet<RecentMemberChecksInDto>>(members);
    }

    public async Task<Result<string, ErrorResponseDto>> RecordAttendance(
        int memberId,
        int userId
    )
    {
        var memberCheckDate = await membershipRepository.GetMemberCheckDate(memberId, userId);
        if (memberCheckDate == DateOnly.FromDateTime(DateTime.Now))
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("member already checked in!")
            );

        return await membershipRepository.RecordAttendance(memberId, userId)
               <= 0
            ? new Error<ErrorResponseDto>(
                new ErrorResponseDto(
                    "member failed to record attendance, or member already checked in today"
                )
            )
            : new Success<string>("member successfully checked in today");
    }

    public async Task<Result<string, ErrorResponseDto>> UpdateMember(
        int memberId,
        int userId,
        UpdateMemberRequestDto dto
    )
    {
        var oldFilesNames =
            await membershipRepository.GetMemberDocuments(memberId, userId);
        if (oldFilesNames == null)
            return new Error<ErrorResponseDto>(new ErrorResponseDto("member documents not found"));

        var newFilesNames = await UpdateFiles(dto, oldFilesNames);

        if (await membershipRepository.UpdateMember(
                memberId,
                userId,
                dto.ToEntity(newFilesNames!)
            )
            <= 0)
        {
            DeleteMemberDocumentFiles(
                new MemberDocumentEntity
                {
                    MedicalCertificate = newFilesNames[FilesNames.MedicalCertificate],
                    BirthCertificate = newFilesNames[FilesNames.BirthCertificate],
                    PersonalPhoto = newFilesNames[FilesNames.PersonalPhoto],
                    ParentalAuthorization = newFilesNames[FilesNames.ParentalAuthorization]
                }
            );
            return new Error<ErrorResponseDto>(new ErrorResponseDto("member failed to update"));
        }

        DeleteMemberDocumentFiles(oldFilesNames);
        return new Success<string>("member successfully updated");
    }

    public async Task<Result<string, ErrorResponseDto>> DeleteMember(
        int memberId,
        int userId
    )
    {
        var documents = await membershipRepository.GetMemberDocuments(memberId, userId);
        if (documents == null)
            return new Error<ErrorResponseDto>(new ErrorResponseDto("member documents not found"));

        /*
         * delete member with files metadata
         */
        if (await membershipRepository.DeleteMember(memberId, userId) <= 0)
            return new Error<ErrorResponseDto>(new ErrorResponseDto("member failed to delete"));

        /*
         * delete files from disk if deleting metadata from database succeed
         */
        DeleteMemberDocumentFiles(documents);
        return new Success<string>("member successfully deleted");
    }

    public async Task<Result<string, ErrorResponseDto>> RegisterMembership(
        RegisterMemberRequestDto dto,
        int userId
    )
    {
        if (dto is { Age: < 18, ParentalAuthorization: null })
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto(
                    "miss of parental authorization or you're less than 18 years old"
                )
            );

        var files = await UploadFiles(dto);

        if (await membershipRepository.RegisterMember(
                dto.ToEntity(files!),
                userId
            )
            <= 0)
        {
            DeleteMemberDocumentFiles(
                new MemberDocumentEntity
                {
                    MedicalCertificate = files[FilesNames.MedicalCertificate],
                    BirthCertificate = files[FilesNames.BirthCertificate],
                    PersonalPhoto = files[FilesNames.PersonalPhoto],
                    ParentalAuthorization = files[FilesNames.ParentalAuthorization]
                }
            );
            return new Error<ErrorResponseDto>(new ErrorResponseDto("member failed to register"));
        }

        return new Success<string>("member successfully registered");
    }

    public async Task<Result<string, ErrorResponseDto>> RenewMembership(
        int memberId,
        int userId
    )
    {
        var membershipEndDate = await membershipRepository.GetMembershipEndDate(memberId, userId);
        if (membershipEndDate > DateOnly.FromDateTime(DateTime.Now))
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("membership is already active")
            );

        return await membershipRepository.RenewMembership(memberId, userId) <= 0
            ? new Error<ErrorResponseDto>(
                new ErrorResponseDto(
                    "membership failed to renew or Subscription is not over yet"
                )
            )
            : new Success<string>("member successfully renewed");
    }


    private static async Task<Dictionary<FilesNames, string?>> UpdateFiles(
        UpdateMemberRequestDto dto,
        MemberDocumentEntity oldFilesNames
    )
    {
        return new Dictionary<FilesNames, string?>
        {
            {
                FilesNames.MedicalCertificate,
                await UploadFile(
                    dto.MedicalCertificate,
                    oldFilesNames.MedicalCertificate
                )
                ?? throw new Exception("medical certificate required")
            },
            {
                FilesNames.BirthCertificate,
                await UploadFile(
                    dto.BirthCertificate,
                    oldFilesNames.BirthCertificate
                )
                ?? throw new Exception("birth certificate required")
            },
            {
                FilesNames.PersonalPhoto,
                await UploadFile(dto.PersonalPhoto, oldFilesNames.PersonalPhoto)
                ?? throw new Exception("personal photo required")
            },
            {
                FilesNames.ParentalAuthorization,
                await UploadFile(
                    dto.ParentalAuthorization,
                    oldFilesNames.ParentalAuthorization ?? string.Empty
                )
            }
        };
    }
}