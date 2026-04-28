using D365Apis.Configuration;
using Muslim.Domain.D365;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using D365InfoEntity = Muslim.Domain.D365.D365Info;

namespace D365Apis.Auth;

internal sealed class AuthService : IDisposable
{
    private static readonly TimeSpan RefreshSkew = TimeSpan.FromSeconds(60);

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ID365InfoAccessor _accessor;

    private string? _accessToken;
    private DateTimeOffset _expiresAt = DateTimeOffset.MinValue;
    private bool _disposed;

    public AuthService(IHttpClientFactory httpClientFactory, ID365InfoAccessor accessor)
    {
        _httpClientFactory = httpClientFactory;
        _accessor = accessor;
    }

    public async Task<string> GetAccessTokenAsync(CancellationToken ct, int retry = 0)
    {
        if (HasValidToken())
        {
            return _accessToken!;
        }

        try
        {
            var info = await _accessor.GetAsync(ct).ConfigureAwait(false)
                       ?? throw new InvalidOperationException("D365 configuration is missing.");

            var tokenResult = await RequestTokenAsync(info, ct).ConfigureAwait(false);
            _accessToken = tokenResult.Token;
            _expiresAt = tokenResult.ExpiresAt;
            return _accessToken;
        }
        catch (Exception)
        {
            if (retry < 5)
            {
                return await GetAccessTokenAsync(ct, retry + 1).ConfigureAwait(false);
            }

            return string.Empty;
        }
    }

    internal async Task<bool> ValidateAsync(D365InfoEntity info, CancellationToken ct = default)
    {
        try
        {
            await RequestTokenAsync(info, ct).ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
    }

    public static string AuthClientName => "D365Auth";

    private bool HasValidToken()
    {
        return !string.IsNullOrEmpty(_accessToken) && DateTimeOffset.UtcNow < _expiresAt - RefreshSkew;
    }

    private async Task<(string Token, DateTimeOffset ExpiresAt)> RequestTokenAsync(D365InfoEntity info, CancellationToken ct)
    {
        var authority = string.IsNullOrWhiteSpace(info.AuthorityUrl)
            ? $"https://login.microsoftonline.com/{info.TenantId}/oauth2/token"
            : info.AuthorityUrl;

        using var content = CreateContent(info);
        var client = _httpClientFactory.CreateClient(AuthClientName);
        using var response = await CallAuthApi(authority, client, content, ct).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: ct).ConfigureAwait(false);

        if (!document.RootElement.TryGetProperty("access_token", out var accessTokenElement))
        {
            throw new InvalidOperationException("Response did not include access_token.");
        }

        if (!document.RootElement.TryGetProperty("expires_in", out var expiresElement))
        {
            throw new InvalidOperationException("Response did not include expires_in.");
        }

        var accessToken = accessTokenElement.GetString() ?? throw new InvalidOperationException("access_token is null.");
        var expiresInSeconds = ResolveExpiresInSeconds(expiresElement);
        var expiresAt = DateTimeOffset.UtcNow.AddSeconds(Math.Max(0, expiresInSeconds));

        return (accessToken, expiresAt);
    }

    private static FormUrlEncodedContent CreateContent(D365InfoEntity info)
    {
        return new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["grant_type"] = string.IsNullOrWhiteSpace(info.GrantType) ? "client_credentials" : info.GrantType,
            ["client_id"] = info.ClientId,
            ["client_secret"] = info.ClientSecret,
            ["resource"] = info.ResourceUrl
        });
    }

    private static int ResolveExpiresInSeconds(JsonElement expiresElement)
    {
        return expiresElement.ValueKind switch
        {
            JsonValueKind.String when int.TryParse(expiresElement.GetString(), out var parsedString) => parsedString,
            JsonValueKind.Number when expiresElement.TryGetInt32(out var parsedNumber) => parsedNumber,
            _ => throw new InvalidOperationException("expires_in is not a valid number.")
        };
    }

    private async Task<HttpResponseMessage> CallAuthApi(string authority, HttpClient client, FormUrlEncodedContent content, CancellationToken ct, int retry = 0)
    {
        const int maxRetries = 5;

        for (var attempt = retry; attempt <= maxRetries; attempt++)
        {
            HttpResponseMessage? response = null;

            try
            {
                response = await client.PostAsync(authority, content, ct).ConfigureAwait(false);

                if (response.IsSuccessStatusCode || attempt == maxRetries)
                {
                    return response;
                }

                response.Dispose();
            }
            catch when (attempt < maxRetries)
            {
                response?.Dispose();
                continue;
            }
        }

        throw new InvalidOperationException("Unable to retrieve an auth token from the authority.");
    }
}


