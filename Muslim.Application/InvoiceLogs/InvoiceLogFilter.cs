#nullable enable
using Muslim.Domain.InvoiceLogs;

namespace Muslim.Application.InvoiceLogs;

using Lampda = Expression<Func<InvoiceLog, bool>>;
public class InvoiceLogFilter : Filter<InvoiceLog>
{
    public InvoiceLogFilter()
    {
        IsApplySorting = true;
        SortDirection = Direction.Desc;
        SortColumn = nameof(InvoiceLog.CreatedDate);
    }
    public string? InvoiceId { get; set; }



    public Lampda _InvoiceId() => x => x.Invoice.BusinessInvoiceId == InvoiceId;

    protected override void ApplyFilter()
    {
        AddFilter(!InvoiceId.IsNullOrEmpty(), _InvoiceId());

    }
}

