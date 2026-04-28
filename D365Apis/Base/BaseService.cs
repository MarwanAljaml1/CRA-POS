using D365Apis.Configuration;
using System.Net.Http.Headers;
using D365InfoEntity = Muslim.Domain.D365.D365Info;

namespace D365Apis.Base;

public abstract class BaseService
{
    private readonly HttpClient _httpClient;
    private readonly Func<CancellationToken, Task<string>> _tokenProvider;
    private readonly ID365InfoAccessor _accessor;

    protected BaseService(HttpClient httpClient, Func<CancellationToken, Task<string>> tokenProvider, ID365InfoAccessor accessor)
    {
        _httpClient = httpClient;
        _tokenProvider = tokenProvider;
        _accessor = accessor;
    }

    protected async Task<HttpResponseMessage> SendAsync(HttpMethod method, string relativePath, HttpContent? content, CancellationToken ct = default)
    {
        using var request = await CreateRequestAsync(method, relativePath, content, ct).ConfigureAwait(false);
        var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            var payload = response.Content == null ? string.Empty : await response.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
            var status = (int)response.StatusCode;
            response.Dispose();
            throw new HttpRequestException($"Request to '{relativePath}' failed with status {status}. {payload}");
        }

        return response;
    }

    private async Task<HttpRequestMessage> CreateRequestAsync(HttpMethod method, string relativePath, HttpContent? content, CancellationToken ct)
    {
        try
        {
            var token = await _tokenProvider(ct).ConfigureAwait(false);
            var info = await _accessor.GetAsync(ct).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("D365 configuration is missing.");

            var target = BuildPath(info, relativePath);
            var request = new HttpRequestMessage(method, target)
            {
                Content = content
            };

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            if (!request.Headers.Accept.Any(header => header.MediaType == "application/json"))
            {
                request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }

            return request;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to create HTTP request.", ex);
        }
    }

    private static string BuildPath(D365InfoEntity info, string relativePath)
    {
        if (string.IsNullOrWhiteSpace(relativePath))
        {
            throw new InvalidOperationException("Relative path is missing.");
        }

        var resourceUrl = string.IsNullOrWhiteSpace(info.ResourceUrl)
            ? "https://usnconeboxax1aos.cloud.onebox.dynamics.com/"
            : info.ResourceUrl;

        if (!resourceUrl.EndsWith("/"))
        {
            resourceUrl += "/";
        }

        var path = relativePath.TrimStart('/');
        return resourceUrl + path;
    }
}
