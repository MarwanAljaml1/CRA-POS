using Ideal.PointOfSale.Integration.Core;
using Ideal.PointOfSale.Integration.Core.Helpers;
using PointOfSale.Integration.Invoices;

namespace PointOfSale.Integration.Services;

public class PointOfSaleService : IPointOfSaleService, IDisposable
{
    private static readonly object _lock = new();
    private static EcrPointOfSale? _ecr;
    private bool _disposed;

    public SendInvoiceResponse SendInvoice(SendInvoiceDto invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);

        if (string.IsNullOrWhiteSpace(invoice.InvoiceId))
        {
            return CreateResponse.CreateErrorResponse(
                invoice.InvoiceId,
                -1,
                "Invoice ID cannot be null or empty"
            );
        }

        EcrPointOfSale ecr = GetOrCreateEcr();
        int saleCodeResult = -1;

        try
        {
            int connectionCode = ecr.Connect();

            if (connectionCode != (int)ErrorCode.OK)
            {
                return CreateResponse.CreateConnectionErrorResponse(invoice.InvoiceId, connectionCode);
            }

            string txnId = BuildTransactionId(invoice.InvoiceId);
            saleCodeResult = ecr.Sale(invoice.Amount, txnId, out TagBuffer tag);

            return saleCodeResult == (int)ErrorCode.OK
                ? CreateResponse.CreateSuccessResponse(invoice.InvoiceId, tag)
                : CreateResponse.CreateFailureResponse(invoice.InvoiceId, tag, saleCodeResult);
        }
        catch (Exception ex)
        {
            return CreateResponse.CreateExceptionResponse(invoice.InvoiceId, saleCodeResult, ex);
        }
        finally
        {
            SafeDisconnect(ecr);
        }
    }

    private static EcrPointOfSale GetOrCreateEcr()
    {
        if (_ecr != null) return _ecr;

        lock (_lock)
        {
            if (_ecr != null) return _ecr;

            _ecr = new EcrPointOfSale(
                PointOfSaleConfiguration.Port,
                PointOfSaleConfiguration.BaudRate,
                PointOfSaleConfiguration.Parity,
                PointOfSaleConfiguration.DataBits,
                PointOfSaleConfiguration.StopBits
            );

            return _ecr;
        }
    }



    private static string BuildTransactionId(string invoiceId)
    {
        if (string.IsNullOrWhiteSpace(invoiceId))
            throw new ArgumentException("Invoice ID cannot be null or empty", nameof(invoiceId));

        try
        {
            // Extract only alphanumeric characters and convert to uppercase
            string sanitized = new string(
                invoiceId.Where(char.IsLetterOrDigit).ToArray()
            ).ToUpper();

            return sanitized + "0";
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(
                $"Failed to build transaction ID from invoice ID: {invoiceId}",
                ex
            );
        }
    }

    private static void SafeDisconnect(EcrPointOfSale ecr)
    {
        try
        {
            ecr?.Disconnect();
        }
        catch (Exception ex)
        {

        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            lock (_lock)
            {
                if (_ecr != null)
                {
                    SafeDisconnect(_ecr);
                    _ecr = null;
                }
            }
        }

        _disposed = true;
    }
}

public interface IPointOfSaleService
{
    SendInvoiceResponse SendInvoice(SendInvoiceDto request);
}