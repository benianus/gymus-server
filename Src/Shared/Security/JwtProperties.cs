using System.Text;
using Microsoft.IdentityModel.Tokens;
using static System.Convert;

namespace gymus_server.Shared.Security;

public class JwtProperties(IConfiguration configuration)
{
    public SecurityKey Key => new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(
            configuration.GetSection("Jwt:SecretKey").Value
            ?? throw new Exception("Secret not found")
        )
    );

    public string Issuer => configuration.GetSection("Jwt:Issuer").Value
                            ?? throw new Exception("Issuer not found");

    public string Audience => configuration.GetSection("Jwt:Audience").Value
                              ?? throw new Exception("Audience not found");

    public DateTime AccessTokenExpiration =>
        DateTime.Now.AddMinutes(
            ToDouble(configuration.GetSection("Jwt:AccessTokenExpiration").Value)
        );

    public DateTime RefreshTokenExpiration =>
        DateTime.Now.AddDays(
            ToDouble(configuration.GetSection("Jwt:RefreshTokenExpiration").Value)
        );
}