using gymus_server.GymusApp.Sessions.Dtos.Responses;

namespace gymus_server.GymusApp.Sessions;

public static class SessionMappers
{
    public static SessionResponseDto ToDto(this SessionEntity sessionEntity)
    {
        return new SessionResponseDto(
            sessionEntity.Id,
            sessionEntity.FullName,
            sessionEntity.SessionTypeName,
            sessionEntity.CreatedAt
        );
    }
}