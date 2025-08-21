namespace Dotnet8Api.Api.ExternalApis.Exceptions;

/// <summary>
/// Exception thrown when an external API call fails.
/// </summary>
public class ExternalApiException : Exception
{
    /// <summary>
    /// HTTP status code from the failed response
    /// </summary>
    public int StatusCode { get; }

    /// <summary>
    /// HTTP reason phrase from the failed response
    /// </summary>
    public string? ReasonPhrase { get; }

    /// <summary>
    /// The URI that was requested
    /// </summary>
    public Uri? RequestUri { get; }

    /// <summary>
    /// The external service that was called
    /// </summary>
    public ExternalService Service { get; }

    /// <summary>
    /// Snippet of the response body (for debugging)
    /// </summary>
    public string? BodySnippet { get; }

    /// <summary>
    /// Initializes a new instance of the ExternalApiException.
    /// </summary>
    /// <param name="service">The external service that was called</param>
    /// <param name="statusCode">HTTP status code</param>
    /// <param name="reasonPhrase">HTTP reason phrase</param>
    /// <param name="requestUri">The URI that was requested</param>
    /// <param name="bodySnippet">Snippet of the response body</param>
    /// <param name="innerException">Inner exception if any</param>
    public ExternalApiException(
        ExternalService service,
        int statusCode,
        string? reasonPhrase,
        Uri? requestUri,
        string? bodySnippet = null,
        Exception? innerException = null)
        : base(CreateMessage(service, statusCode, reasonPhrase, requestUri, bodySnippet), innerException)
    {
        Service = service;
        StatusCode = statusCode;
        ReasonPhrase = reasonPhrase;
        RequestUri = requestUri;
        BodySnippet = bodySnippet;
    }

    private static string CreateMessage(
        ExternalService service,
        int statusCode,
        string? reasonPhrase,
        Uri? requestUri,
        string? bodySnippet)
    {
        var message = $"External API call to {service} failed with status {statusCode}";

        if (!string.IsNullOrEmpty(reasonPhrase))
        {
            message += $" ({reasonPhrase})";
        }

        if (requestUri != null)
        {
            message += $" for URI: {requestUri}";
        }

        if (!string.IsNullOrEmpty(bodySnippet))
        {
            message += $". Response: {bodySnippet}";
        }

        return message;
    }
}
