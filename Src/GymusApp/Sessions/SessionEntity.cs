namespace gymus_server.GymusApp.Sessions;

public record SessionEntity(
    int Id,
    string FullName,
    string SessionTypeName,
    DateTime CreatedAt,
    long TotalItems
);