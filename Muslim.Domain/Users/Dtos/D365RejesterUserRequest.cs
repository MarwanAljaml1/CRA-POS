namespace Muslim.Domain.Users.Dtos;

public class D365RejesterUserRequest
{
    public string Email { get; set; }
    public UserType UserType { get; set; }
    public string DeviceId { get; set; }

}
