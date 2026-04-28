using Muslim.EntityAndDto.Dtos;

namespace PointOfSale.Integration.Invoices;

public class SendInvoiceResponse : IDto
{
    public ResponseStatus Status { get; set; }
    public bool IsSuccess { get; set; }
    public string? InvoiceId { get; set; }
    public string? Amount { get; set; }
    public string? HostResponseCode { get; set; }
    public string? AuthorizationNo { get; set; }
    public string? InvoiceNumber { get; set; }
    public string? TID { get; set; }
    public string? HostTraceNumber { get; set; }
    public int? ErrorCode { get; set; }
    public string? ErrorMessage { get; set; }
    public int Id { get => 0; set; }
}
