using System.Threading;
using System.Threading.Tasks;
using Muslim.Domain.D365;

namespace D365Apis.Auth;

internal sealed class D365AuthValidator : ID365AuthValidator
{
    private readonly AuthService _authService;

    public D365AuthValidator(AuthService authService)
    {
        _authService = authService;
    }

    public Task<bool> ValidateAsync(D365Info info, CancellationToken ct = default)
    {
        return _authService.ValidateAsync(info, ct);
    }
}
