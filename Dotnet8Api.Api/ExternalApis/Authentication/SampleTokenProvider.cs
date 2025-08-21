using Dotnet8Api.Api.ExternalApis.Configuration;
using Microsoft.Extensions.Options;

namespace Dotnet8Api.Api.ExternalApis.Authentication;

/// <summary>
/// Sample implementation of ITokenProvider for demonstration purposes.
/// In a real application, this would integrate with your authentication system.
/// </summary>
public class SampleTokenProvider : ITokenProvider
{
    private readonly ILogger<SampleTokenProvider> _logger;
    private readonly IOptionsMonitor<ExternalApisOptions> _options;

    public SampleTokenProvider(
        ILogger<SampleTokenProvider> logger,
        IOptionsMonitor<ExternalApisOptions> options)
    {
        _logger = logger;
        _options = options;
    }

    /// <inheritdoc />
    public async Task<string> GetTokenAsync(ExternalService service, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting token for service: {Service}", service);

        // In a real implementation, you would:
        // - Check if we have a cached valid token
        // - If not, authenticate with the service (OAuth2, etc.)
        // - Return the token

        // For demo purposes, simulate async token retrieval
        await Task.Delay(100, cancellationToken);

        var serviceOptions = _options.CurrentValue.GetServiceOptions(service);

        return service switch
        {
            ExternalService.Payments => "sample-payments-token",
            ExternalService.Catalog => "sample-catalog-token",
            ExternalService.PokeApi => "sample-pokeapi-token", // Note: PokeAPI doesn't actually require auth
            _ => throw new ArgumentOutOfRangeException(nameof(service), service, "Unknown service for token generation")
        };
    }
}
