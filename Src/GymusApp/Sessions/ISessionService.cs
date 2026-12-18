using gymus_server.GymusApp.Sessions.Dtos.Requests;
using gymus_server.GymusApp.Sessions.Dtos.Responses;
using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Sessions;

public interface ISessionService
{
    Task<Result<PagedResponse<List<SessionResponseDto>>, ErrorResponseDto>> ViewSessions(
        int page,
        int pageSize,
        int userId
    );

    Task<Result<string, ErrorResponseDto>> RegisterSession(SessionRegisterRequestDto session, int userId);
}