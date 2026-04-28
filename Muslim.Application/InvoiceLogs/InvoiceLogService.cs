
using D365Apis.Invoices;
using Muslim.Domain.InvoiceLogs;
using PointOfSale.Integration.Invoices;
namespace Muslim.Application.InvoiceLogs;

internal class InvoiceLogService(IInvoiceLogRepository repository, IInvoicesApiService _invoicesApiService) : Service<InvoiceLog>(repository), IInvoiceLogService
{
    public async Task<Result<bool>> CreateInvoiceLog(SendInvoiceResponse sendInvoiceResponce)
    {
        var status = sendInvoiceResponce.IsSuccess
            ? 3 //Success 
            : 4; //Failed
        var responce = await _invoicesApiService
            .LogInvoiceAsync(
            sendInvoiceResponce.ErrorMessage!,
            status,
            sendInvoiceResponce.InvoiceId!,
            sendInvoiceResponce.AuthorizationNo!
            );

        if (!responce)
        {
            ELog.Log($@"Failed to log invoice to D365
                        ---------------------------
                        InvoiceId: {sendInvoiceResponce.InvoiceId}
                        Error: {sendInvoiceResponce.ErrorMessage}
                        date: {DateTime.Now}
                      ");
            return Result<bool>.Fail("Failed to log invoice to D365");
        }

        var createResult = await CreateAsync(sendInvoiceResponce);

        if (!createResult.IsSuccess)
        {
            ELog.Log($@"Failed to create invoice log 
                        ---------------------------
                        InvoiceId: {sendInvoiceResponce.InvoiceId}
                        Error: {string.Join("\n", createResult.Error!)}
                        date: {DateTime.Now}
                      ");

            return Result<bool>.Fail("Failed to create invoice log");
        }

        return Result<bool>.Success();


    }


}

public interface IInvoiceLogService : IService<InvoiceLog>
{
    Task<Result<bool>> CreateInvoiceLog(SendInvoiceResponse sendInvoiceResponce);
}

