using System.Threading;
using System.Threading.Tasks;
using D365InfoEntity = Muslim.Domain.D365.D365Info;

namespace D365Apis.Configuration;

public interface ID365InfoAccessor
{
    D365InfoEntity? Current { get; }
    ValueTask<D365InfoEntity?> GetAsync(CancellationToken ct = default);
    void Set(D365InfoEntity info);
    void Reset();
}
