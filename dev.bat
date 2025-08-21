@echo off

REM Development scripts for Dotnet8 API

if "%1"=="run" (
    echo Starting the API in development mode...
    cd Dotnet8Api.Api
    dotnet run
    goto end
)

if "%1"=="build" (
    echo Building the API...
    cd Dotnet8Api.Api
    dotnet build
    goto end
)

if "%1"=="test" (
    echo Running all tests...
    dotnet test
    goto end
)

if "%1"=="test-unit" (
    echo Running unit tests only...
    dotnet test --filter "TestCategory!=Integration"
    goto end
)

if "%1"=="test-integration" (
    echo Running integration tests only...
    dotnet test --filter "TestCategory=Integration"
    goto end
)

if "%1"=="test-verbose" (
    echo Running tests with verbose output...
    dotnet test --logger console --verbosity normal
    goto end
)

if "%1"=="docker-build" (
    echo Building Docker image...
    docker build -t dotnet8api .
    goto end
)

if "%1"=="docker-run" (
    echo Running with Docker...
    docker run -p 8080:8080 dotnet8api
    goto end
)

if "%1"=="docker-compose" (
    echo Running with Docker Compose...
    docker-compose up --build
    goto end
)

if "%1"=="clean" (
    echo Cleaning build artifacts...
    cd Dotnet8Api.Api
    dotnet clean
    goto end
)

echo Usage: %0 {run^|build^|test^|test-unit^|test-integration^|test-verbose^|docker-build^|docker-run^|docker-compose^|clean}
echo.
echo Commands:
echo   run               - Run the API in development mode
echo   build             - Build the API
echo   test              - Run all tests
echo   test-unit         - Run unit tests only
echo   test-integration  - Run integration tests only
echo   test-verbose      - Run tests with verbose output
echo   docker-build      - Build Docker image
echo   docker-run        - Run with Docker
echo   docker-compose    - Run with Docker Compose
echo   clean             - Clean build artifacts

:end
