using Dotnet8Api.Api.ExternalApis;
using Dotnet8Api.Api.ExternalApis.DTOs;
using Dotnet8Api.Api.ExternalApis.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Dotnet8Api.Api.Controllers;

/// <summary>
/// Controller demonstrating external API integration capabilities.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ExternalApisController : ControllerBase
{
    private readonly IExternalApiDemoService _externalApiService;
    private readonly ILogger<ExternalApisController> _logger;

    public ExternalApisController(
        IExternalApiDemoService externalApiService,
        ILogger<ExternalApisController> logger)
    {
        _externalApiService = externalApiService;
        _logger = logger;
    }

    /// <summary>
    /// Gets a Pokemon by name from the PokeAPI.
    /// </summary>
    /// <param name="name">The Pokemon name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Pokemon details</returns>
    /// <response code="200">Returns the Pokemon details</response>
    /// <response code="404">Pokemon not found</response>
    /// <response code="500">External API error</response>
    [HttpGet("pokemon/{name}")]
    [ProducesResponseType(typeof(PokemonDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PokemonDto>> GetPokemon(
        string name,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var pokemon = await _externalApiService.GetPokemonAsync(name, cancellationToken);
            return Ok(pokemon);
        }
        catch (ExternalApiException ex) when (ex.StatusCode == 404)
        {
            _logger.LogWarning("Pokemon not found: {Name}", name);
            return NotFound($"Pokemon '{name}' not found");
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "External API error when getting Pokemon: {Name}", name);
            return StatusCode(500, "External service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error when getting Pokemon: {Name}", name);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /// <summary>
    /// Gets an ability by name from the PokeAPI.
    /// </summary>
    /// <param name="name">The ability name</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Ability details</returns>
    /// <response code="200">Returns the ability details</response>
    /// <response code="404">Ability not found</response>
    /// <response code="500">External API error</response>
    [HttpGet("abilities/{name}")]
    [ProducesResponseType(typeof(AbilityDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AbilityDto>> GetAbility(
        string name,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var ability = await _externalApiService.GetAbilityAsync(name, cancellationToken);
            return Ok(ability);
        }
        catch (ExternalApiException ex) when (ex.StatusCode == 404)
        {
            _logger.LogWarning("Ability not found: {Name}", name);
            return NotFound($"Ability '{name}' not found");
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "External API error when getting ability: {Name}", name);
            return StatusCode(500, "External service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error when getting ability: {Name}", name);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /// <summary>
    /// Creates a payment (demo - would normally integrate with real payment processor).
    /// </summary>
    /// <param name="request">Payment request details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Payment response</returns>
    /// <response code="200">Payment created successfully</response>
    /// <response code="400">Invalid payment request</response>
    /// <response code="500">Payment processing error</response>
    [HttpPost("payments")]
    [ProducesResponseType(typeof(PaymentResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PaymentResponse>> CreatePayment(
        [FromBody] PaymentRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Amount <= 0)
        {
            return BadRequest("Payment amount must be positive");
        }

        try
        {
            var response = await _externalApiService.CreatePaymentAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ExternalApiException ex) when (ex.StatusCode >= 400 && ex.StatusCode < 500)
        {
            _logger.LogWarning(ex, "Payment validation error for amount: {Amount}", request.Amount);
            return BadRequest("Payment request was rejected by the payment processor");
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "Payment processing error for amount: {Amount}", request.Amount);
            return StatusCode(500, "Payment service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during payment processing for amount: {Amount}", request.Amount);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /// <summary>
    /// Searches the catalog for items.
    /// </summary>
    /// <param name="query">Search query</param>
    /// <param name="category">Category filter</param>
    /// <param name="minPrice">Minimum price filter</param>
    /// <param name="maxPrice">Maximum price filter</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 20)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Search results</returns>
    /// <response code="200">Returns search results</response>
    /// <response code="500">Catalog service error</response>
    [HttpGet("catalog/search")]
    [ProducesResponseType(typeof(CatalogSearchResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CatalogSearchResponse>> SearchCatalog(
        [FromQuery] string? query = null,
        [FromQuery] string? category = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var request = new CatalogSearchRequest
        {
            Query = query,
            Category = category,
            MinPrice = minPrice,
            MaxPrice = maxPrice,
            Page = page,
            PageSize = pageSize
        };

        try
        {
            var response = await _externalApiService.SearchCatalogAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "Catalog search error for query: {Query}", query);
            return StatusCode(500, "Catalog service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during catalog search for query: {Query}", query);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /// <summary>
    /// Gets a catalog item by ID.
    /// </summary>
    /// <param name="id">The catalog item ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Catalog item details</returns>
    /// <response code="200">Returns the catalog item</response>
    /// <response code="404">Catalog item not found</response>
    /// <response code="500">Catalog service error</response>
    [HttpGet("catalog/items/{id}")]
    [ProducesResponseType(typeof(CatalogItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CatalogItem>> GetCatalogItem(
        string id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var item = await _externalApiService.GetCatalogItemAsync(id, cancellationToken);
            return Ok(item);
        }
        catch (ExternalApiException ex) when (ex.StatusCode == 404)
        {
            _logger.LogWarning("Catalog item not found: {Id}", id);
            return NotFound($"Catalog item '{id}' not found");
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "Catalog service error when getting item: {Id}", id);
            return StatusCode(500, "Catalog service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error when getting catalog item: {Id}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /// <summary>
    /// Updates a catalog item.
    /// </summary>
    /// <param name="id">The catalog item ID</param>
    /// <param name="item">Updated item details</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Updated catalog item</returns>
    /// <response code="200">Item updated successfully</response>
    /// <response code="404">Catalog item not found</response>
    /// <response code="500">Catalog service error</response>
    [HttpPut("catalog/items/{id}")]
    [ProducesResponseType(typeof(CatalogItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<CatalogItem>> UpdateCatalogItem(
        string id,
        [FromBody] CatalogItem item,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var updatedItem = await _externalApiService.UpdateCatalogItemAsync(id, item, cancellationToken);
            return Ok(updatedItem);
        }
        catch (ExternalApiException ex) when (ex.StatusCode == 404)
        {
            _logger.LogWarning("Catalog item not found for update: {Id}", id);
            return NotFound($"Catalog item '{id}' not found");
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "Catalog service error when updating item: {Id}", id);
            return StatusCode(500, "Catalog service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error when updating catalog item: {Id}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }

    /// <summary>
    /// Deletes a catalog item.
    /// </summary>
    /// <param name="id">The catalog item ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Success status</returns>
    /// <response code="204">Item deleted successfully</response>
    /// <response code="404">Catalog item not found</response>
    /// <response code="500">Catalog service error</response>
    [HttpDelete("catalog/items/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteCatalogItem(
        string id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var success = await _externalApiService.DeleteCatalogItemAsync(id, cancellationToken);

            if (success)
            {
                return NoContent();
            }

            _logger.LogWarning("Catalog item deletion was not successful: {Id}", id);
            return NotFound($"Catalog item '{id}' not found or could not be deleted");
        }
        catch (ExternalApiException ex) when (ex.StatusCode == 404)
        {
            _logger.LogWarning("Catalog item not found for deletion: {Id}", id);
            return NotFound($"Catalog item '{id}' not found");
        }
        catch (ExternalApiException ex)
        {
            _logger.LogError(ex, "Catalog service error when deleting item: {Id}", id);
            return StatusCode(500, "Catalog service temporarily unavailable");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error when deleting catalog item: {Id}", id);
            return StatusCode(500, "An unexpected error occurred");
        }
    }
}
