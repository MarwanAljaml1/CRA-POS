

using FluentValidation;
using Muslim.Domain.Users.Dtos;
using System.Text.RegularExpressions;

namespace Muslim.Application.Users.Validator;

public class RegisterValidation : AbstractValidator<RegisterDto>
{
    public RegisterValidation()
    {
        RuleFor(x => x.Email)
            .NotNull().NotEmpty().WithMessage("Email is required")
            .DependentRules(() =>
            {
                RuleFor(x => x.Email).Must(IsEmail)
                .WithMessage("Invalid email format")
                .DependentRules(() =>
                {
                    RuleFor(x => x.Email).Must(IsUnique)
                    .WithMessage("The user already registered in the system");
                });
            })
        ;

        RuleFor(x => x.Password)
            .NotNull().NotEmpty().WithMessage("Password is required")
            .DependentRules(() =>
            {
                RuleFor(x => x.Password)
                  .MinimumLength(6)
                  .WithMessage("Password must be at least 6 characters long");
            });

        RuleFor(x => x.ConfirmPassword)
            .NotNull().NotEmpty().WithMessage("Confirm Password is required")
            .DependentRules(() =>
            {
                RuleFor(x => x.ConfirmPassword)
                  .Equal(x => x.Password).WithMessage("Passwords do not match");
            })

            ;

    }


    public static bool IsUnique(string email)
    {

        IUserRepository repository = null!;
        repository = repository.Inject()!;

        var isExsist = repository.Any(user => user.Email == email);
        return !isExsist;

    }

    public static bool IsEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
    }
}

