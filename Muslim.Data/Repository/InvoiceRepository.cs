using Muslim.Domain.Invoices;
namespace Muslim.Data.Repository;

public class InvoiceRepository : Repository<Invoice>, IInvoiceRepository
{

}

public interface IInvoiceRepository : IRepository<Invoice>
{
}

