namespace Dotnet8Api.Api.ExternalApis;

/// <summary>
/// Generic interface for making HTTP calls to external APIs with resilience and configuration support.
/// </summary>
public interface IApiClient
{
    /// <summary>
    /// Performs a GET request to the specified external service.
    /// </summary>
    /// <typeparam name="T">The response type to deserialize to</typeparam>
    /// <param name="service">The external service to call</param>
    /// <param name="path">The API endpoint path</param>
    /// <param name="queryParams">Optional query parameters</param>
    /// <param name="headers">Optional additional headers</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deserialized response object</returns>
    Task<T> GetAsync<T>(
        ExternalService service,
        string path,
        Dictionary<string, object?>? queryParams = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs a POST request to the specified external service.
    /// </summary>
    /// <typeparam name="TRequest">The request body type</typeparam>
    /// <typeparam name="TResponse">The response type to deserialize to</typeparam>
    /// <param name="service">The external service to call</param>
    /// <param name="path">The API endpoint path</param>
    /// <param name="body">The request body</param>
    /// <param name="headers">Optional additional headers</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deserialized response object</returns>
    Task<TResponse> PostAsync<TRequest, TResponse>(
        ExternalService service,
        string path,
        TRequest body,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs a PUT request to the specified external service.
    /// </summary>
    /// <typeparam name="TRequest">The request body type</typeparam>
    /// <typeparam name="TResponse">The response type to deserialize to</typeparam>
    /// <param name="service">The external service to call</param>
    /// <param name="path">The API endpoint path</param>
    /// <param name="body">The request body</param>
    /// <param name="headers">Optional additional headers</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deserialized response object</returns>
    Task<TResponse> PutAsync<TRequest, TResponse>(
        ExternalService service,
        string path,
        TRequest body,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Performs a DELETE request to the specified external service.
    /// </summary>
    /// <typeparam name="T">The response type to deserialize to</typeparam>
    /// <param name="service">The external service to call</param>
    /// <param name="path">The API endpoint path</param>
    /// <param name="headers">Optional additional headers</param>
    /// <param name="optionalBody">Optional request body for DELETE operations</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Deserialized response object</returns>
    Task<T> DeleteAsync<T>(
        ExternalService service,
        string path,
        Dictionary<string, string>? headers = null,
        object? optionalBody = null,
        CancellationToken cancellationToken = default);
}
