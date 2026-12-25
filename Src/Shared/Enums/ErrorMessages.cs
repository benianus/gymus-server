using Microsoft.OpenApi;

namespace gymus_server.Shared.Enums;

public enum ErrorMessages
{
    [Display("Invalid Credentials")] InvalidCredentials,
    [Display("Unknown Error")] UnknownError,
    [Display("Logout Succeed")] LogoutSucceed
}