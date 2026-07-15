# Weather API — Clean Architecture

A .NET 8 Web API that fetches real-time weather and air pollution data from OpenWeatherMap, built to demonstrate **Clean Architecture** and **CQRS** principles in a small, focused project.

## Overview

This project is a pass-through weather API: it takes a city name, calls OpenWeatherMap for current weather and air pollution data, maps the results into a clean DTO, and returns it. There's no database — the goal isn't the weather data itself, but demonstrating a properly layered, testable, maintainable architecture around an external API dependency.

## Architecture

The solution follows Clean Architecture (Onion/Hexagonal), with dependencies pointing strictly inward:
Presentation → Application → Domain
↑
Infrastructure

- **Domain** — Pure C#, zero dependencies. Core entities (`WeatherInfo`, `Pollutants`) and value objects (`Coordinates`).
- **Application** — CQRS with MediatR. Contains the `GetWeatherInfoQuery`/`GetWeatherInfoHandler`, the `IWeatherService` abstraction, validation behavior, and custom exceptions.
- **Infrastructure** — Implements `IWeatherService`, calling OpenWeatherMap's `/weather` and `/air_pollution` endpoints and mapping responses to domain entities.
- **Presentation** — ASP.NET Core Web API with Swagger, global exception-handling middleware, and a single controller.

## Features

- Clean separation of concerns across 4 layers
- CQRS pattern via MediatR
- Centralized error handling middleware (404 for not-found, 400 for invalid input, 500 for unexpected errors)
- Input validation on city names (length limits, Unicode-aware character rules supporting names like "São Paulo")
- API key stored securely via .NET User Secrets (not committed to source control)

## Tech Stack

| Component | Technology |
|---|---|
| Runtime | .NET 8.0 |
| Framework | ASP.NET Core Web API |
| Architecture | Clean Architecture + CQRS |
| Mediator | MediatR |
| API Docs | Swashbuckle / Swagger |
| External API | OpenWeatherMap |

## Getting Started

### Prerequisites
- .NET 8 SDK
- A free [OpenWeatherMap API key](https://openweathermap.org/api)

### Setup

1. Clone the repository:
```bash
   git clone https://github.com/Lodgoer/weather-api-clean-architecture.git
   cd weather-api-clean-architecture
```

2. Set your OpenWeatherMap API key using User Secrets (never commit it to `appsettings.json`):
```bash
   dotnet user-secrets init --project WeatherApi.Presentation
   dotnet user-secrets set "OpenWeather:ApiKey" "your-api-key-here" --project WeatherApi.Presentation
```

3. Run the API:
```bash
   dotnet run --project WeatherApi.Presentation
```

4. Open Swagger UI at `http://localhost:5098/swagger` to try it out.

## API Endpoint

**`GET /api/Weather/{cityName}`**

Returns current weather, humidity, wind speed, coordinates, air quality index (AQI), and pollutant concentrations for the given city.

**Example:**
GET /api/Weather/London

**Responses:**

| Status | Condition |
|---|---|
| `200 OK` | Valid city, weather data returned |
| `400 Bad Request` | City name is empty, too long, or contains invalid characters |
| `404 Not Found` | City name is valid but not recognized by OpenWeatherMap |
| `500 Internal Server Error` | Unexpected failure (e.g. upstream API timeout) |

### Validation rules for `cityName`
- Cannot be null, empty, or whitespace
- Maximum 100 characters
- Allowed characters: Unicode letters, spaces, hyphens, periods, apostrophes (supports names like "St. Louis" and "Xi'an")

## Project Structure
WeatherApi.Domain/           # Entities, value objects — no dependencies
WeatherApi.Application/      # CQRS queries/handlers, interfaces, validation, exceptions
WeatherApi.Infrastructure/   # OpenWeatherMap integration, external API models
WeatherApi.Presentation/     # Controllers, middleware, DI wiring, Swagger

## Roadmap

- [ ] Unit and integration tests (xUnit, Moq/NSubstitute, WebApplicationFactory)
- [ ] Resilience with Polly (retry/circuit breaker for the external API call)
- [ ] Response caching to reduce redundant upstream calls
- [ ] CI pipeline via GitHub Actions

## License

See [LICENSE](LICENSE) for details.
