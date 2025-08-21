# Copilot Instructions for Dotnet8ApiWithClient

## Project Overview

- **Type:** ASP.NET Core 8 Web API for product management with external API integration capabilities
- **Key Features:** CRUD for products, health checks, version info, Docker support, Swagger UI, structured logging, CORS, model validation, and comprehensive external API client with resilience patterns
- **Architecture:**
  - **Controllers** (`Dotnet8Api.Api/Controllers/`): API endpoints for products, health, version, and external API demonstrations
  - **Services** (`Dotnet8Api.Api/Services/`): Business logic, injected via DI
  - **Repository** (`Dotnet8Api.Api/Data/ProductRepository.cs`): In-memory data access, repository pattern
  - **DTOs** (`Dotnet8Api.Api/DTOs/`): Data transfer objects for API contracts
  - **Models** (`Dotnet8Api.Api/Models/`): Domain models
  - **External APIs** (`Dotnet8Api.Api/ExternalApis/`): Complete external API client infrastructure with resilience patterns
  - **Configuration:** `Program.cs` wires up DI, logging, health checks, CORS, and external API clients

## External API Client Architecture

- **Interface:** `IApiClient` with generic methods (`GetAsync<T>`, `PostAsync<TReq,TRes>`, `PutAsync<TReq,TRes>`, `DeleteAsync<T>`)
- **Implementation:** `ApiClient` using `IHttpClientFactory` with service-based routing via `ExternalService` enum
- **Authentication:** Support for None, API Key, and Bearer token authentication per service via `ITokenProvider`
- **Resilience:** Polly integration with exponential retry (3 attempts), circuit breaker (5 failures = 30s break), and configurable timeouts
- **Configuration:** `ExternalApisOptions` loaded from `appsettings.json` with validation
- **Services Configured:** Payments (Stripe-like), Catalog (REST API), PokeApi (public API for testing)

## Developer Workflows

- **Build:** Use VS Code tasks or `dotnet build Dotnet8Api.Api/Dotnet8Api.Api.csproj`
- **Run (dev):** `dotnet run --project Dotnet8Api.Api/Dotnet8Api.Api.csproj` or VS Code `watch` task
- **Testing:**
  - Unit tests: `dotnet test --filter "TestCategory!=Integration"`
  - Integration tests: `dotnet test --filter "TestCategory=Integration"` (calls real PokéAPI)
  - All tests: `dotnet test`
- **Docker:**
  - Build: `docker build -t dotnet8api .`
  - Run: `docker run -p 8080:8080 dotnet8api`
  - Compose: `docker-compose up --build` (see `docker-compose.yml`)
- **API Testing:**
  - Swagger UI (default at `/swagger`)
  - External API demos at `/api/externals/*` endpoints
  - HTTP requests (see `api-tests.http`)
- **Health Checks:** `/health`, `/api/health`, `/api/health/detailed`
- **Version Info:** `/api/version`

## Project Conventions

- **Service Registration:** All services are registered in `Program.cs` using DI, including external API clients via `AddExternalApiClient()`
- **Repository Pattern:** All data access via `ProductRepository`
- **DTO Usage:** Controllers use DTOs for input/output, not domain models directly
- **External API Integration:** Use `IApiClient` injected into services, route calls by `ExternalService` enum
- **Authentication:** Configure per service in `appsettings.json`, use `ITokenProvider` for Bearer tokens
- **Resilience:** Built-in retry and circuit breaker policies via Polly
- **Validation:** Data annotations on DTOs; invalid input returns 400 with error details
- **Error Handling:** Centralized via ASP.NET Core middleware, external API errors mapped to `ExternalApiException`
- **Logging:** Configured in `Program.cs`, structured logging with EventIds for external API operations
- **Configuration:** External APIs configured in `appsettings.json` under `ExternalApis` section with validation
- **Testing:** Unit tests use Moq for mocking, integration tests call real APIs (marked with `[TestCategory("Integration")]`)

## Integration Points

- **Swagger:** Auto-generated docs, always available in dev
- **Docker:** All dependencies containerized; see `Dockerfile` and `docker-compose.yml`
- **Environment Config:** Use `appsettings.json` and `appsettings.Development.json` for config
- **External APIs:** Pre-configured for Payments (Stripe-like), Catalog (generic REST), and PokeApi (public testing API)
- **HttpClientFactory:** Named clients per service with automatic resilience policies
- **Polly Resilience:** Exponential retry, circuit breaker, and timeout policies

## Examples

- **Add a new endpoint:**
  1. Add method to appropriate service (e.g., `ProductService` or `ExternalApiDemoService`)
  2. Add action to controller
  3. Update DTOs if needed
- **Add a new service:**
  1. Implement in `Services/`
  2. Register in `Program.cs`
- **Add external API service:**
  1. Add new value to `ExternalService` enum
  2. Update `ExternalApisOptions.GetServiceOptions()` method
  3. Add configuration in `appsettings.json`
  4. Register named HttpClient in `ServiceCollectionExtensions.RegisterHttpClient()`
- **Call external API:**
  ```csharp
  var result = await _apiClient.GetAsync<ResponseDto>(
      ExternalService.ServiceName,
      "/api/endpoint",
      queryParams: new Dictionary<string, object?> { ["param"] = "value" },
      headers: new Dictionary<string, string> { ["X-Custom"] = "header" });
  ```

## Key Files

- `Dotnet8Api.Api/Controllers/ProductsController.cs` (CRUD logic)
- `Dotnet8Api.Api/Controllers/ExternalApisController.cs` (external API demos)
- `Dotnet8Api.Api/Services/ProductService.cs` (business logic)
- `Dotnet8Api.Api/ExternalApis/IApiClient.cs` (external API interface)
- `Dotnet8Api.Api/ExternalApis/ApiClient.cs` (external API implementation)
- `Dotnet8Api.Api/ExternalApis/ServiceCollectionExtensions.cs` (DI registration)
- `Dotnet8Api.Api/ExternalApis/Configuration/ExternalApisOptions.cs` (configuration)
- `Dotnet8Api.Api/Data/ProductRepository.cs` (data access)
- `Dotnet8Api.Api/DTOs/ProductDtos.cs` (API contracts)
- `Dotnet8Api.Api/Program.cs` (composition root)
- `ExternalApiClient.Tests/` (comprehensive test suite with unit and integration tests)
- `docker-compose.yml`, `Dockerfile` (containerization)

## Testing Strategy

- **Unit Tests:** Mock all dependencies (`IHttpClientFactory`, `ILogger`, `IOptionsMonitor`, `HttpMessageHandler`)
- **Integration Tests:** Call real PokéAPI to verify end-to-end functionality
- **Resilience Tests:** Verify retry behavior, circuit breaker, and error handling
- **Configuration Tests:** Validate settings and service registration

---

**For AI agents:**

- Prefer existing patterns and folder structure
- Use dependency injection for all new services
- Always use DTOs for API input/output
- Use `IApiClient` for external API calls with appropriate `ExternalService` enum values
- Follow resilience patterns with proper error handling
- Write unit tests with Moq, mark integration tests with `[TestCategory("Integration")]`
- Reference this file and `README.md` for project-specific guidance
