

using D365Apis.Invoices;
using FluentValidation;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;
using System.Text.RegularExpressions;
namespace Muslim.Application.Users.Validator;

public class LoginValidation : AbstractValidator<LoginDto>
{
    public LoginValidation()
    {
        RuleFor(x => x.Email)
            .NotNull().NotEmpty().WithMessage("Email is required")
            .DependentRules(() =>
            {
                RuleFor(x => x.Email).Must(IsEmail)
                .WithMessage("Invalid email format")
                .DependentRules(() =>
                {
                    RuleFor(x => x.Password)
                    .NotNull().NotEmpty()
                    .DependentRules(() =>
                    {
                        RuleFor(x => x).Must(CanLogin)
                        .WithMessage("Invalid Email or Password")
                        .DependentRules(() =>
                        {
                            RuleFor(x => x.Email).Must(UserVerification)
                            .WithMessage("User is not verified");
                        });
                    });
                });


            })


        ;

        RuleFor(x => x.Password)
            .NotNull().NotEmpty().WithMessage("Password is required")
            ;
    }


    private static bool UserVerification(string email)
    {

        ICustomCurrentUser customCurrentUser = null!;
        customCurrentUser = customCurrentUser.Inject()!;

        IUsersApiService d365Api = null!;
        d365Api = d365Api.Inject()!;

        var isVerified = d365Api.CheckApproval(new D365CheckApproval
        {
            Email = email,
            DeviceId = customCurrentUser.DeviceId
        }).Result;

        return isVerified;


    }

    public static bool IsEmail(string email)
    {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
    }

    public static bool CanLogin(LoginDto dto)
    {

        IUserRepository repository = null!;
        repository = repository.Inject()!;

        var entity = dto.Map<User>();

        var user = repository.Login(entity).Result;
        return user != null;

    }
}

