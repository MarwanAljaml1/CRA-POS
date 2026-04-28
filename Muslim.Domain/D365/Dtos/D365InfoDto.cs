namespace Muslim.Domain.D365.Dtos;

public class D365InfoDto : Dto
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string TenantId { get; set; } = string.Empty;
    public string ResourceUrl { get; set; } = string.Empty;
    public string AuthorityUrl { get; set; } = string.Empty;
    public string GrantType { get; set; } = string.Empty;
}
