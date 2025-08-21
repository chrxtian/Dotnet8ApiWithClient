# Dotnet8 API

A modern ASP.NET Core 8 Web API with comprehensive features for product management.

## Features

- **CRUD Operations**: Complete product management with Create, Read, Update, and Delete operations
- **Swagger Integration**: Interactive API documentation and testing interface
- **Health Checks**: Built-in health monitoring endpoints
- **Version Information**: API version and build information endpoint
- **Docker Support**: Containerized deployment with Docker and Docker Compose
- **Logging**: Structured logging with multiple providers
- **CORS Support**: Cross-Origin Resource Sharing configuration
- **Input Validation**: Comprehensive model validation with data annotations

## API Endpoints

### Products

- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update existing product
- `DELETE /api/products/{id}` - Delete product (soft delete)

### Health Checks

- `GET /health` - Basic health check
- `GET /api/health` - Simple health status
- `GET /api/health/detailed` - Detailed health information

### Version Information

- `GET /api/version` - Get API version and build information

## Getting Started

### Prerequisites

- .NET 8 SDK
- Docker Desktop (for containerized deployment)
- Visual Studio Code with C# extension

### Running Locally

1. **Clone and navigate to the project:**

   ```bash
   cd c:\Source\Dotnet8Api\Dotnet8Api.Api
   ```

2. **Restore dependencies:**

   ```bash
   dotnet restore
   ```

3. **Run the application:**

   ```bash
   dotnet run
   ```

4. **Access the API:**
   - Swagger UI: https://localhost:7154 (or http://localhost:5234)
   - API Base URL: https://localhost:7154/api

### Running with Docker

1. **Build and run using Docker Compose:**

   ```bash
   docker-compose up --build
   ```

2. **Access the application:**

   - API: http://localhost:8080
   - Swagger UI: http://localhost:8080

3. **Stop the application:**
   ```bash
   docker-compose down
   ```

## Project Structure

```
Dotnet8Api.Api/
├── Controllers/          # API Controllers
│   ├── ProductsController.cs
│   ├── HealthController.cs
│   └── VersionController.cs
├── Models/              # Domain Models
│   └── Product.cs
├── DTOs/                # Data Transfer Objects
│   ├── ProductDtos.cs
│   └── ApiVersionDto.cs
├── Services/            # Business Logic
│   ├── ProductService.cs
│   └── VersionService.cs
├── Data/                # Data Access Layer
│   └── ProductRepository.cs
├── Program.cs           # Application entry point
└── appsettings.json     # Configuration
```

## Sample Data

The API comes pre-loaded with sample products:

1. Laptop - $1,299.99
2. Wireless Mouse - $29.99
3. Mechanical Keyboard - $149.99

## Configuration

### Environment Variables

- `ASPNETCORE_ENVIRONMENT` - Environment name (Development, Production)
- `ASPNETCORE_URLS` - URLs the server should listen on

### Health Checks

- **Self Check**: Verifies the API is running
- **Memory Check**: Monitors memory usage (threshold: 1GB)

## Development

### Development Scripts

For convenience, use the provided development scripts:

**Windows (dev.bat):**

```bash
# Run the API in development mode
.\dev.bat run

# Build the project
.\dev.bat build

# Run all tests
.\dev.bat test

# Run unit tests only (excludes integration tests)
.\dev.bat test-unit

# Run integration tests only
.\dev.bat test-integration

# Run tests with verbose output
.\dev.bat test-verbose

# Clean build artifacts
.\dev.bat clean

# Docker commands
.\dev.bat docker-build
.\dev.bat docker-run
.\dev.bat docker-compose
```

**Linux/Mac (dev.sh):**

```bash
# Make executable (first time only)
chmod +x dev.sh

# Same commands as Windows but with ./dev.sh
./dev.sh run
./dev.sh test
./dev.sh test-unit
# ... etc
```

### Testing

The project includes comprehensive testing with both unit and integration tests:

- **Unit Tests**: Test individual components with mocked dependencies
- **Integration Tests**: Test complete API flows using real external services (PokeAPI)

The test project (`ExternalApiClient.Tests`) provides full coverage of the External API Client functionality.

### Adding New Features

1. Create models in the `Models` folder
2. Add DTOs in the `DTOs` folder
3. Implement business logic in `Services`
4. Create controllers in the `Controllers` folder
5. Register services in `Program.cs`

### Best Practices Implemented

- Dependency Injection
- Repository Pattern
- Service Layer Architecture
- Input Validation
- Error Handling
- Logging
- Health Monitoring
- API Documentation

## Docker Commands

```bash
# Build the image
docker build -t dotnet8api .

# Run the container
docker run -p 8080:8080 dotnet8api

# Using Docker Compose
docker-compose up -d          # Run in background
docker-compose logs           # View logs
docker-compose down           # Stop and remove containers
```

## Testing the API

### Using Swagger UI

1. Navigate to the root URL when running locally
2. Explore and test all endpoints interactively

### Using curl

```bash
# Get all products
curl -X GET "http://localhost:8080/api/products"

# Get health status
curl -X GET "http://localhost:8080/health"

# Create a new product
curl -X POST "http://localhost:8080/api/products" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "New Product",
    "description": "Product description",
    "price": 99.99,
    "stockQuantity": 100
  }'
```

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## License

This project is licensed under the MIT License.
