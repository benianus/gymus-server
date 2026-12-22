using System.Text.Json.Serialization;

namespace gymus_server.Shared.Dtos;

public record PagedResponse<T>(
    T Content,
    [property: JsonPropertyName("page_size")]
    int PageSize,
    [property: JsonPropertyName("total_items")]
    long TotalItems,
    [property: JsonPropertyName("total_pages")]
    int TotalPages,
    [property: JsonPropertyName("has_next")]
    bool HasNext,
    [property: JsonPropertyName("has_previous")]
    bool HasPrevious
);