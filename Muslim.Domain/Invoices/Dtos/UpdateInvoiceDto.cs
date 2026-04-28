namespace Muslim.Domain.Invoices.Dtos;

public class UpdateInvoiceDto : Dto
{
    public bool Sync { get; set; }
    public Status Status { get; set; }
    public bool IsResendEnabled { get; set; }
}
