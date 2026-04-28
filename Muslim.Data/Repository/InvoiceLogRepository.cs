

using Muslim.Domain.InvoiceLogs;
namespace Muslim.Data.Repository;

internal class InvoiceLogRepository : Repository<InvoiceLog>, IInvoiceLogRepository
{

}

public interface IInvoiceLogRepository : IRepository<InvoiceLog>
{
}

