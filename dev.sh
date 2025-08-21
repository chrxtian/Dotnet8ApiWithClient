#!/bin/bash

# Development scripts for Dotnet8 API

case "$1" in
    "run")
        echo "Starting the API in development mode..."
        cd Dotnet8Api.Api
        dotnet run
        ;;
    "build")
        echo "Building the API..."
        cd Dotnet8Api.Api
        dotnet build
        ;;
    "test")
        echo "Running all tests..."
        dotnet test
        ;;
    "test-unit")
        echo "Running unit tests only..."
        dotnet test --filter "TestCategory!=Integration"
        ;;
    "test-integration")
        echo "Running integration tests only..."
        dotnet test --filter "TestCategory=Integration"
        ;;
    "test-verbose")
        echo "Running tests with verbose output..."
        dotnet test --logger console --verbosity normal
        ;;
    "docker-build")
        echo "Building Docker image..."
        docker build -t dotnet8api .
        ;;
    "docker-run")
        echo "Running with Docker..."
        docker run -p 8080:8080 dotnet8api
        ;;
    "docker-compose")
        echo "Running with Docker Compose..."
        docker-compose up --build
        ;;
    "clean")
        echo "Cleaning build artifacts..."
        cd Dotnet8Api.Api
        dotnet clean
        ;;
    *)
        echo "Usage: $0 {run|build|test|test-unit|test-integration|test-verbose|docker-build|docker-run|docker-compose|clean}"
        echo ""
        echo "Commands:"
        echo "  run               - Run the API in development mode"
        echo "  build             - Build the API"
        echo "  test              - Run all tests"
        echo "  test-unit         - Run unit tests only"
        echo "  test-integration  - Run integration tests only"
        echo "  test-verbose      - Run tests with verbose output"
        echo "  docker-build      - Build Docker image"
        echo "  docker-run        - Run with Docker"
        echo "  docker-compose    - Run with Docker Compose"
        echo "  clean             - Clean build artifacts"
        exit 1
        ;;
esac
