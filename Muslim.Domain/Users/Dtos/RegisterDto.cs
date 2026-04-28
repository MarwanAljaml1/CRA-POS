namespace Muslim.Domain.Users.Dtos;

public class RegisterDto : Dto
{
    public string Email { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public UserType UserType { get; set; }

}
