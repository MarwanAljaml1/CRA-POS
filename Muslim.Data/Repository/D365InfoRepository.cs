using Muslim.Domain.D365;

namespace Muslim.Data.Repository;

internal class D365InfoRepository : Repository<D365Info>, ID365InfoRepository
{
    public async Task<D365Info?> GetCurrentAsync(CancellationToken ct = default)
    {
        return await QueryAsNoTracking
            .OrderByDescending(x => x.Id)
            .FirstOrDefaultAsync(ct)
            .ConfigureAwait(false);
    }

    public async Task<bool> AnyAsync(CancellationToken ct = default)
    {
        return await QueryAsNoTracking.AnyAsync(ct).ConfigureAwait(false);
    }

}

public interface ID365InfoRepository : IRepository<D365Info>
{
    Task<D365Info?> GetCurrentAsync(CancellationToken ct = default);
    Task<bool> AnyAsync(CancellationToken ct = default);
}
