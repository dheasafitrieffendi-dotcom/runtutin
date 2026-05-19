# Personal Project

A clean architecture ASP.NET Core 8 Web API.

## Architecture

This project follows Clean Architecture principles:

- **API** — Presentation layer (controllers, middleware, filters, Swagger)
- **Application** — Business logic (use cases, DTOs, interfaces, validators)
- **Domain** — Core domain (entities, value objects, enums, constants)
- **Infrastructure** — Data access, identity, external services, file storage

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

### Run with Docker

```bash
docker-compose up --build
```

API will be available at `http://localhost:5000`.

### Run locally

```bash
cd src/API
dotnet run
```

## Project Structure

```
src/
├── API/               # Presentation layer
├── Application/       # Application layer
├── Domain/            # Domain layer
└── Infrastructure/    # Infrastructure layer
    ├── Persistence/   # EF Core DbContext, repositories, migrations
    ├── Identity/      # Authentication & authorization
    ├── ExternalServices/
    ├── FileStorage/
    └── DependencyInjection/

tests/
├── UnitTests/
├── IntegrationTests/
└── FunctionalTests/
```

## Build

```bash
dotnet build personal-project.sln
```

## Test

```bash
dotnet test personal-project.sln
```
