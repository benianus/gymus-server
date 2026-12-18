using gymus_server.GymusApp.Auth.Dtos.Requests;
using gymus_server.GymusApp.Auth.Dtos.Responses;
using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Auth;

public interface IUserService
{
    Task<Result<AuthResponseDto, string>> Login(LoginRequestDto loginRequestDto);
    Task<Result<AuthResponseDto, string>> Register(RegisterRequestDto registerRequestDto);

    Task<Result<RefreshTokenResponseDto, string>> RefreshToken(
        RefreshTokenRequestDto refreshTokenRequestDto);

    Task<Result<string, string>> Logout(LogoutRequestDto logoutRequestDto);
}