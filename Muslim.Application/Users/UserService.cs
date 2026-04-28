using D365Apis.Invoices;
using Muslim.Domain.Encryption;
using Muslim.Domain.IdName;
using Muslim.Domain.Users;
using Muslim.Domain.Users.Dtos;


namespace Muslim.Application.Users;

internal class UserService(IUserRepository repository, IUsersApiService _d365Api, ICustomCurrentUser _currentUser) : Service<User>(repository), IUserService
{
    public async Task<Result<User>> Login(LoginDto dto)
    {
        var validatorErrors = ValidateResult.Errors(dto, out bool isValid);

        if (!isValid)
        {
            return Result<User>.ValidatorFail(validatorErrors);
        }

        var entity = dto.Map<User>();

        var user = await repository.Login(entity);

        if (user == null)
        {
            return Result<User>.Fail("Invalid Username or Password.");
        }

        CurrentUserHelper.SetCurrentUser(user);

        return Result<User>.Success(user);
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        var userResult = await FirstOrDefaultAsync(u => u.Id == id);
        if (!userResult.IsSuccess || userResult.Response is not User user)
        {
            return Result<bool>.Fail("Failed to locate user.");
        }

        var deleteResult = await base.DeleteAsync<IdNameDto>(user);
        if (!deleteResult.IsSuccess)
        {
            var error = deleteResult.Error?.FirstOrDefault() ?? "Failed to delete user.";
            return Result<bool>.Fail(error);
        }

        return Result<bool>.Success();
    }

    public async Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto dto)
    {
        bool isValid;
        List<ValidatorError> validatorErrors = ValidateResult.Errors(dto, out isValid);
        if (!isValid)
        {
            return Result<bool>.ValidatorFail(validatorErrors);
        }

        var userResult = await FirstOrDefaultAsync(u => u.Id == dto.UserId);
        if (!userResult.IsSuccess || userResult.Response is not User user)
        {
            return Result<bool>.Fail("Failed to locate user.");
        }

        user.Password = dto.NewPassword;

        try
        {
            await _repository.SaveAsync();
        }
        catch (Exception ex)
        {
            ELog.Log(ex);
            return Result<bool>.Fail("Failed to reset password.");
        }

        return Result<bool>.Success();
    }

    public async Task<Result<bool>> ChangePasswordAsync(ChangePasswordDto dto)
    {
        bool isValid;
        List<ValidatorError> validatorErrors = ValidateResult.Errors(dto, out isValid);
        if (!isValid)
        {
            return Result<bool>.ValidatorFail(validatorErrors);
        }

        if (_currentUser.UserId <= 0)
        {
            return Result<bool>.Fail("Current user is invalid.");
        }

        var userResult = await FirstOrDefaultAsync(u => u.Id == _currentUser.UserId);
        if (!userResult.IsSuccess || userResult.Response is not User user)
        {
            return Result<bool>.Fail("Failed to locate user.");
        }

        if (!(dto.CurrentPassword.Sha256Equals(user.Password) || dto.CurrentPassword.Equals(user.Password)))
        {
            return Result<bool>.Fail("Current password is incorrect.");
        }

        user.Password = dto.NewPassword;

        try
        {
            await _repository.SaveAsync();
        }
        catch (Exception ex)
        {
            ELog.Log(ex);
            return Result<bool>.Fail("Failed to change password.");
        }

        return Result<bool>.Success();
    }

    public async Task<Result<RegisterDto>> Register(RegisterDto dto)
    {

        var result = Result<RegisterDto>.Create();
        var userId = 0;
        try
        {
            var localCreateResult = await CreateAsync(dto);

            if (!localCreateResult.IsSuccess) return localCreateResult;

            userId = localCreateResult.Response!.Id;

            // Register in D365
            var d365ResponseResult = await _d365Api.Regester(dto.Map<D365RejesterUserRequest>());

            if (d365ResponseResult == null)
            {
                result.AddError("Failed to register user in D365.");
                result.IsSuccess = false;

                // Rollback local user creation
                await DeleteByIdAsync<IdNameDto>(userId);
                return result;
            }

            // Update the local user with D365 info
            var user = repository.FirstOrDefault(x => x.Email == dto.Email.ToLower());
            user.BusinessUserId = d365ResponseResult.UserId;
            user.Name = d365ResponseResult.Name;
            await repository.SaveAsync();


            // Map back to RegisterDto
            localCreateResult.Response = user.Map<RegisterDto>();
            return localCreateResult;
        }
        catch (Exception ex)
        {
            ELog.Log(ex);

            // Rollback local user creation
            if (userId > 0) await DeleteByIdAsync<IdNameDto>(userId);

            return Result<RegisterDto>.Fail("Failed to create user.");
        }
    }

    public async Task<Result<bool>> IsLogedUserApproved()
    {
        var logedUserDto = new D365CheckApproval
        {
            Email = _currentUser.Email,
            DeviceId = _currentUser.DeviceId
        };
        var checkApprovalResult = await _d365Api.CheckApproval(logedUserDto);

        if (!checkApprovalResult)
        {
            return Result<bool>.Fail("User is not approved in D365.");
        }

        return Result<bool>.Success(true);
    }
}

public interface IUserService : IService<User>
{
    Task<Result<User>> Login(LoginDto dto);
    Task<Result<bool>> DeleteAsync(int id);
    Task<Result<bool>> ResetPasswordAsync(ResetPasswordDto dto);
    Task<Result<bool>> ChangePasswordAsync(ChangePasswordDto dto);
    Task<Result<RegisterDto>> Register(RegisterDto dto);
}







