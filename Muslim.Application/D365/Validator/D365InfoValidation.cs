using FluentValidation;
using Muslim.Domain.D365.Dtos;

namespace Muslim.Application.D365.Validator;

public class D365InfoValidation : AbstractValidator<D365InfoDto>
{
    public D365InfoValidation()
    {
        RuleFor(x => x.ClientId).NotEmpty().WithMessage("Client Id is required.");

        RuleFor(x => x.ClientSecret).NotEmpty().WithMessage("Client Secret is required.");

        RuleFor(x => x.TenantId).NotEmpty().WithMessage("Tenant Id is required.");

        RuleFor(x => x.GrantType).NotEmpty().WithMessage("Grant Type is required.");

        RuleFor(x => x.ResourceUrl)
            .NotEmpty().WithMessage("Resource Url is required.")
            .DependentRules(() =>
            {
                RuleFor(x => x.ResourceUrl)
                    .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
                    .WithMessage("Resource Url must be a valid absolute URL.");
            });



        RuleFor(x => x.AuthorityUrl)
            .NotEmpty().WithMessage("Authority Url is required.")
            .DependentRules(() =>
            {
                RuleFor(x => x.AuthorityUrl)
                    .Must(uri => Uri.IsWellFormedUriString(uri, UriKind.Absolute))
                    .WithMessage("Authority Url must be a valid absolute URL.");
            });

    }
}
