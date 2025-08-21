using Dotnet8Api.Api.ExternalApis.DTOs;

namespace Dotnet8Api.Api.ExternalApis;

/// <summary>
/// Service that demonstrates using the IApiClient to call different external services.
/// </summary>
public interface IExternalApiDemoService
{
    /// <summary>
    /// Gets a Pokemon by name from PokeAPI
    /// </summary>
    Task<PokemonDto?> GetPokemonAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets ability details from PokeAPI
    /// </summary>
    Task<AbilityDto?> GetAbilityAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a payment using the Payments API (demo)
    /// </summary>
    Task<PaymentResponse?> CreatePaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Searches the catalog using the Catalog API (demo)
    /// </summary>
    Task<CatalogSearchResponse?> SearchCatalogAsync(CatalogSearchRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a catalog item by ID
    /// </summary>
    Task<CatalogItem?> GetCatalogItemAsync(string itemId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a catalog item
    /// </summary>
    Task<CatalogItem?> UpdateCatalogItemAsync(string itemId, CatalogItem item, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a catalog item
    /// </summary>
    Task<bool> DeleteCatalogItemAsync(string itemId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Implementation of the external API demo service.
/// </summary>
public class ExternalApiDemoService : IExternalApiDemoService
{
    private readonly IApiClient _apiClient;
    private readonly ILogger<ExternalApiDemoService> _logger;

    public ExternalApiDemoService(
        IApiClient apiClient,
        ILogger<ExternalApiDemoService> logger)
    {
        _apiClient = apiClient;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<PokemonDto?> GetPokemonAsync(string name, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting Pokemon: {Name}", name);

        try
        {
            var pokemon = await _apiClient.GetAsync<PokemonDto>(
                ExternalService.PokeApi,
                $"/pokemon/{name.ToLowerInvariant()}",
                cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully retrieved Pokemon: {Name} (ID: {Id})", pokemon.Name, pokemon.Id);
            return pokemon;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get Pokemon: {Name}", name);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<AbilityDto?> GetAbilityAsync(string name, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting ability: {Name}", name);

        try
        {
            var ability = await _apiClient.GetAsync<AbilityDto>(
                ExternalService.PokeApi,
                $"/ability/{name.ToLowerInvariant()}",
                cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully retrieved ability: {Name} (ID: {Id})", ability.Name, ability.Id);
            return ability;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get ability: {Name}", name);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<PaymentResponse?> CreatePaymentAsync(PaymentRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating payment for amount: {Amount} {Currency}", request.Amount, request.Currency);

        try
        {
            // Note: This would normally go to a real payments API
            // For demo purposes, we're using a placeholder endpoint
            var response = await _apiClient.PostAsync<PaymentRequest, PaymentResponse>(
                ExternalService.Payments,
                "/v1/charges",
                request,
                headers: new Dictionary<string, string>
                {
                    ["Idempotency-Key"] = Guid.NewGuid().ToString()
                },
                cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully created payment: {PaymentId}", response.Id);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create payment for amount: {Amount} {Currency}", request.Amount, request.Currency);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<CatalogSearchResponse?> SearchCatalogAsync(CatalogSearchRequest request, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Searching catalog with query: {Query}", request.Query);

        try
        {
            var queryParams = new Dictionary<string, object?>
            {
                ["q"] = request.Query,
                ["category"] = request.Category,
                ["minPrice"] = request.MinPrice,
                ["maxPrice"] = request.MaxPrice,
                ["page"] = request.Page,
                ["pageSize"] = request.PageSize
            };

            var response = await _apiClient.GetAsync<CatalogSearchResponse>(
                ExternalService.Catalog,
                "/v1/search",
                queryParams: queryParams,
                cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully searched catalog: {TotalCount} items found", response.TotalCount);
            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to search catalog with query: {Query}", request.Query);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<CatalogItem?> GetCatalogItemAsync(string itemId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting catalog item: {ItemId}", itemId);

        try
        {
            var item = await _apiClient.GetAsync<CatalogItem>(
                ExternalService.Catalog,
                $"/v1/items/{itemId}",
                cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully retrieved catalog item: {ItemId} - {Name}", item.Id, item.Name);
            return item;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get catalog item: {ItemId}", itemId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<CatalogItem?> UpdateCatalogItemAsync(string itemId, CatalogItem item, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating catalog item: {ItemId}", itemId);

        try
        {
            var updatedItem = await _apiClient.PutAsync<CatalogItem, CatalogItem>(
                ExternalService.Catalog,
                $"/v1/items/{itemId}",
                item,
                headers: new Dictionary<string, string>
                {
                    ["If-Match"] = "\"current-etag\""
                },
                cancellationToken: cancellationToken);

            _logger.LogInformation("Successfully updated catalog item: {ItemId}", updatedItem.Id);
            return updatedItem;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update catalog item: {ItemId}", itemId);
            throw;
        }
    }

    /// <inheritdoc />
    public async Task<bool> DeleteCatalogItemAsync(string itemId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting catalog item: {ItemId}", itemId);

        try
        {
            // For demonstration, we'll use a response that indicates success/failure
            var response = await _apiClient.DeleteAsync<Dictionary<string, object>>(
                ExternalService.Catalog,
                $"/v1/items/{itemId}",
                headers: new Dictionary<string, string>
                {
                    ["X-Force-Delete"] = "true"
                },
                cancellationToken: cancellationToken);

            var success = response.TryGetValue("success", out var successValue) &&
                          successValue is bool isSuccess && isSuccess;

            _logger.LogInformation("Catalog item deletion result for {ItemId}: {Success}", itemId, success);
            return success;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete catalog item: {ItemId}", itemId);
            throw;
        }
    }
}
