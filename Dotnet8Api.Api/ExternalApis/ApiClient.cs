using System.Net;
using System.Text;
using System.Text.Json;
using System.Web;
using Dotnet8Api.Api.ExternalApis.Authentication;
using Dotnet8Api.Api.ExternalApis.Configuration;
using Dotnet8Api.Api.ExternalApis.Exceptions;
using Microsoft.Extensions.Options;

namespace Dotnet8Api.Api.ExternalApis;

/// <summary>
/// Implementation of IApiClient that uses HttpClientFactory with resilience and configuration support.
/// </summary>
public class ApiClient : IApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ApiClient> _logger;
    private readonly IOptionsMonitor<ExternalApisOptions> _options;
    private readonly ITokenProvider? _tokenProvider;
    private readonly JsonSerializerOptions _jsonOptions;

    // Event IDs for structured logging
    private static readonly EventId GetRequestEvent = new(1001, "GetRequest");
    private static readonly EventId PostRequestEvent = new(1002, "PostRequest");
    private static readonly EventId PutRequestEvent = new(1003, "PutRequest");
    private static readonly EventId DeleteRequestEvent = new(1004, "DeleteRequest");
    private static readonly EventId RequestSuccessEvent = new(1005, "RequestSuccess");
    private static readonly EventId RequestFailureEvent = new(1006, "RequestFailure");

    public ApiClient(
        IHttpClientFactory httpClientFactory,
        ILogger<ApiClient> logger,
        IOptionsMonitor<ExternalApisOptions> options,
        ITokenProvider? tokenProvider = null)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
        _options = options;
        _tokenProvider = tokenProvider;

        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true
        };
    }

    /// <inheritdoc />
    public async Task<T> GetAsync<T>(
        ExternalService service,
        string path,
        Dictionary<string, object?>? queryParams = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildUri(service, path, queryParams);
        _logger.LogInformation(GetRequestEvent, "Making GET request to {Service}: {Uri}", service, uri);

        var httpClient = GetHttpClient(service);
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);

        await AddAuthenticationAsync(request, service, cancellationToken);
        AddCustomHeaders(request, headers);

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, service);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonSerializer.Deserialize<T>(content, _jsonOptions);

        _logger.LogInformation(RequestSuccessEvent, "GET request to {Service} completed successfully", service);
        return result!;
    }

    /// <inheritdoc />
    public async Task<TResponse> PostAsync<TRequest, TResponse>(
        ExternalService service,
        string path,
        TRequest body,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildUri(service, path);
        _logger.LogInformation(PostRequestEvent, "Making POST request to {Service}: {Uri}", service, uri);

        var httpClient = GetHttpClient(service);
        using var request = new HttpRequestMessage(HttpMethod.Post, uri);

        await AddAuthenticationAsync(request, service, cancellationToken);
        AddCustomHeaders(request, headers);

        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, service);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonSerializer.Deserialize<TResponse>(content, _jsonOptions);

        _logger.LogInformation(RequestSuccessEvent, "POST request to {Service} completed successfully", service);
        return result!;
    }

    /// <inheritdoc />
    public async Task<TResponse> PutAsync<TRequest, TResponse>(
        ExternalService service,
        string path,
        TRequest body,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildUri(service, path);
        _logger.LogInformation(PutRequestEvent, "Making PUT request to {Service}: {Uri}", service, uri);

        var httpClient = GetHttpClient(service);
        using var request = new HttpRequestMessage(HttpMethod.Put, uri);

        await AddAuthenticationAsync(request, service, cancellationToken);
        AddCustomHeaders(request, headers);

        if (body != null)
        {
            var json = JsonSerializer.Serialize(body, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, service);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonSerializer.Deserialize<TResponse>(content, _jsonOptions);

        _logger.LogInformation(RequestSuccessEvent, "PUT request to {Service} completed successfully", service);
        return result!;
    }

    /// <inheritdoc />
    public async Task<T> DeleteAsync<T>(
        ExternalService service,
        string path,
        Dictionary<string, string>? headers = null,
        object? optionalBody = null,
        CancellationToken cancellationToken = default)
    {
        var uri = BuildUri(service, path);
        _logger.LogInformation(DeleteRequestEvent, "Making DELETE request to {Service}: {Uri}", service, uri);

        var httpClient = GetHttpClient(service);
        using var request = new HttpRequestMessage(HttpMethod.Delete, uri);

        await AddAuthenticationAsync(request, service, cancellationToken);
        AddCustomHeaders(request, headers);

        if (optionalBody != null)
        {
            var json = JsonSerializer.Serialize(optionalBody, _jsonOptions);
            request.Content = new StringContent(json, Encoding.UTF8, "application/json");
        }

        using var response = await httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, service);

        var content = await response.Content.ReadAsStringAsync(cancellationToken);
        var result = JsonSerializer.Deserialize<T>(content, _jsonOptions);

        _logger.LogInformation(RequestSuccessEvent, "DELETE request to {Service} completed successfully", service);
        return result!;
    }

    private HttpClient GetHttpClient(ExternalService service)
    {
        var clientName = service.ToString();
        return _httpClientFactory.CreateClient(clientName);
    }

    private Uri BuildUri(ExternalService service, string path, Dictionary<string, object?>? queryParams = null)
    {
        var serviceOptions = _options.CurrentValue.GetServiceOptions(service);
        var baseUri = new Uri(serviceOptions.BaseUrl);

        // Ensure path starts with /
        if (!path.StartsWith('/'))
        {
            path = "/" + path;
        }

        var uriBuilder = new UriBuilder(baseUri)
        {
            Path = baseUri.AbsolutePath.TrimEnd('/') + path
        };

        if (queryParams?.Any() == true)
        {
            var query = HttpUtility.ParseQueryString(string.Empty);

            foreach (var (key, value) in queryParams)
            {
                if (value != null)
                {
                    // Handle multiple values for the same key
                    if (value is IEnumerable<object> enumerable && value is not string)
                    {
                        foreach (var item in enumerable)
                        {
                            query.Add(key, item?.ToString());
                        }
                    }
                    else
                    {
                        query[key] = value.ToString();
                    }
                }
            }

            uriBuilder.Query = query.ToString();
        }

        return uriBuilder.Uri;
    }

    private async Task AddAuthenticationAsync(HttpRequestMessage request, ExternalService service, CancellationToken cancellationToken)
    {
        var serviceOptions = _options.CurrentValue.GetServiceOptions(service);

        switch (serviceOptions.AuthType)
        {
            case AuthType.None:
                // No authentication required
                break;

            case AuthType.ApiKey:
                if (!string.IsNullOrWhiteSpace(serviceOptions.ApiKeyHeaderName) &&
                    !string.IsNullOrWhiteSpace(serviceOptions.ApiKeyValue))
                {
                    request.Headers.Add(serviceOptions.ApiKeyHeaderName, serviceOptions.ApiKeyValue);
                }
                break;

            case AuthType.Bearer:
                if (_tokenProvider != null)
                {
                    var token = await _tokenProvider.GetTokenAsync(service, cancellationToken);
                    request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                }
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(serviceOptions.AuthType), serviceOptions.AuthType, "Unknown authentication type");
        }
    }

    private static void AddCustomHeaders(HttpRequestMessage request, Dictionary<string, string>? headers)
    {
        if (headers?.Any() != true) return;

        foreach (var (key, value) in headers)
        {
            // Remove existing header if present to avoid duplicates
            request.Headers.Remove(key);
            request.Headers.Add(key, value);
        }
    }

    private async Task EnsureSuccessAsync(HttpResponseMessage response, ExternalService service)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var bodySnippet = await GetBodySnippetAsync(response);

        _logger.LogError(RequestFailureEvent,
            "Request to {Service} failed with status {StatusCode} ({ReasonPhrase}) for URI: {RequestUri}. Response: {BodySnippet}",
            service, (int)response.StatusCode, response.ReasonPhrase, response.RequestMessage?.RequestUri, bodySnippet);

        throw new ExternalApiException(
            service,
            (int)response.StatusCode,
            response.ReasonPhrase,
            response.RequestMessage?.RequestUri,
            bodySnippet);
    }

    private static async Task<string?> GetBodySnippetAsync(HttpResponseMessage response)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync();
            // Limit snippet to 500 characters to avoid log pollution
            return content.Length > 500 ? content[..500] + "..." : content;
        }
        catch
        {
            return null;
        }
    }
}
