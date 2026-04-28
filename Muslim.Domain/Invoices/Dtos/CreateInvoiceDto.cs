namespace Muslim.Domain.Invoices.Dtos;

public class CreateInvoiceDto : Dto
{
    public string? InvoiceId { get; set; }
    public string SalesId { get; set; }
    public double InvoiceAmount { get; set; }
    public string UserId { get; set; }
}
