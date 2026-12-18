using System.Text.Json.Serialization;

namespace gymus_server.Shared.Dtos;

public union Result<TD, TE>(Success<TD>, Error<TE>);

public record Success<TD>(TD Data);

public record Error<TE>([property: JsonPropertyName("error")] TE Message);