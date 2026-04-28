using D365Apis.Auth;
using D365Apis.Configuration;
using Muslim.Application.Users;
using Muslim.Domain.D365.Dtos;
using Muslim.Result;
using Muslim.Validator;
using D365InfoEntity = Muslim.Domain.D365.D365Info;

namespace Muslim.Application.D365;

internal class D365InfoService(
    ID365InfoRepository repository,
    ID365AuthValidator authValidator,
    ID365InfoAccessor accessor,
    IInvoiceRepository invoiceRepository,
    ICustomCurrentUser customCurrentUser
    )
    : Service<D365InfoEntity>(repository), ID365InfoService
{


    public async Task<bool> HasAnyAsync(CancellationToken ct = default)
    {
        return await repository.AnyAsync(ct).ConfigureAwait(false);
    }

    public async Task<Result<D365InfoDto?>> GetCurrentAsync(CancellationToken ct = default)
    {
        var entity = await repository.GetCurrentAsync(ct).ConfigureAwait(false);
        return Result<D365InfoDto?>.Success(entity?.Map<D365InfoDto>());
    }

    public async Task<Result<D365InfoDto>> SaveAsync(D365InfoDto dto, CancellationToken ct = default)
    {
        bool isValid;
        List<ValidatorError> validatorErrors = ValidateResult.Errors(dto, out isValid);
        if (!isValid)
        {
            return Result<D365InfoDto>.ValidatorFail(validatorErrors);
        }

        var candidate = dto.Map<D365InfoEntity>();

        var tokenValid = await authValidator.ValidateAsync(candidate, ct).ConfigureAwait(false);
        if (!tokenValid)
        {
            return Result<D365InfoDto>.Fail("Failed to acquire access token using the provided credentials.");
        }

        var existingResult = await FirstOrDefaultAsync(_ => true).ConfigureAwait(false);
        if (existingResult.IsSuccess && existingResult.Response is D365InfoEntity existing)
        {
            existing.ClientId = candidate.ClientId;
            existing.ClientSecret = candidate.ClientSecret;
            existing.TenantId = candidate.TenantId;
            existing.ResourceUrl = candidate.ResourceUrl;
            existing.AuthorityUrl = candidate.AuthorityUrl;
            existing.GrantType = candidate.GrantType;

            try
            {
                await repository.SaveAsync().ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                ELog.Log(ex);
                return Result<D365InfoDto>.Fail("Failed to update D365 configuration.");
            }
        }
        else
        {
            var createResult = await CreateAsync(dto).ConfigureAwait(false);
            if (!createResult.IsSuccess)
            {
                return createResult;
            }
        }

        var refreshed = await repository.GetCurrentAsync(ct).ConfigureAwait(false);
        if (refreshed is null)
        {
            return Result<D365InfoDto>.Fail("Failed to persist D365 configuration.");
        }

        accessor.Set(refreshed);

        return Result<D365InfoDto>.Success(refreshed.Map<D365InfoDto>());
    }
}

public interface ID365InfoService : IService<D365InfoEntity>
{
    Task<bool> HasAnyAsync(CancellationToken ct = default);
    Task<Result<D365InfoDto?>> GetCurrentAsync(CancellationToken ct = default);
    Task<Result<D365InfoDto>> SaveAsync(D365InfoDto dto, CancellationToken ct = default);
}
