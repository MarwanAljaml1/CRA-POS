using D365Apis.Base;
using D365Apis.Configuration;
using Muslim.Domain.Invoices.Dtos;
using Muslim.Inject;
using System.Text;
using System.Text.Json;

namespace D365Apis.Invoices;

public sealed class InvoicesApiService : BaseService, IInvoicesApiService, IAutoInjection
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private const string InvoicesEndpoint = "api/services/CTK_InvoiceServiceGroup/CTK_InvoiceService/";

    public InvoicesApiService(HttpClient httpClient, Func<CancellationToken, Task<string>> tokenProvider, ID365InfoAccessor accessor)
        : base(httpClient, tokenProvider, accessor)
    {
    }

    public async Task<IEnumerable<CreateInvoiceDto>> GetAllInvoicesAsync(string userId)
    {
        var requestBody = new { userId };
        var jsonContent = JsonSerializer.Serialize(requestBody, SerializerOptions);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
        var url = InvoicesEndpoint + "GetAll";
        using var response = await SendAsync(HttpMethod.Post, url, content).ConfigureAwait(false);
        if (response.Content is null)
        {
            return Array.Empty<CreateInvoiceDto>();
        }

        await using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        var invoices = await JsonSerializer.DeserializeAsync<IEnumerable<CreateInvoiceDto>>(stream, SerializerOptions).ConfigureAwait(false);
        return invoices ?? Array.Empty<CreateInvoiceDto>();
    }

    public async Task<bool> LogInvoiceAsync(string log, int status, string invoiceId, string authorizationNo)
    {
        var url = InvoicesEndpoint + "Log";
        var requestBody = new
        {
            invoiceLog = new
            {
                log = log,
                status = status,
                invoiceId = invoiceId,
                authorizationNo = authorizationNo

            }
        };

        var jsonContent = JsonSerializer.Serialize(requestBody, SerializerOptions);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        using var response = await SendAsync(HttpMethod.Post, url, content).ConfigureAwait(false);
        if (response.Content is null)
        {
            return false;
        }

        var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
        return bool.Parse(responseContent);
    }
}

public interface IInvoicesApiService : IAutoInjection
{
    Task<IEnumerable<CreateInvoiceDto>> GetAllInvoicesAsync(string userId);
    Task<bool> LogInvoiceAsync(string log, int status, string invoiceId, string authorizationNo);
}
