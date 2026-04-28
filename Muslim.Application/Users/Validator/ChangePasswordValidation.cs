using FluentValidation;
using Muslim.Domain.Users.Dtos;

namespace Muslim.Application.Users.Validator;

public class ChangePasswordValidation : AbstractValidator<ChangePasswordDto>
{
    public ChangePasswordValidation()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty().WithMessage("Current password is required");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("New password is required")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
    }
}
