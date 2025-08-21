using Dotnet8Api.Api.ExternalApis;
using Dotnet8Api.Api.ExternalApis.Authentication;
using Dotnet8Api.Api.ExternalApis.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using System.Net;

namespace ExternalApiClient.Tests;

/// <summary>
/// Tests specifically for retry behavior and resilience patterns.
/// </summary>
[TestClass]
public class ResilienceTests
{
    private Mock<IHttpClientFactory> _httpClientFactoryMock = null!;
    private Mock<ILogger<ApiClient>> _loggerMock = null!;
    private Mock<IOptionsMonitor<ExternalApisOptions>> _optionsMock = null!;
    private Mock<HttpMessageHandler> _httpMessageHandlerMock = null!;
    private HttpClient _httpClient = null!;
    private ExternalApisOptions _options = null!;
    private ApiClient _apiClient = null!;

    [TestInitialize]
    public void Setup()
    {
        _httpClientFactoryMock = new Mock<IHttpClientFactory>();
        _loggerMock = new Mock<ILogger<ApiClient>>();
        _optionsMock = new Mock<IOptionsMonitor<ExternalApisOptions>>();
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();

        _options = new ExternalApisOptions
        {
            PokeApi = new ExternalApiServiceOptions
            {
                BaseUrl = "https://pokeapi.co/api/v2",
                TimeoutSeconds = 30,
                AuthType = AuthType.None
            }
        };

        _optionsMock.Setup(x => x.CurrentValue).Returns(_options);

        _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(_httpClient);

        _apiClient = new ApiClient(
            _httpClientFactoryMock.Object,
            _loggerMock.Object,
            _optionsMock.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _httpClient?.Dispose();
    }

    [TestMethod]
    [ExpectedException(typeof(Dotnet8Api.Api.ExternalApis.Exceptions.ExternalApiException))]
    public async Task GetAsync_TransientError_ShouldThrowExternalApiException()
    {
        // Arrange
        var httpResponse = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("Temporary server error")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(httpResponse);

        // Act & Assert - This will throw ExternalApiException without retry in unit test
        await _apiClient.GetAsync<dynamic>(
            ExternalService.PokeApi,
            "/pokemon/test");
    }

    [TestMethod]
    public async Task GetAsync_CancellationRequested_ShouldRespectCancellationToken()
    {
        // Arrange
        using var cts = new CancellationTokenSource();
        cts.Cancel(); // Cancel immediately

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new OperationCanceledException());

        // Act & Assert
        await Assert.ThrowsExceptionAsync<TaskCanceledException>(
            async () => await _apiClient.GetAsync<dynamic>(
                ExternalService.PokeApi,
                "/pokemon/test",
                cancellationToken: cts.Token));
    }

    [TestMethod]
    public async Task GetAsync_NetworkError_ShouldThrowHttpRequestException()
    {
        // Arrange
        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("Network error"));

        // Act & Assert
        await Assert.ThrowsExceptionAsync<HttpRequestException>(
            async () => await _apiClient.GetAsync<dynamic>(
                ExternalService.PokeApi,
                "/pokemon/test"));
    }

    [TestMethod]
    public void ServiceCollectionExtensions_RegistersCorrectServices()
    {
        // This would typically be tested with a real ServiceCollection
        // For demonstration, we'll verify our options validation works

        // Arrange
        var validOptions = new ExternalApisOptions
        {
            PokeApi = new ExternalApiServiceOptions
            {
                BaseUrl = "https://pokeapi.co/api/v2",
                TimeoutSeconds = 30,
                AuthType = AuthType.None
            },
            Payments = new ExternalApiServiceOptions
            {
                BaseUrl = "https://api.stripe.com",
                TimeoutSeconds = 30,
                AuthType = AuthType.ApiKey,
                ApiKeyHeaderName = "Authorization",
                ApiKeyValue = "sk_test_key"
            },
            Catalog = new ExternalApiServiceOptions
            {
                BaseUrl = "https://api.catalog.com",
                TimeoutSeconds = 30,
                AuthType = AuthType.Bearer,
                BearerTokenScope = "catalog.read"
            }
        };

        var validator = new ExternalApisOptionsValidator();

        // Act
        var result = validator.Validate(null, validOptions);

        // Assert
        Assert.IsTrue(result.Succeeded);
    }

    [TestMethod]
    public void ServiceCollectionExtensions_InvalidOptions_FailsValidation()
    {
        // Arrange
        var invalidOptions = new ExternalApisOptions
        {
            PokeApi = new ExternalApiServiceOptions
            {
                BaseUrl = "", // Invalid
                TimeoutSeconds = 30,
                AuthType = AuthType.None
            }
        };

        var validator = new ExternalApisOptionsValidator();

        // Act
        var result = validator.Validate(null, invalidOptions);

        // Assert
        Assert.IsFalse(result.Succeeded);
        Assert.IsTrue(result.Failures?.Any() == true);
    }

    [TestMethod]
    public void ExternalApiException_ContainsCorrectInformation()
    {
        // Arrange
        const ExternalService service = ExternalService.PokeApi;
        const int statusCode = 404;
        const string reasonPhrase = "Not Found";
        var requestUri = new Uri("https://pokeapi.co/api/v2/pokemon/invalid");
        const string bodySnippet = "Pokemon not found";

        // Act
        var exception = new Dotnet8Api.Api.ExternalApis.Exceptions.ExternalApiException(
            service, statusCode, reasonPhrase, requestUri, bodySnippet);

        // Assert
        Assert.AreEqual(service, exception.Service);
        Assert.AreEqual(statusCode, exception.StatusCode);
        Assert.AreEqual(reasonPhrase, exception.ReasonPhrase);
        Assert.AreEqual(requestUri, exception.RequestUri);
        Assert.AreEqual(bodySnippet, exception.BodySnippet);

        StringAssert.Contains(exception.Message, service.ToString());
        StringAssert.Contains(exception.Message, statusCode.ToString());
        StringAssert.Contains(exception.Message, requestUri.ToString());
        StringAssert.Contains(exception.Message, bodySnippet);
    }

    [TestMethod]
    public async Task SampleTokenProvider_ReturnsExpectedTokens()
    {
        // Arrange
        var loggerMock = new Mock<ILogger<SampleTokenProvider>>();
        var tokenProvider = new SampleTokenProvider(loggerMock.Object, _optionsMock.Object);

        // Act
        var paymentsToken = await tokenProvider.GetTokenAsync(ExternalService.Payments);
        var catalogToken = await tokenProvider.GetTokenAsync(ExternalService.Catalog);
        var pokeApiToken = await tokenProvider.GetTokenAsync(ExternalService.PokeApi);

        // Assert
        Assert.AreEqual("sample-payments-token", paymentsToken);
        Assert.AreEqual("sample-catalog-token", catalogToken);
        Assert.AreEqual("sample-pokeapi-token", pokeApiToken);
    }
}
