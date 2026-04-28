using D365Apis.Invoices;
using Muslim.Application.InvoiceLogs;
using Muslim.Application.Users;
using Muslim.Domain.Invoices;
using Muslim.Domain.Invoices.Dtos;
using PointOfSale.Integration.Invoices;
using PointOfSale.Integration.Services;
namespace Muslim.Application.Invoices;

public class InvoiceService
#region ctor
    (IInvoicesApiService _d365InvoicesApi, IInvoiceLogService _invoiceLogService)

    : Service<Invoice>, IInvoiceService
#endregion
{
    public IPointOfSaleService _pointOfSaleService { get => default(IPointOfSaleService)!.Inject(); }
    public async Task<Result<bool>> UpdateStatusToPending(string invoiceId)
    {

        try
        {
            var invoice = await GetInvoiceById(invoiceId);
            if (invoice == null)
                return Result<bool>.Fail("Failed to retrieve invoice");

            invoice.Status = Status.Pending;
            await _repository.SaveAsync();
        }
        catch (Exception ex)
        {
            ELog.Log($@"Failed to update invoice status to pending
                        ---------------------------
                        InvoiceId: {invoiceId}
                        Error: {ex.Message}
                        date: {DateTime.Now}
                      ");
            return Result<bool>.Fail("Failed to update invoice status to pending");
        }
        return Result<bool>.Success();

    }

    #region SendInvoive
    private async Task<Invoice?> GetInvoiceById(string invoiceId)
    {
        var result = await FirstOrDefaultAsync(invoice => invoice.BusinessInvoiceId == invoiceId);
        if (!result.IsSuccess)
        {
            ELog.Log($@"Failed to retrieve invoice 
                        ---------------------------
                        InvoiceId: {invoiceId}
                        Error: {string.Join("\n", result.Error!)}
                        date: {DateTime.Now}
                      ");
            return null;
        }
        var invoice = result.Response;
        if (invoice == null)
            ELog.Log($@"Invoice not found 
                        ---------------------------
                        InvoiceId: {invoiceId}
                        date: {DateTime.Now}
                      ");
        return invoice;
    }
    private async Task<Result<bool>> UpdateInvoiceStatus(Invoice invoice, bool isSuccess)
    {
        if (isSuccess)
        {
            invoice.Status = Status.Success;
            invoice.Sync = true;
            invoice.IsResendEnabled = false;
        }
        else
        {
            invoice.Status = Status.Failed;
            invoice.Sync = false;
            invoice.IsResendEnabled = true;
        }

        try
        {
            await _repository.SaveAsync();
        }
        catch (Exception ex)
        {
            ELog.Log($@"Failed to update invoice status 
                        ---------------------------
                        InvoiceId: {invoice.BusinessInvoiceId}
                        Error: {ex.Message}
                        date: {DateTime.Now}
                      ");
            return Result<bool>.Fail("Failed to update invoice status");
        }

        return Result<bool>.Success();
    }
    public async Task<Result<bool>> SendInvoive(string invoiceId)
    {

        #region step 1: get invoice by id
        var invoice = await GetInvoiceById(invoiceId);
        if (invoice == null)
            return Result<bool>.Fail("Failed to retrieve invoice");

        #endregion


        #region step 2: call send invoice
        var sendInvoiceResponce = _pointOfSaleService.SendInvoice(invoice.Map<SendInvoiceDto>());


        #endregion


        #region step 3: update invoice status
        var updateResponce = await UpdateInvoiceStatus(invoice!, sendInvoiceResponce.IsSuccess);
        if (!updateResponce.IsSuccess) return updateResponce;

        #endregion


        #region step 4: create invoice log
        var createInvoiceLogResponce =
            await _invoiceLogService.CreateInvoiceLog(sendInvoiceResponce);

        if (!createInvoiceLogResponce.IsSuccess) return createInvoiceLogResponce;

        #endregion

        if (!sendInvoiceResponce.IsSuccess)
            return Result<bool>.Fail(sendInvoiceResponce?.ErrorMessage ?? "fail to send invoice");

        return Result<bool>.Success();

    }


    #endregion


    #region create invoice(fetch from erp and send to qbn)

    public async Task<Result<List<CreateInvoiceDto>>> RefreshInvoice(CancellationToken ct = default)
    {
        try
        {

            #region step 0: check if current user is verified
            ICustomCurrentUser currentUser = null!;
            currentUser = currentUser.Inject();
            if (currentUser == null || !currentUser.IsApproved)
            {
                return Result<List<CreateInvoiceDto>>.Fail("User is not authenticated or verified");
            }

            #endregion

            #region step 1: fetch data from erp
            var fetchDataResponce = await FetchDataFromErp();
            if (!fetchDataResponce.IsSuccess)
            {
                var fetchDataResult = Result<List<CreateInvoiceDto>>.Fail("Failed to fetch data from erp");
                fetchDataResponce?.Error?.Select(fetchDataResult.AddError);
                ELog.Log($@"Failed to fetch data from erp
                            ---------------------------
                            Error: {string.Join("\n", fetchDataResponce?.Error!)}
                            date: {DateTime.Now}
                          ");
                return fetchDataResult;
            }

            var invoices = fetchDataResponce.Response!;

            #endregion

            #region step 1.1: check if data is not in db
            var getMissingInvoices = await GetMissingInvoices(invoices);
            if (!getMissingInvoices.IsSuccess)
            {
                var missingInvoicesResult = Result<List<CreateInvoiceDto>>.Fail("Failed to check missing invoices");
                getMissingInvoices?.Error?.Select(missingInvoicesResult.AddError);
                ELog.Log($@"Failed to check missing invoices
                            ---------------------------
                            Error: {string.Join("\n", getMissingInvoices?.Error!)}
                            date: {DateTime.Now}
                          ");
                return missingInvoicesResult;
            }

            invoices = getMissingInvoices.Response!;

            if (invoices.Count == 0)
            {
                ELog.Log($"No new invoices to process at {DateTime.Now}");
                return Result<List<CreateInvoiceDto>>.Success(invoices);
            }

            #endregion

            #region step 3: save to db

            var createdResponce = await CreateRangeAsync(invoices);
            if (!createdResponce.IsSuccess)
            {
                var errors = string.Join("\n", createdResponce.Error!);
                ELog.Log($@"Failed to create invoice
                            ---------------------------
                            Error: {errors}
                            date: {DateTime.Now}
                          ");
                return Result<List<CreateInvoiceDto>>.Fail(errors);
            }

            var createdInvoice = createdResponce.Response;
            ELog.Log($"Fetched {invoices.Count} invoices from D365 at {DateTime.Now}");
            #endregion

            return Result<List<CreateInvoiceDto>>.Success(createdInvoice!);
        }
        catch (Exception ex)
        {
            ELog.Log($@"Failed to fetch invoices from D365
                        ---------------------------
                        Error: {ex.Message}
                        date: {DateTime.Now}
                      ");
            return Result<List<CreateInvoiceDto>>.Fail($"Failed to fetch invoices from D365: {ex.Message}");
        }
    }

    public async Task<Result<List<CreateInvoiceDto>>> CreateInvoice(CancellationToken ct = default)
    {
        try
        {

            #region step 0: check if current user is verified
            ICustomCurrentUser currentUser = null!;
            currentUser = currentUser.Inject();
            if (currentUser == null || !currentUser.IsApproved)
            {
                return Result<List<CreateInvoiceDto>>.Fail("User is not authenticated or verified");
            }

            #endregion

            #region step 1: fetch data from erp
            var fetchDataResponce = await FetchDataFromErp();
            if (!fetchDataResponce.IsSuccess)
            {
                var fetchDataResult = Result<List<CreateInvoiceDto>>.Fail("Failed to fetch data from erp");
                fetchDataResponce?.Error?.Select(fetchDataResult.AddError);
                ELog.Log($@"Failed to fetch data from erp
                            ---------------------------
                            Error: {string.Join("\n", fetchDataResponce?.Error!)}
                            date: {DateTime.Now}
                          ");
                return fetchDataResult;
            }

            var invoices = fetchDataResponce.Response!;

            #endregion

            #region step 1.1: check if data is not in db
            var getMissingInvoices = await GetMissingInvoices(invoices);
            if (!getMissingInvoices.IsSuccess)
            {
                var missingInvoicesResult = Result<List<CreateInvoiceDto>>.Fail("Failed to check missing invoices");
                getMissingInvoices?.Error?.Select(missingInvoicesResult.AddError);
                ELog.Log($@"Failed to check missing invoices
                            ---------------------------
                            Error: {string.Join("\n", getMissingInvoices?.Error!)}
                            date: {DateTime.Now}
                          ");
                return missingInvoicesResult;
            }

            invoices = getMissingInvoices.Response!;

            if (invoices.Count == 0)
            {
                ELog.Log($"No new invoices to process at {DateTime.Now}");
                return Result<List<CreateInvoiceDto>>.Success(invoices);
            }

            #endregion

            #region step 3: save to db

            var createdResponce = await CreateRangeAsync(invoices);
            if (!createdResponce.IsSuccess)
            {
                var errors = string.Join("\n", createdResponce.Error!);
                ELog.Log($@"Failed to create invoice
                            ---------------------------
                            Error: {errors}
                            date: {DateTime.Now}
                          ");
                return Result<List<CreateInvoiceDto>>.Fail(errors);
            }

            var createdInvoice = createdResponce.Response;
            ELog.Log($"Fetched {invoices.Count} invoices from D365 at {DateTime.Now}");
            #endregion

            #region step 4: send invoice to qbn

            var result = Result<List<CreateInvoiceDto>>.Success();

            foreach (var invoiceId in createdInvoice?.Select(x => x.InvoiceId)!)
            {
                var sendInvoiceResponce = await SendInvoive(invoiceId ?? "");

                //if (!sendInvoiceResponce.IsSuccess)
                //{
                //    result.AddError("the sync with d365 is Successfully but ");
                //    List<string> x = sendInvoiceResponce.Error ?? [];
                //    foreach (var err in x)
                //    {
                //        result.AddError(err);
                //    }
                //    result.IsSuccess = false;
                //}
            }

            if (!result.IsSuccess) return result;

            #endregion


            return Result<List<CreateInvoiceDto>>.Success(createdInvoice!);
        }
        catch (Exception ex)
        {
            ELog.Log($@"Failed to fetch invoices from D365
                        ---------------------------
                        Error: {ex.Message}
                        date: {DateTime.Now}
                      ");
            return Result<List<CreateInvoiceDto>>.Fail($"Failed to fetch invoices from D365: {ex.Message}");
        }
    }

    private async Task<Result<List<CreateInvoiceDto>>> FetchDataFromErp()
    {
        try
        {
            ICustomCurrentUser currentUser = null!;
            currentUser = currentUser.Inject();
            var userId = currentUser.BusinessUserId;
            var invoices = (await _d365InvoicesApi.GetAllInvoicesAsync(userId).ConfigureAwait(false)).ToList();

            var distinct = invoices.DistinctBy(x => x.InvoiceId).ToList();

            return Result<List<CreateInvoiceDto>>.Success(distinct);
        }
        catch (Exception ex)
        {
            ELog.Log(ex);
            return Result<List<CreateInvoiceDto>>.Fail(ex.Message);

        }

    }

    private async Task<Result<List<CreateInvoiceDto>>> GetMissingInvoices(List<CreateInvoiceDto> invoices)
    {
        try
        {
            var invoiceIds = invoices.Select(i => i.InvoiceId).ToList();

            var existingInvoiceIds = await _repository.FindAsync(i => invoiceIds.Contains(i.BusinessInvoiceId), invoice => invoice.BusinessInvoiceId);

            var missingInvoices = invoices.Where(i => !existingInvoiceIds.Contains(i.InvoiceId!)).ToList();

            return Result<List<CreateInvoiceDto>>.Success(missingInvoices);

        }
        catch (Exception ex)
        {
            ELog.Log($@"Failed to check if invoice exists
                        ---------------------------
                        Error: {ex.Message}
                        date: {DateTime.Now}
                      ");
            return Result<List<CreateInvoiceDto>>.Fail(ex.Message);
        }
    }


    #endregion

}

public interface IInvoiceService : IService<Invoice>
{
    Task<Result<bool>> SendInvoive(string invoiceId);
    Task<Result<bool>> UpdateStatusToPending(string invoiceId);
    Task<Result<List<CreateInvoiceDto>>> CreateInvoice(CancellationToken ct = default);
    Task<Result<List<CreateInvoiceDto>>> RefreshInvoice(CancellationToken ct = default);
}








