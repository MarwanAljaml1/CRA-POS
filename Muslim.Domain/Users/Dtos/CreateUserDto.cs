namespace Muslim.Domain.Users.Dtos;

public class CreateUserDto : Dto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public UserType UserType { get; set; } = UserType.User;
}
