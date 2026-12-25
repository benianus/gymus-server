using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum Claims
{
    [Display("Username")] Username,
    [Display("User Id")] UserId,
    [Display("Role")] Role
}