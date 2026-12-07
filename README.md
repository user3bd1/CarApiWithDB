# Car API with Database

An **ASP.NET Core minimal API** for managing car brands, models and specifications, backed by **Entity Framework Core** and **SQLite**. The data model is hierarchical: a brand has models, and each model has specifications (engine type, horsepower, top speed, fuel economy and price).

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/GetCar` | List all car brands with their models and specifications |
| `GET` | `/GetCar/{id}` | Get one brand by id (404 when not found) |
| `POST` | `/AddCar` | Add a new car brand |
| `POST` | `/AddModel/{id}` | Add a model to a brand |
| `PUT` | `/UpdateModel/{id}/{idmodel}` | Update a model and its specifications |
| `DELETE` | `/DeleteModel/{id}/{idmodel}` | Delete a model from a brand |

Interactive documentation is available through Swagger UI in development (`/swagger`).

Example request:

```http
POST /AddCar
Content-Type: application/json

{
  "brand": "Example Motors",
  "allcarmodel": [
    {
      "model": "Roadster",
      "image": "https://example.com/roadster.jpg",
      "carspecifications": [
        {
          "engine_type": "Petrol",
          "horsepower": 320,
          "top_speed_mph": 155,
          "fuel_economy_mpg": 28,
          "price_usd": 45000
        }
      ]
    }
  ]
}
```

## Tech stack

- C# · ASP.NET Core minimal APIs
- Entity Framework Core · SQLite (`Carbrands.db`)
- Swagger / OpenAPI (`Swashbuckle`)

## Run locally

### Prerequisites

- .NET SDK (version matching `CarApiDatabase.csproj`)

```bash
dotnet restore
dotnet run
```

Then open the Swagger UI URL shown in the console to try the endpoints.

### Database

The connection string (`Carbrands`) falls back to `Data Source=Carbrands.db`. EF Core migrations live in `Migrations/`:

```bash
dotnet ef database update
```

A sample SQLite database (`Carbrands.db`) is included so the API can be explored immediately; migrations can recreate the schema from scratch.

## Project structure

```text
Program.cs     Minimal API endpoints and service setup
Models/        Carbrand, Carmodel, CarSpecifications, DbContext
Migrations/    EF Core migrations
Properties/    Launch settings
```

## Future work

- RESTful route naming (`/api/cars`, `/api/cars/{id}/models`) with DTOs and validation
- Authentication for write endpoints
- Integration tests for the CRUD endpoints
