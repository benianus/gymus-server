using gymus_server.GymusApp.Auth.Dtos.Requests;
using gymus_server.GymusApp.Auth.Dtos.Responses;
using gymus_server.Shared.Dtos;

namespace gymus_server.GymusApp.Auth;

public interface IAuthService
{
    Task<Result<AuthResponseDto, ErrorResponseDto>> Login(
        LoginRequestDto loginRequestDto
    );

    Task<Result<AuthResponseDto, ErrorResponseDto>> Register(
        RegisterRequestDto dto
    );

    Task<Result<RefreshTokenResponseDto, ErrorResponseDto>> RefreshToken(
        RefreshTokenRequestDto refreshTokenRequestDto
    );

    Task<Result<string, ErrorResponseDto>> Logout(
        LogoutRequestDto logoutRequestDto
    );
}