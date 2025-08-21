using Dotnet8Api.Api.ExternalApis;
using Dotnet8Api.Api.ExternalApis.Authentication;
using Dotnet8Api.Api.ExternalApis.Configuration;
using Dotnet8Api.Api.ExternalApis.DTOs;
using Dotnet8Api.Api.ExternalApis.Exceptions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Moq.Protected;
using System.Net;
using System.Text;
using System.Text.Json;

namespace ExternalApiClient.Tests;

[TestClass]
public class ApiClientUnitTests
{
    private Mock<IHttpClientFactory> _httpClientFactoryMock = null!;
    private Mock<ILogger<ApiClient>> _loggerMock = null!;
    private Mock<IOptionsMonitor<ExternalApisOptions>> _optionsMock = null!;
    private Mock<ITokenProvider> _tokenProviderMock = null!;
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
        _tokenProviderMock = new Mock<ITokenProvider>();
        _httpMessageHandlerMock = new Mock<HttpMessageHandler>();

        _options = new ExternalApisOptions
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
                ApiKeyValue = "Bearer sk_test_key"
            },
            Catalog = new ExternalApiServiceOptions
            {
                BaseUrl = "https://api.catalog.com",
                TimeoutSeconds = 30,
                AuthType = AuthType.Bearer,
                BearerTokenScope = "catalog.read"
            }
        };

        _optionsMock.Setup(x => x.CurrentValue).Returns(_options);

        _httpClient = new HttpClient(_httpMessageHandlerMock.Object);
        _httpClientFactoryMock.Setup(x => x.CreateClient(It.IsAny<string>()))
            .Returns(_httpClient);

        _apiClient = new ApiClient(
            _httpClientFactoryMock.Object,
            _loggerMock.Object,
            _optionsMock.Object,
            _tokenProviderMock.Object);
    }

    [TestCleanup]
    public void Cleanup()
    {
        _httpClient?.Dispose();
    }

    [TestMethod]
    public void GetServiceOptions_ValidService_ReturnsCorrectConfiguration()
    {
        // Act
        var pokeApiOptions = _options.GetServiceOptions(ExternalService.PokeApi);
        var paymentsOptions = _options.GetServiceOptions(ExternalService.Payments);
        var catalogOptions = _options.GetServiceOptions(ExternalService.Catalog);

        // Assert
        Assert.AreEqual("https://pokeapi.co/api/v2", pokeApiOptions.BaseUrl);
        Assert.AreEqual(AuthType.None, pokeApiOptions.AuthType);

        Assert.AreEqual("https://api.stripe.com", paymentsOptions.BaseUrl);
        Assert.AreEqual(AuthType.ApiKey, paymentsOptions.AuthType);
        Assert.AreEqual("Authorization", paymentsOptions.ApiKeyHeaderName);

        Assert.AreEqual("https://api.catalog.com", catalogOptions.BaseUrl);
        Assert.AreEqual(AuthType.Bearer, catalogOptions.AuthType);
    }

    [TestMethod]
    public async Task GetAsync_SuccessfulResponse_ReturnsDeserializedObject()
    {
        // Arrange
        var expectedPokemon = new PokemonDto
        {
            Id = 1,
            Name = "ditto",
            Height = 3,
            Weight = 40
        };

        var jsonResponse = JsonSerializer.Serialize(expectedPokemon);
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(httpResponse);

        // Act
        var result = await _apiClient.GetAsync<PokemonDto>(
            ExternalService.PokeApi,
            "/pokemon/ditto");

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedPokemon.Id, result.Id);
        Assert.AreEqual(expectedPokemon.Name, result.Name);
        Assert.AreEqual(expectedPokemon.Height, result.Height);
        Assert.AreEqual(expectedPokemon.Weight, result.Weight);
    }

    [TestMethod]
    public async Task GetAsync_WithQueryParams_BuildsCorrectUri()
    {
        // Arrange
        HttpRequestMessage? capturedRequest = null;
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(httpResponse);

        var queryParams = new Dictionary<string, object?>
        {
            ["search"] = "ditto",
            ["limit"] = 10,
            ["offset"] = 0
        };

        // Act
        await _apiClient.GetAsync<object>(
            ExternalService.PokeApi,
            "/pokemon",
            queryParams: queryParams);

        // Assert
        Assert.IsNotNull(capturedRequest);
        var uri = capturedRequest.RequestUri!.ToString();
        Assert.IsTrue(uri.Contains("search=ditto"));
        Assert.IsTrue(uri.Contains("limit=10"));
        Assert.IsTrue(uri.Contains("offset=0"));
    }

    [TestMethod]
    public async Task GetAsync_WithApiKeyAuth_AddsCorrectHeader()
    {
        // Arrange
        HttpRequestMessage? capturedRequest = null;
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(httpResponse);

        // Act
        await _apiClient.GetAsync<object>(
            ExternalService.Payments,
            "/charges");

        // Assert
        Assert.IsNotNull(capturedRequest);
        Assert.IsTrue(capturedRequest.Headers.Contains("Authorization"));
        var authHeader = capturedRequest.Headers.GetValues("Authorization").First();
        Assert.AreEqual("Bearer sk_test_key", authHeader);
    }

    [TestMethod]
    public async Task GetAsync_WithBearerAuth_CallsTokenProvider()
    {
        // Arrange
        const string expectedToken = "test-bearer-token";
        _tokenProviderMock.Setup(x => x.GetTokenAsync(ExternalService.Catalog, It.IsAny<CancellationToken>()))
            .ReturnsAsync(expectedToken);

        HttpRequestMessage? capturedRequest = null;
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(httpResponse);

        // Act
        await _apiClient.GetAsync<object>(
            ExternalService.Catalog,
            "/items");

        // Assert
        _tokenProviderMock.Verify(x => x.GetTokenAsync(ExternalService.Catalog, It.IsAny<CancellationToken>()), Times.Once);
        Assert.IsNotNull(capturedRequest);
        Assert.IsNotNull(capturedRequest.Headers.Authorization);
        Assert.AreEqual("Bearer", capturedRequest.Headers.Authorization.Scheme);
        Assert.AreEqual(expectedToken, capturedRequest.Headers.Authorization.Parameter);
    }

    [TestMethod]
    public async Task PostAsync_SuccessfulResponse_SerializesRequestAndDeserializesResponse()
    {
        // Arrange
        var request = new PaymentRequest
        {
            Amount = 100.50m,
            Currency = "USD",
            Description = "Test payment"
        };

        var expectedResponse = new PaymentResponse
        {
            Id = "ch_test123",
            Amount = 100.50m,
            Currency = "USD",
            Status = "succeeded"
        };

        HttpRequestMessage? capturedRequest = null;
        var jsonResponse = JsonSerializer.Serialize(expectedResponse);
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((req, _) => capturedRequest = req)
            .ReturnsAsync(httpResponse);

        // Act
        var result = await _apiClient.PostAsync<PaymentRequest, PaymentResponse>(
            ExternalService.Payments,
            "/charges",
            request);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(expectedResponse.Id, result.Id);
        Assert.AreEqual(expectedResponse.Amount, result.Amount);
        Assert.AreEqual(expectedResponse.Status, result.Status);

        // Verify request was serialized correctly
        Assert.IsNotNull(capturedRequest);
        Assert.IsNotNull(capturedRequest.Content);
        Assert.AreEqual("application/json", capturedRequest.Content.Headers.ContentType?.MediaType);
    }

    [TestMethod]
    [ExpectedException(typeof(ExternalApiException))]
    public async Task GetAsync_HttpErrorResponse_ThrowsExternalApiException()
    {
        // Arrange
        var httpResponse = new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            Content = new StringContent("Pokemon not found", Encoding.UTF8, "text/plain"),
            ReasonPhrase = "Not Found"
        };
        httpResponse.RequestMessage = new HttpRequestMessage(HttpMethod.Get, "https://pokeapi.co/api/v2/pokemon/invalid");

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(httpResponse);

        // Act & Assert
        try
        {
            await _apiClient.GetAsync<PokemonDto>(
                ExternalService.PokeApi,
                "/pokemon/invalid");
        }
        catch (ExternalApiException ex)
        {
            Assert.AreEqual(ExternalService.PokeApi, ex.Service);
            Assert.AreEqual(404, ex.StatusCode);
            Assert.AreEqual("Not Found", ex.ReasonPhrase);
            Assert.AreEqual("Pokemon not found", ex.BodySnippet);
            throw;
        }
    }

    [TestMethod]
    public async Task GetAsync_WithCustomHeaders_AddsHeadersToRequest()
    {
        // Arrange
        HttpRequestMessage? capturedRequest = null;
        var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{}", Encoding.UTF8, "application/json")
        };

        _httpMessageHandlerMock.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .Callback<HttpRequestMessage, CancellationToken>((request, _) => capturedRequest = request)
            .ReturnsAsync(httpResponse);

        var customHeaders = new Dictionary<string, string>
        {
            ["X-Custom-Header"] = "custom-value",
            ["X-Request-ID"] = "req-123"
        };

        // Act
        await _apiClient.GetAsync<object>(
            ExternalService.PokeApi,
            "/pokemon/ditto",
            headers: customHeaders);

        // Assert
        Assert.IsNotNull(capturedRequest);
        Assert.IsTrue(capturedRequest.Headers.Contains("X-Custom-Header"));
        Assert.IsTrue(capturedRequest.Headers.Contains("X-Request-ID"));
        Assert.AreEqual("custom-value", capturedRequest.Headers.GetValues("X-Custom-Header").First());
        Assert.AreEqual("req-123", capturedRequest.Headers.GetValues("X-Request-ID").First());
    }

    [TestMethod]
    public void ExternalApisOptions_Validate_ValidConfiguration_DoesNotThrow()
    {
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
                AuthType = AuthType.None
            },
            Catalog = new ExternalApiServiceOptions
            {
                BaseUrl = "https://api.catalog.com",
                TimeoutSeconds = 30,
                AuthType = AuthType.None
            }
        };

        // Act & Assert - should not throw
        validOptions.Validate();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExternalApisOptions_Validate_MissingBaseUrl_ThrowsException()
    {
        // Arrange
        var invalidOptions = new ExternalApisOptions
        {
            PokeApi = new ExternalApiServiceOptions
            {
                BaseUrl = "", // Invalid: empty base URL
                TimeoutSeconds = 30,
                AuthType = AuthType.None
            }
        };

        // Act & Assert
        invalidOptions.Validate();
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public void ExternalApisOptions_Validate_ApiKeyAuthMissingHeader_ThrowsException()
    {
        // Arrange
        var invalidOptions = new ExternalApisOptions
        {
            Payments = new ExternalApiServiceOptions
            {
                BaseUrl = "https://api.stripe.com",
                TimeoutSeconds = 30,
                AuthType = AuthType.ApiKey,
                // Missing ApiKeyHeaderName and ApiKeyValue
            }
        };

        // Act & Assert
        invalidOptions.Validate();
    }
}
