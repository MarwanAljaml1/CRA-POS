using Muslim.Domain.Users;

namespace Muslim.Data.Repository;

internal class UserRepository : Repository<User>, IUserRepository
{
    public async Task<User> Login(User entity)
    {

        try
        {
            var user = await QueryAsNoTracking.FirstOrDefaultAsync(u =>
                u.Email == entity.Email
                && u.DeviceId == entity.DeviceId
                );


            if (user?.Password == entity.Password)
                return user;
            return null!;
        }
        catch (Exception ex)
        {
            ELog.Log(ex.Message);
        }

        return null!;
    }


}

public interface IUserRepository : IRepository<User>
{
    Task<User> Login(User entity);
}

