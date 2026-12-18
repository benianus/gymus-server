using gymus_server.GymusApp.Sessions.Dtos.Requests;
using gymus_server.GymusApp.Sessions.Dtos.Responses;
using gymus_server.GymusApp.Sessions.Repositories;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Utlis;

namespace gymus_server.GymusApp.Sessions;

public class SessionService(SessionRepository sessionRepository)
    : ISessionService
{
    public async Task<Result<PagedResponse<List<SessionResponseDto>>, ErrorResponseDto>>
        ViewSessions(
            int page,
            int pageSize,
            int userId
        )
    {
        var sessions =
            await sessionRepository.ViewSessions(page, pageSize, userId);
        var sessionsDto = sessions.Select(s => s.ToDto())
            .ToList();
        var totalItems = sessions.FirstOrDefault()
                             ?.TotalItems
                         ?? 0;
        var pagedResponse = Helpers.ToPagedResponse(
            page,
            pageSize,
            totalItems,
            sessionsDto
        );
        return new Success<PagedResponse<List<SessionResponseDto>>>(
            pagedResponse
        );
    }

    public async Task<Result<string, ErrorResponseDto>> RegisterSession(
        SessionRegisterRequestDto session,
        int userId
    )
    {
        return await sessionRepository.RegisterSession(session, userId) <= 0
            ? new Error<ErrorResponseDto>(new ErrorResponseDto("Session Registration Failed"))
            : new Success<string>("Session Registered");
    }
}