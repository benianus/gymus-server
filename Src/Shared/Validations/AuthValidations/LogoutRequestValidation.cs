using FluentValidation;
using gymus_server.GymusApp.Auth.Dtos.Requests;

namespace gymus_server.Shared.Validations.AuthValidations;

public class LogoutRequestValidation : AbstractValidator<LogoutRequestDto>
{
    public LogoutRequestValidation()
    {
        RuleFor(dto => dto.RefreshToken)
            .NotEmpty()
            .WithMessage("Refresh token is required")
            .NotNull()
            .WithMessage("Refresh token is required");

        RuleFor(dto => dto.Username)
            .NotEmpty()
            .WithMessage("Refresh token is required")
            .NotNull()
            .WithMessage("Refresh token is required");
    }
}