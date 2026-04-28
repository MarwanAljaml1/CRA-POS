using FluentValidation;
using Muslim.Domain.Users.Dtos;

namespace Muslim.Application.Users.Validator;

public class ResetPasswordValidation : AbstractValidator<ResetPasswordDto>
{
    public ResetPasswordValidation()
    {

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long");

        RuleFor(x => x.ConfirmNewPassword)
            .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
    }
}
