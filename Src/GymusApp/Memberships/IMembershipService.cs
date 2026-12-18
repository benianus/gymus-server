using gymus_server.GymusApp.Memberships.Dtos.Requests;
using gymus_server.Shared.Dtos;
using gymus_server.Src.GymusApp.Memberships.Dtos.Responses;

namespace gymus_server.Src.GymusApp.Memberships;

public interface IMembershipService
{
    Task<Result<PagedResponse<List<MemberResponseDto>>, ErrorResponseDto>> GetAllMembers(
        int page,
        int limit,
        int userId
    );

    Task<Result<MemberCardResponseDto, ErrorResponseDto>> GetMemberCard(int memberId, int userId);

    Task<Result<HashSet<RecentMemberChecksInDto>, ErrorResponseDto>> GetRecentChecksInMembers(
        int activeUserId
    );

    Task<Result<string, ErrorResponseDto>> RegisterMembership(
        RegisterMemberRequestDto dto,
        int userId
    );

    Task<Result<string, ErrorResponseDto>> RecordAttendance(int memberId, int userId);
    Task<Result<string, ErrorResponseDto>> RenewMembership(int memberId, int userId);

    Task<Result<string, ErrorResponseDto>> UpdateMember(
        int memberId,
        int userId,
        UpdateMemberRequestDto dto
    );

    Task<Result<string, ErrorResponseDto>> DeleteMember(int memberId, int userId);
}