using gymus_server.GymusApp.Auth.Dtos.Requests;
using gymus_server.GymusApp.Auth.Dtos.Responses;
using gymus_server.GymusApp.Auth.Models;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Enums;
using gymus_server.Shared.Security;
using Microsoft.OpenApi;
using static BCrypt.Net.BCrypt;

namespace gymus_server.GymusApp.Auth;

public class AuthService(
    UserRepository userRepository,
    JwtHelpers jwtHelpers,
    RefreshTokenRepository refreshTokenRepository,
    ILogger<AuthService> logger,
    IHttpContextAccessor httpContext
) : IAuthService
{
    public async Task<Result<AuthResponseDto, ErrorResponseDto>> Login(
        LoginRequestDto loginRequestDto
    )
    {
        var user =
            await userRepository.FindByUsername(loginRequestDto.Username);

        if (user == null)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto(nameof(ErrorMessages.InvalidCredentials))
            );

        // verify password
        if (!Verify(loginRequestDto.Password, user.Password))
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto(nameof(ErrorMessages.InvalidCredentials))
            );

        var claims = jwtHelpers.GenerateClaims(user);

        /***
         * generate refresh token & access token in each login
         */
        var accessToken = jwtHelpers.GenerateAccessToken(claims);
        var refreshToken = Guid.NewGuid()
            .ToString();

        /***
         * extract expiration time
         */
        var expiresAt = jwtHelpers.ExtractExpiration(accessToken);

        /***
         * save refresh token in the database
         */
        if (await refreshTokenRepository.SaveRefreshToken(refreshToken, user.Id)
            == null)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("saving refresh token failed")
            );


        return new Success<AuthResponseDto>(
            new AuthResponseDto(
                accessToken,
                refreshToken,
                user.Username,
                user.Role,
                expiresAt
            )
        );
    }

    public async Task<Result<string, ErrorResponseDto>> Logout(
        LogoutRequestDto logoutRequestDto
    )
    {
        var user = await userRepository.FindByUsername(logoutRequestDto.Username);
        if (user == null)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto(ErrorMessages.LogoutSucceed.GetDisplayName())
            );

        var refreshToken = await refreshTokenRepository.FindByRefreshToken(
            logoutRequestDto.RefreshToken,
            user.Id
        );

        if (refreshToken == null
            || await refreshTokenRepository.RevokeRefreshToken(
                refreshToken.Token,
                user.Id
            )
            <= 0)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto(ErrorMessages.LogoutSucceed.GetDisplayName())
            );

        return new Success<string>(ErrorMessages.LogoutSucceed.GetDisplayName());
    }

    public async Task<Result<AuthResponseDto, ErrorResponseDto>> Register(
        RegisterRequestDto dto
    )
    {
        // hash the password
        var hashedPassword = HashPassword(dto.Password);

        // register the user in db
        var (user, refreshToken) = await userRepository.Create(
            new CreateUserEntity
            {
                Username = dto.Username,
                Password = hashedPassword
            }
        );
        if (user == null || refreshToken == null)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("registration failed")
            );
        var claims = jwtHelpers.GenerateClaims(user);
        var accessToken = jwtHelpers.GenerateAccessToken(claims);
        var expiresAt = jwtHelpers.ExtractExpiration(accessToken);

        return new Success<AuthResponseDto>(
            new AuthResponseDto(
                accessToken,
                refreshToken,
                user.Username,
                user.Role,
                expiresAt
            )
        );
    }

    public async Task<Result<RefreshTokenResponseDto, ErrorResponseDto>>
        RefreshToken(
            RefreshTokenRequestDto refreshTokenRequestDto
        )
    {
        var user =
            await userRepository.FindByUsername(
                refreshTokenRequestDto.Username
            );
        if (user == null)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("user not found")
            );

        var token = await refreshTokenRepository.FindByRefreshToken(
            refreshTokenRequestDto.RefreshToken,
            user.Id
        );

        if (token == null)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("refresh token not found")
            );

        if (token.RevokedAt != null || token.ExpiresAt < DateTime.Now)
            return new Error<ErrorResponseDto>(
                new ErrorResponseDto("Invalid refresh token")
            );

        var claims = jwtHelpers.GenerateClaims(user);

        /***
         * generate new tokens
         */
        var accessToken = jwtHelpers.GenerateAccessToken(claims);

        return new Success<RefreshTokenResponseDto>(
            new RefreshTokenResponseDto(
                accessToken,
                token.Token
            )
        );
    }
}