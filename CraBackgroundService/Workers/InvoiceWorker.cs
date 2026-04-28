using System.Threading;
using System.Threading.Tasks;
using CraBackgroundService.Options;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Muslim.Application.Invoices;
using Muslim.Application.Users;
using Muslim.Domain.LoggerService;

namespace CraBackgroundService.Workers;

public sealed class InvoiceWorker(IInvoiceService _invoiceService, IOptions<ScheduleOptions> _scheduleOptions) 
    : BackgroundService
{

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var interval = _scheduleOptions.Value.ToInterval();
        using var timer = new PeriodicTimer(interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                CurrentUserHelper.RefreshFromSharedContext();                               
                await _invoiceService.CreateInvoice(stoppingToken).ConfigureAwait(false);
            }
            catch
            {
                
            }

            if (!await timer.WaitForNextTickAsync(stoppingToken).ConfigureAwait(false))
            {
                break;
            }
        }
    }
}

