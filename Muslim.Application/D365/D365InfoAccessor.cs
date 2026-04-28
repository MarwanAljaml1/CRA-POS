using D365Apis.Configuration;
using Microsoft.Extensions.DependencyInjection;
using D365InfoEntity = Muslim.Domain.D365.D365Info;

namespace Muslim.Application.D365;

public sealed class D365InfoAccessor : ID365InfoAccessor
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SemaphoreSlim _sync = new(1, 1);
    private D365InfoEntity? _current;

    public D365InfoAccessor(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    public D365InfoEntity? Current => _current;

    public async ValueTask<D365InfoEntity?> GetAsync(CancellationToken ct = default)
    {
        if (_current != null)
        {
            return _current;
        }

        await _sync.WaitAsync(ct).ConfigureAwait(false);
        try
        {
            if (_current != null)
            {
                return _current;
            }

            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<ID365InfoRepository>();
            _current = await repository.GetCurrentAsync(ct).ConfigureAwait(false);
            return _current;
        }
        finally
        {
            _sync.Release();
        }
    }

    public void Set(D365InfoEntity info)
    {
        _current = info;
    }

    public void Reset()
    {
        _current = null;
    }
}
