using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum SessionTypes
{
    [Display("Body Building")] BodyBuilding = 1,
    [Display("Cardio")] Cardio,
    [Display("Body Building Cardio")] BodyBuildingCardio
}