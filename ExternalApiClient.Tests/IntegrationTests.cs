using Dotnet8Api.Api.ExternalApis;
using Dotnet8Api.Api.ExternalApis.Configuration;
using Dotnet8Api.Api.ExternalApis.DTOs;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ExternalApiClient.Tests;

/// <summary>
/// Integration tests that call real external APIs.
/// These tests verify the complete end-to-end functionality.
/// </summary>
[TestClass]
public class IntegrationTests
{
    private static IHost? _host;
    private static IApiClient? _apiClient;

    [ClassInitialize]
    public static void ClassInitialize(TestContext context)
    {
        // Build configuration from test settings
        var configuration = new ConfigurationBuilder()
            .AddJsonFile("appsettings.Test.json", optional: false)
            .Build();

        // Create host with services
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(services =>
            {
                services.AddExternalApiClient(configuration);
            })
            .Build();

        _apiClient = _host.Services.GetRequiredService<IApiClient>();
    }

    [ClassCleanup]
    public static void ClassCleanup()
    {
        _host?.Dispose();
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetPokemonByName_ShouldReturnDitto()
    {
        // Arrange
        const string pokemonName = "ditto";

        // Act
        var pokemon = await _apiClient!.GetAsync<PokemonDto>(
            ExternalService.PokeApi,
            $"/pokemon/{pokemonName}");

        // Assert
        Assert.IsNotNull(pokemon);
        Assert.AreEqual(pokemonName, pokemon.Name);
        Assert.IsTrue(pokemon.Id > 0);
        Assert.IsTrue(pokemon.Height > 0);
        Assert.IsTrue(pokemon.Weight > 0);
        Assert.IsNotNull(pokemon.Abilities);
        Assert.IsTrue(pokemon.Abilities.Count > 0);

        // Verify the response contains expected data
        Console.WriteLine($"Pokemon: {pokemon.Name} (ID: {pokemon.Id})");
        Console.WriteLine($"Height: {pokemon.Height}, Weight: {pokemon.Weight}");
        Console.WriteLine($"Abilities: {string.Join(", ", pokemon.Abilities.Select(a => a.Ability.Name))}");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetPokemonAbilities_ShouldReturnNonEmpty()
    {
        // Arrange
        const string abilityName = "battle-armor";

        // Act
        var ability = await _apiClient!.GetAsync<AbilityDto>(
            ExternalService.PokeApi,
            $"/ability/{abilityName}");

        // Assert
        Assert.IsNotNull(ability);
        Assert.AreEqual(abilityName, ability.Name);
        Assert.IsTrue(ability.Id > 0);
        Assert.IsNotNull(ability.EffectEntries);


        Assert.IsTrue(ability.EffectEntries.Count > 0, $"Expected EffectEntries to have items, but count was {ability.EffectEntries.Count}");

        // Find English effect entry
        var englishEffect = ability.EffectEntries
            .FirstOrDefault(e => e.Language.Name == "en");

        Assert.IsNotNull(englishEffect);
        Assert.IsFalse(string.IsNullOrWhiteSpace(englishEffect.Effect));
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetPokemon_WithQueryParams_ShouldHandleUrlBuilding()
    {
        // Arrange
        var queryParams = new Dictionary<string, object?>
        {
            ["limit"] = 5,
            ["offset"] = 0
        };

        // Act
        var result = await _apiClient!.GetAsync<dynamic>(
            ExternalService.PokeApi,
            "/pokemon",
            queryParams: queryParams);

        // Assert
        Assert.IsNotNull(result);

        // The result should be a JSON object with results array
        Console.WriteLine($"Query result type: {result.GetType()}");
        Console.WriteLine($"Result content: {result}");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetPokemon_InvalidName_ShouldThrowExternalApiException()
    {
        // Arrange
        const string invalidPokemonName = "this-pokemon-does-not-exist-12345";

        // Act & Assert
        await Assert.ThrowsExceptionAsync<Dotnet8Api.Api.ExternalApis.Exceptions.ExternalApiException>(
            async () => await _apiClient!.GetAsync<PokemonDto>(
                ExternalService.PokeApi,
                $"/pokemon/{invalidPokemonName}"));
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetPokemon_WithCustomHeaders_ShouldIncludeHeaders()
    {
        // Arrange
        const string pokemonName = "pikachu";
        var customHeaders = new Dictionary<string, string>
        {
            ["X-Test-Header"] = "integration-test",
            ["X-Request-ID"] = Guid.NewGuid().ToString()
        };

        // Act
        var pokemon = await _apiClient!.GetAsync<PokemonDto>(
            ExternalService.PokeApi,
            $"/pokemon/{pokemonName}",
            headers: customHeaders);

        // Assert
        Assert.IsNotNull(pokemon);
        Assert.AreEqual(pokemonName, pokemon.Name);

        Console.WriteLine($"Successfully retrieved {pokemon.Name} with custom headers");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetMultiplePokemon_ConcurrentRequests_ShouldAllSucceed()
    {
        // Arrange
        var pokemonNames = new[] { "bulbasaur", "charmander", "squirtle" };

        // Act
        var tasks = pokemonNames.Select(name =>
            _apiClient!.GetAsync<PokemonDto>(
                ExternalService.PokeApi,
                $"/pokemon/{name}"));

        var results = await Task.WhenAll(tasks);

        // Assert
        Assert.AreEqual(pokemonNames.Length, results.Length);

        for (int i = 0; i < pokemonNames.Length; i++)
        {
            Assert.IsNotNull(results[i]);
            Assert.AreEqual(pokemonNames[i], results[i].Name);
            Console.WriteLine($"Retrieved: {results[i].Name} (ID: {results[i].Id})");
        }
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task GetPokemonTypes_ShouldReturnValidTypeData()
    {
        // Arrange
        const string typeName = "electric";

        // Act
        var typeData = await _apiClient!.GetAsync<dynamic>(
            ExternalService.PokeApi,
            $"/type/{typeName}");

        // Assert
        Assert.IsNotNull(typeData);
        Console.WriteLine($"Type data retrieved for: {typeName}");
        Console.WriteLine($"Type data: {typeData}");
    }

    [TestMethod]
    [TestCategory("Integration")]
    public async Task ApiClient_RespectTimeout_ShouldNotHangIndefinitely()
    {
        // Arrange
        using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

        // Act
        var startTime = DateTime.UtcNow;

        try
        {
            var pokemon = await _apiClient!.GetAsync<PokemonDto>(
                ExternalService.PokeApi,
                "/pokemon/ditto",
                cancellationToken: cts.Token);

            var elapsed = DateTime.UtcNow - startTime;

            // Assert
            Assert.IsNotNull(pokemon);
            Assert.IsTrue(elapsed < TimeSpan.FromSeconds(25), $"Request took too long: {elapsed}");

            Console.WriteLine($"Request completed in: {elapsed.TotalMilliseconds}ms");
        }
        catch (OperationCanceledException)
        {
            var elapsed = DateTime.UtcNow - startTime;
            Assert.Fail($"Request was cancelled after {elapsed.TotalSeconds} seconds");
        }
    }
}
