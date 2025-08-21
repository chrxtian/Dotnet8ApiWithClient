using System.Text.Json.Serialization;

namespace Dotnet8Api.Api.ExternalApis.DTOs;

/// <summary>
/// Pokemon data structure from PokeAPI
/// </summary>
public class PokemonDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Height { get; set; }
    public int Weight { get; set; }
    public List<PokemonAbilitySlot> Abilities { get; set; } = new();
    public List<PokemonTypeSlot> Types { get; set; } = new();
    public PokemonSprites? Sprites { get; set; }
}

public class PokemonAbilitySlot
{
    [JsonPropertyName("is_hidden")]
    public bool IsHidden { get; set; }
    public int Slot { get; set; }
    public NamedApiResource Ability { get; set; } = new();
}

public class PokemonTypeSlot
{
    public int Slot { get; set; }
    public NamedApiResource Type { get; set; } = new();
}

public class PokemonSprites
{
    [JsonPropertyName("front_default")]
    public string? FrontDefault { get; set; }
    [JsonPropertyName("back_default")]
    public string? BackDefault { get; set; }
}

public class NamedApiResource
{
    public string Name { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

/// <summary>
/// Ability details from PokeAPI
/// </summary>
public class AbilityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("is_main_series")]
    public bool IsMainSeries { get; set; }
    [JsonPropertyName("effect_entries")]
    public List<AbilityEffectEntry> EffectEntries { get; set; } = new();
    [JsonPropertyName("flavor_text_entries")]
    public List<AbilityFlavorTextEntry> FlavorTextEntries { get; set; } = new();
}

public class AbilityEffectEntry
{
    public string Effect { get; set; } = string.Empty;
    [JsonPropertyName("short_effect")]
    public string ShortEffect { get; set; } = string.Empty;
    public NamedApiResource Language { get; set; } = new();
}

public class AbilityFlavorTextEntry
{
    [JsonPropertyName("flavor_text")]
    public string FlavorText { get; set; } = string.Empty;
    public NamedApiResource Language { get; set; } = new();
    [JsonPropertyName("version_group")]
    public NamedApiResource VersionGroup { get; set; } = new();
}

/// <summary>
/// Sample payment request for Payments API
/// </summary>
public class PaymentRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Source { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public Dictionary<string, string> Metadata { get; set; } = new();
}

/// <summary>
/// Sample payment response from Payments API
/// </summary>
public class PaymentResponse
{
    public string Id { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime Created { get; set; }
    public Dictionary<string, string> Metadata { get; set; } = new();
}

/// <summary>
/// Sample catalog item from Catalog API
/// </summary>
public class CatalogItem
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Category { get; set; } = string.Empty;
    public List<string> Tags { get; set; } = new();
    public DateTime LastUpdated { get; set; }
}

/// <summary>
/// Catalog search request
/// </summary>
public class CatalogSearchRequest
{
    public string? Query { get; set; }
    public string? Category { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

/// <summary>
/// Catalog search response
/// </summary>
public class CatalogSearchResponse
{
    public List<CatalogItem> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
