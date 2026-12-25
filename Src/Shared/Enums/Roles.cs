using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum Roles
{
    [Display("Owner")] Owner,
    [Display("Employee")] Employee,
    [Display("Member")] Member
}