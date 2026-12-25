using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum MembershipTypes
{
    [Display("Body Building + 10 Mins Cardio")]
    BodyBuilding10MinsCardio = 1,
    [Display("Unlimited Cardio Time")] UnlimitedCardioTime,

    [Display("Bodybuild + Unlimited Cardio")]
    BodybuildUnlimitedCardio
}