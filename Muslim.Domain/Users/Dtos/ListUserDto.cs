namespace Muslim.Domain.Users.Dtos;

public class ListUserDto : Dto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserType UserType { get; set; }
    public ApprovalStatus Status { get; set; }
}
