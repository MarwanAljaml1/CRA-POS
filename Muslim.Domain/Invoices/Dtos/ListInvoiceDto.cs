namespace Muslim.Domain.Invoices.Dtos;

public class ListInvoiceDto : Dto
{
    public new string Id { get; set; }
    public string SalesId { get; set; }
    public string UserId { get; set; }
    public string Amount { get; set; }
    public bool Sync { get; set; }
    public Status Status { get; set; }
    public bool IsResendEnabled { get; set; }
    public DateTime? CreatedDate { get; set; }
}
