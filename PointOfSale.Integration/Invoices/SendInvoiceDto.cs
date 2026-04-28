namespace PointOfSale.Integration.Invoices;

public class SendInvoiceDto
{
    public string InvoiceId { get; set; } = default!;
    public string Amount { get; set; }
}
