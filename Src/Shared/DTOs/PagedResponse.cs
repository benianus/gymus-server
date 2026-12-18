using Newtonsoft.Json;

namespace gymus_server.Shared.Dtos;

public record PagedResponse<T>(
    T Content,
    [property: JsonProperty("page_size")] int PageSize,
    [property: JsonProperty("total_items")]
    long TotalItems,
    [property: JsonProperty("total_pages")]
    int TotalPages,
    [property: JsonProperty("has_next")] bool HasNext,
    [property: JsonProperty("has_previous")]
    bool HasPrevious
);