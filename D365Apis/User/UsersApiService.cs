using D365Apis.Base;
using D365Apis.Configuration;
using Muslim.Domain.LoggerService;
using Muslim.Domain.Users.Dtos;
using Muslim.Inject;
using System.Text;
using System.Text.Json;

namespace D365Apis.Invoices;

public sealed class UsersApiService : BaseService, IUsersApiService, IAutoInjection
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);
    private const string InvoicesEndpoint = "api/services/CTK_UserGroup/CTK_UserService/";

    public UsersApiService(HttpClient httpClient, Func<CancellationToken, Task<string>> tokenProvider, ID365InfoAccessor accessor)
        : base(httpClient, tokenProvider, accessor)
    {
    }

    public async Task<D365RejesterUserResponce> Regester(D365RejesterUserRequest dto)
    {
        var url = InvoicesEndpoint + "Register";

        var requestPayload = new
        {
            _req = dto
        };

        var jsonContent = JsonSerializer.Serialize(requestPayload, SerializerOptions);
        var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

        using var response = await SendAsync(HttpMethod.Post, url, content).ConfigureAwait(false);
        if (response.Content is null)
        {
            return default!;
        }

        await using var stream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false);
        var user = await JsonSerializer.DeserializeAsync<D365RejesterUserResponce>(stream, SerializerOptions).ConfigureAwait(false);
        return user ?? default!;
    }

    public async Task<bool> CheckApproval(D365CheckApproval dto)
    {
        try
        {
            var url = InvoicesEndpoint + "CheckApproval";

            var requestPayload = new
            {
                _req = dto
            };

            var jsonContent = JsonSerializer.Serialize(requestPayload, SerializerOptions);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            using var response = await SendAsync(HttpMethod.Post, url, content).ConfigureAwait(false);
            if (response.Content is null)
            {
                return false;
            }

            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            return bool.TryParse(responseContent, out var result) && result;
        }
        catch(Exception e) 
        {
            ELog.Log(e.Message);
            return false;
        }
    }
}

public interface IUsersApiService : IAutoInjection
{
    Task<D365RejesterUserResponce> Regester(D365RejesterUserRequest dto);
    Task<bool> CheckApproval(D365CheckApproval dto);
}
