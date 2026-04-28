namespace Muslim.Domain.Users.Dtos;

public class LoginDto : Dto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}
