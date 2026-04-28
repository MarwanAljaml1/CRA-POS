using Microsoft.Extensions.Configuration;
using D365InfoEntity = Muslim.Domain.D365.D365Info;

namespace D365Apis.Configuration;

internal sealed class ConfigurationD365InfoAccessor : ID365InfoAccessor
{
    private D365InfoEntity? _info;

    public ConfigurationD365InfoAccessor(IConfiguration configuration)
    {
        _info = configuration.GetSection("D365").Get<D365InfoEntity>();
    }

    public D365InfoEntity? Current => _info;

    public ValueTask<D365InfoEntity?> GetAsync(CancellationToken ct = default)
    {
        return new ValueTask<D365InfoEntity?>(_info);
    }

    public void Set(D365InfoEntity info)
    {
        _info = info;
    }

    public void Reset()
    {
        _info = null;
    }
}
