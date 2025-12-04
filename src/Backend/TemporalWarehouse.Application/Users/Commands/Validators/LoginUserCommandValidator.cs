using FluentValidation;

namespace TemporalWarehouse.Application.Users.Commands.Validators;

public sealed class LoginUserCommandValidator : AbstractValidator<Commands.LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.EmailOrUsername)
            .NotEmpty().WithMessage("Email or username is required.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.");
    }
}

