namespace Dotnet8Api.Api.ExternalApis.Authentication;

/// <summary>
/// Interface for providing authentication tokens for external services.
/// </summary>
public interface ITokenProvider
{
    /// <summary>
    /// Gets an authentication token for the specified service.
    /// </summary>
    /// <param name="service">The external service requiring authentication</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The bearer token string</returns>
    Task<string> GetTokenAsync(ExternalService service, CancellationToken cancellationToken = default);
}
