using FluentValidation;
using gymus_server.GymusApp.Auth.Dtos.Requests;

namespace gymus_server.Shared.Validations.AuthValidations;

public class RefreshTokenValidation : AbstractValidator<RefreshTokenRequestDto>
{
    public RefreshTokenValidation()
    {
        RuleFor(r => r.RefreshToken)
            .NotEmpty()
            .WithMessage("Refresh token cannot be empty")
            .NotNull()
            .WithMessage("Refresh token cannot be null");

        RuleFor(r => r.Username)
            .NotEmpty()
            .WithMessage("Username cannot be empty")
            .NotNull()
            .WithMessage("Username cannot be null");
        ;
    }
}