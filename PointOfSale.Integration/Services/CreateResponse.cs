using Ideal.PointOfSale.Integration.Core.Helpers;
using Ideal.PointOfSale.Integration.Core.Models;
using PointOfSale.Integration.Invoices;

namespace PointOfSale.Integration.Services;

public static class CreateResponse
{
    public static SendInvoiceResponse CreateSuccessResponse(string invoiceId, TagBuffer tag)
    {
        return new SendInvoiceResponse
        {
            Status = ResponseStatus.Success,
            InvoiceId = invoiceId,
            Amount = tag.TAG_AMOUNT,
            HostResponseCode = tag.TAG_HOST_RSP_CODE,
            AuthorizationNo = tag.TAG_AUTHORIZATION_NO,
            InvoiceNumber = tag.TAG_INVOICE_NUMBER,
            TID = tag.TAG_TID,
            HostTraceNumber = tag.TAG_HOST_TRACE_NUMBER,
            IsSuccess = true,
            ErrorCode = 0,
            ErrorMessage = null
        };
    }

    public static SendInvoiceResponse CreateFailureResponse(
        string invoiceId,
        TagBuffer tag,
        int errorCode)
    {
        return new SendInvoiceResponse
        {
            Status = ResponseStatus.Failed,
            InvoiceId = invoiceId,
            Amount = tag.TAG_AMOUNT,
            IsSuccess = false,
            ErrorCode = errorCode,
            ErrorMessage = $"Transaction failed (code {errorCode}): " +
                          $"{ErrorMessageProvider.GetMessage((ErrorCode)errorCode)}",
            HostResponseCode = tag.TAG_HOST_RSP_CODE
        };
    }

    public static SendInvoiceResponse CreateConnectionErrorResponse(
        string invoiceId,
        int errorCode)
    {
        return new SendInvoiceResponse
        {
            Status = ResponseStatus.Failed,
            ErrorCode = errorCode,
            IsSuccess = false,
            InvoiceId = invoiceId,
            ErrorMessage = $"Connection failed (code {errorCode}): " +
                          $"{ErrorMessageProvider.GetMessage((ErrorCode)errorCode)}"
        };
    }

    public static SendInvoiceResponse CreateExceptionResponse(
        string invoiceId,
        int saleCodeResult,
        Exception ex)
    {
        var errorMessage = ex.InnerException != null
            ? $"{ex.Message}\n{ex.InnerException.Message}"
            : ex.Message;

        return new SendInvoiceResponse
        {
            Status = ResponseStatus.Failed,
            ErrorCode = saleCodeResult != 0 ? saleCodeResult : -1,
            IsSuccess = false,
            InvoiceId = invoiceId,
            ErrorMessage = errorMessage
        };
    }

    public static SendInvoiceResponse CreateErrorResponse(
        string invoiceId,
        int errorCode,
        string errorMessage)
    {
        return new SendInvoiceResponse
        {
            Status = ResponseStatus.Failed,
            ErrorCode = errorCode,
            IsSuccess = false,
            InvoiceId = invoiceId,
            ErrorMessage = errorMessage
        };
    }
}
