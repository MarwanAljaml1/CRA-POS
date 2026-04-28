#nullable enable
namespace Muslim.Domain.Invoices;

using Muslim.Application.Users;
using Muslim.Domain.Users;
using Lampda = Expression<Func<Invoice, bool>>;
public class InvoiceFilter : Filter<Invoice>
{
    public InvoiceFilter()
    {
        IsApplyPagination = true;
        SortDirection = Direction.Desc;
        SortColumn = nameof(Invoice.CreatedDate);
    }
    public ICustomCurrentUser? _currentUser { get => (default(ICustomCurrentUser)).Inject(); }
    public string? Search { get; set; }
    public Status? Status { get; set; }

    public Lampda _Search() => x =>
    x.BusinessInvoiceId == Search!.Trim()
    || x.UserId == Search!.Trim()
    || x.SalesId == Search!.Trim()

    ;

    public Lampda _ByUserId() => x => x.UserId == _currentUser!.BusinessUserId;
    public Lampda _ByStatus() => x => x.Status == Status!.Value;

    protected override void ApplyFilter()
    {
        AddFilter(_currentUser!.UserType != UserType.Admin.ToString(), _ByUserId());
        AddFilter(Status.HasValue, _ByStatus());
        AddFilter(!Search!.IsNullOrEmpty() && Search?.Trim() != "", _Search());
    }
}
