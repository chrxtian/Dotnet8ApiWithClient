namespace Dotnet8Api.Api.ExternalApis.Configuration;

/// <summary>
/// Authentication types supported by external APIs.
/// </summary>
public enum AuthType
{
    /// <summary>
    /// No authentication required
    /// </summary>
    None,

    /// <summary>
    /// API Key authentication via header
    /// </summary>
    ApiKey,

    /// <summary>
    /// Bearer token authentication
    /// </summary>
    Bearer
}

/// <summary>
/// Configuration for a single external API service.
/// </summary>
public class ExternalApiServiceOptions
{
    /// <summary>
    /// Base URL for the external service (required)
    /// </summary>
    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>
    /// Request timeout in seconds (default: 30)
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Default headers to include with every request
    /// </summary>
    public Dictionary<string, string> DefaultHeaders { get; set; } = new();

    /// <summary>
    /// Authentication type for this service
    /// </summary>
    public AuthType AuthType { get; set; } = AuthType.None;

    /// <summary>
    /// Header name for API Key authentication (e.g., "X-API-Key", "Authorization")
    /// </summary>
    public string? ApiKeyHeaderName { get; set; }

    /// <summary>
    /// API Key value for authentication
    /// </summary>
    public string? ApiKeyValue { get; set; }

    /// <summary>
    /// Scope or identifier for Bearer token authentication
    /// </summary>
    public string? BearerTokenScope { get; set; }
}

/// <summary>
/// Configuration options for all external APIs.
/// </summary>
public class ExternalApisOptions
{
    /// <summary>
    /// Configuration section name in appsettings.json
    /// </summary>
    public const string SectionName = "ExternalApis";

    /// <summary>
    /// Payment service configuration
    /// </summary>
    public ExternalApiServiceOptions Payments { get; set; } = new();

    /// <summary>
    /// Catalog service configuration
    /// </summary>
    public ExternalApiServiceOptions Catalog { get; set; } = new();

    /// <summary>
    /// Pokemon API service configuration
    /// </summary>
    public ExternalApiServiceOptions PokeApi { get; set; } = new();

    /// <summary>
    /// Gets the service configuration for the specified external service.
    /// </summary>
    /// <param name="service">The external service</param>
    /// <returns>Service configuration</returns>
    /// <exception cref="ArgumentOutOfRangeException">Unknown service</exception>
    public ExternalApiServiceOptions GetServiceOptions(ExternalService service)
    {
        return service switch
        {
            ExternalService.Payments => Payments,
            ExternalService.Catalog => Catalog,
            ExternalService.PokeApi => PokeApi,
            _ => throw new ArgumentOutOfRangeException(nameof(service), service, "Unknown external service")
        };
    }

    /// <summary>
    /// Validates the configuration and throws if any required settings are missing.
    /// </summary>
    /// <exception cref="InvalidOperationException">Invalid configuration</exception>
    public void Validate()
    {
        ValidateService(nameof(Payments), Payments);
        ValidateService(nameof(Catalog), Catalog);
        ValidateService(nameof(PokeApi), PokeApi);
    }

    private static void ValidateService(string serviceName, ExternalApiServiceOptions options)
    {
        if (string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            throw new InvalidOperationException($"BaseUrl is required for {serviceName} service");
        }

        if (!Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out var baseUri))
        {
            throw new InvalidOperationException($"BaseUrl for {serviceName} service is not a valid absolute URI: {options.BaseUrl}");
        }

        if (options.TimeoutSeconds <= 0)
        {
            throw new InvalidOperationException($"TimeoutSeconds must be positive for {serviceName} service");
        }

        if (options.AuthType == AuthType.ApiKey)
        {
            if (string.IsNullOrWhiteSpace(options.ApiKeyHeaderName))
            {
                throw new InvalidOperationException($"ApiKeyHeaderName is required when AuthType is ApiKey for {serviceName} service");
            }

            if (string.IsNullOrWhiteSpace(options.ApiKeyValue))
            {
                throw new InvalidOperationException($"ApiKeyValue is required when AuthType is ApiKey for {serviceName} service");
            }
        }
    }
}
