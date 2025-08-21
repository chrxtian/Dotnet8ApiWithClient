using System.Net;
using Dotnet8Api.Api.ExternalApis.Authentication;
using Dotnet8Api.Api.ExternalApis.Configuration;
using Microsoft.Extensions.Options;
using Polly;
using Polly.CircuitBreaker;
using Polly.Extensions.Http;
using Polly.Retry;
using Polly.Timeout;

namespace Dotnet8Api.Api.ExternalApis;

/// <summary>
/// Extension methods for registering external API client services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers external API client services with resilience policies.
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <param name="configuration">Configuration instance</param>
    /// <returns>The service collection for chaining</returns>
    public static IServiceCollection AddExternalApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        // Register and validate configuration
        services.Configure<ExternalApisOptions>(configuration.GetSection(ExternalApisOptions.SectionName));
        services.AddSingleton<IValidateOptions<ExternalApisOptions>, ExternalApisOptionsValidator>();

        // Register token provider
        services.AddScoped<ITokenProvider, SampleTokenProvider>();

        // Register the API client
        services.AddScoped<IApiClient, ApiClient>();

        // Get configuration for HTTP client setup
        var externalApisOptions = new ExternalApisOptions();
        configuration.GetSection(ExternalApisOptions.SectionName).Bind(externalApisOptions);

        // Register named HTTP clients with resilience policies
        RegisterHttpClient(services, ExternalService.Payments, externalApisOptions.Payments);
        RegisterHttpClient(services, ExternalService.Catalog, externalApisOptions.Catalog);
        RegisterHttpClient(services, ExternalService.PokeApi, externalApisOptions.PokeApi);

        return services;
    }

    private static void RegisterHttpClient(
        IServiceCollection services,
        ExternalService service,
        ExternalApiServiceOptions serviceOptions)
    {
        var clientName = service.ToString();

        services.AddHttpClient(clientName, client =>
        {
            if (!string.IsNullOrWhiteSpace(serviceOptions.BaseUrl))
            {
                client.BaseAddress = new Uri(serviceOptions.BaseUrl);
            }

            client.Timeout = TimeSpan.FromSeconds(serviceOptions.TimeoutSeconds);

            // Add default headers
            client.DefaultRequestHeaders.Add("Accept", "application/json");
            client.DefaultRequestHeaders.Add("User-Agent", "Dotnet8Api/1.0");

            foreach (var (key, value) in serviceOptions.DefaultHeaders)
            {
                client.DefaultRequestHeaders.Add(key, value);
            }
        })
        .AddPolicyHandler(GetRetryPolicy(service))
        .AddPolicyHandler(GetCircuitBreakerPolicy(service));
    }

    private static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy(ExternalService service)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError() // Handles HttpRequestException, 5XX and 408 status codes
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryCount, context) =>
                {
                    Console.WriteLine($"Retrying request to {service} (attempt {retryCount}) after {timespan}ms");
                });
    }

    private static IAsyncPolicy<HttpResponseMessage> GetCircuitBreakerPolicy(ExternalService service)
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 5,
                durationOfBreak: TimeSpan.FromSeconds(30),
                onBreak: (exception, duration) =>
                {
                    Console.WriteLine($"Circuit breaker opened for {service} for {duration}");
                },
                onReset: () =>
                {
                    Console.WriteLine($"Circuit breaker closed for {service}");
                });
    }
}

/// <summary>
/// Validator for ExternalApisOptions.
/// </summary>
public class ExternalApisOptionsValidator : IValidateOptions<ExternalApisOptions>
{
    public ValidateOptionsResult Validate(string? name, ExternalApisOptions options)
    {
        try
        {
            options.Validate();
            return ValidateOptionsResult.Success;
        }
        catch (InvalidOperationException ex)
        {
            return ValidateOptionsResult.Fail(ex.Message);
        }
    }
}
