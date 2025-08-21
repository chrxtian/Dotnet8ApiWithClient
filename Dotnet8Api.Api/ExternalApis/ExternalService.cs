namespace Dotnet8Api.Api.ExternalApis;

/// <summary>
/// Enumeration of external services that the API client can communicate with.
/// </summary>
public enum ExternalService
{
    /// <summary>
    /// Payment processing service
    /// </summary>
    Payments,

    /// <summary>
    /// Product catalog service
    /// </summary>
    Catalog,

    /// <summary>
    /// Pokemon API service for testing
    /// </summary>
    PokeApi
}
