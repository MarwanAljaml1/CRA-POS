namespace Muslim.Domain.Users.Dtos;

public class ResetPasswordDto : Dto
{
    public int UserId { get; set; }
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
