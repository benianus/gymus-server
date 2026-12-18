using gymus_server.GymusApp.Auth.Dtos.Requests;
using gymus_server.GymusApp.Auth.Dtos.Responses;
using gymus_server.GymusApp.Auth.Models;
using gymus_server.Shared.Dtos;
using gymus_server.Shared.Security;
using static BCrypt.Net.BCrypt;

namespace gymus_server.GymusApp.Auth;

public class UserService(
    UserRepository userRepository,
    JwtHelpers jwtHelpers,
    RefreshTokenRepository refreshTokenRepository,
    ILogger<UserService> logger,
    IHttpContextAccessor httpContext
) : IUserService
{
    public async Task<Result<string, string>> Logout(LogoutRequestDto logoutRequestDto)
    {
        var user = await userRepository.FindByUsername(logoutRequestDto.Username);
        if (user == null) return new Error<string>("logout succeed");

        var refreshToken = await refreshTokenRepository.FindByRefreshToken(
            logoutRequestDto.RefreshToken,
            user.Id
        );

        if (refreshToken == null
            || await refreshTokenRepository.RevokeRefreshToken(refreshToken.Token, user.Id) == 1)
            return new Error<string>("logout succeed");

        return new Success<string>("logout succeed");
    }

    public async Task<Result<AuthResponseDto, string>> Login(LoginRequestDto loginRequestDto)
    {
        var user = await userRepository.FindByUsername(loginRequestDto.Username);

        if (user == null) return new Error<string>("invalid credentials");

        // verify password
        if (!Verify(loginRequestDto.Password, user.Password))
            return new Error<string>("invalid credentials");

        var claims = jwtHelpers.GenerateClaims(user);

        /***
         * generate refresh token & access token in each login
         */
        var accessToken = jwtHelpers.GenerateAccessToken(claims);
        var refreshToken = Guid.NewGuid().ToString();

        /***
         * extract expiration time
         */
        var expiresAt = jwtHelpers.ExtractExpiration(accessToken);

        /***
         * save refresh token in the database
         */
        if (await refreshTokenRepository.SaveRefreshToken(refreshToken, user.Id) == null)
            return new Error<string>("saving refresh token failed");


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

    public async Task<Result<AuthResponseDto, string>> Register(
        RegisterRequestDto registerRequestDto
    )
    {
        // hash the password
        var hashedPassword = HashPassword(registerRequestDto.Password);

        // register the user in db
        var userEntity = registerRequestDto.ToEntity(hashedPassword);
        var (user, refreshToken) = await userRepository.Create(userEntity);
        if (user == null || refreshToken == null) return new Error<string>("registration failed");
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

    public async Task<Result<RefreshTokenResponseDto, string>> RefreshToken(
        RefreshTokenRequestDto refreshTokenRequestDto
    )
    {
        var user = await userRepository.FindByUsername(refreshTokenRequestDto.Username);
        if (user == null) return new Error<string>("user not found");

        var token = await refreshTokenRepository.FindByRefreshToken(
            refreshTokenRequestDto.RefreshToken,
            user.Id
        );

        if (token == null) return new Error<string>("refresh token not found");

        if (token.RevokedAt != null || token.ExpiresAt < DateTime.Now)
            return new Error<string>("Invalid refresh token");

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