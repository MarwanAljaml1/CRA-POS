using System.Threading;
using System.Threading.Tasks;
using Muslim.Domain.D365;

namespace D365Apis.Auth;

public interface ID365AuthValidator
{
    Task<bool> ValidateAsync(D365Info info, CancellationToken ct = default);
}
