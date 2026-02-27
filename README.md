# TrailBlaze Companies API

![Company](https://media3.giphy.com/media/v1.Y2lkPTc5MGI3NjExcnloajBoNjJ5ajFidzB2b2R0MzJwcnlld2hsZzhzeXYwdG5kZzZxaSZlcD12MV9pbnRlcm5hbF9naWZfYnlfaWQmY3Q9Zw/l41YfsMeWbVPC5XPy/giphy.gif)

A microservice for managing company profiles in the TrailBlaze ecosystem — a student-company matching platform. Built with event sourcing, CQRS, and an event-driven architecture using Kafka.

## Architecture

The solution is split into four projects:

| Project | Description |
|---------|-------------|
| **Company.API** | ASP.NET Core Web API with REST endpoints |
| **company.Infrastructure** | Data access layer (EF Core + Marten) |
| **company.Shared** | Domain models, events, and shared extensions |
| **company.EventDispatcher** | Background service that publishes outbox events to Kafka |
| **company.Subscriber** | Kafka consumer for incoming domain events |
| **company.Tests** | Integration and unit tests (xUnit) |

## Tech Stack

- **.NET 10** / ASP.NET Core
- **PostgreSQL** — primary database
- **Marten** — event sourcing & document storage on PostgreSQL
- **Entity Framework Core** — relational data access & migrations
- **Kafka** (via Dafda) — async messaging with outbox pattern
- **OpenTelemetry** — distributed tracing (OTLP exporter)
- **Serilog** — structured logging (Console, Grafana Loki, PostgreSQL)
- **Scalar** — API documentation UI

## API Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| `PUT` | `/company` | Create a new company |
| `GET` | `/company/Get/{id}` | Get company by ID |
| `PUT` | `/company/update/{id}` | Update general information |
| `PUT` | `/company/update/paymentinformation/{id}` | Update payment details |
| `PUT` | `/company/update/requirements/{id}` | Update student requirements |
| `DELETE` | `/company/delete/{id}` | Delete a company |

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Run Locally

1. Start the infrastructure and services:

```bash
docker compose up --build
```

2. The API will be available at `http://localhost:7147`
3. API docs are served at `/scalar/v1`

### Run Tests

Docker Compose must be running before executing tests.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Production'
dotnet test company.Tests\company.Tests.csproj
```

## Event-Driven Design

The service uses the **outbox pattern** for reliable event publishing:

1. Domain events are persisted via Marten's event store
2. Events are written to an outbox table
3. The `EventDispatcher` polls the outbox every 10 seconds and publishes to Kafka
4. The `Subscriber` consumes events from other services (e.g., student-company connections)

**Kafka Topics:** `company-dev`, `employee-dev`

## Observability

- **Tracing:** OpenTelemetry with ASP.NET Core, HTTP, and Npgsql instrumentation → OTLP collector
- **Logging:** Serilog → Console, Grafana Loki, PostgreSQL
- **Metrics:** Prometheus (beta)

## CI/CD

GitHub Actions pipeline (`.github/workflows/Pull-Request.yml`) runs on push to `main` and on pull requests:

1. Restore & build
2. Start Docker Compose services
3. Apply EF Core migrations
4. Run tests and publish results to the PR 

## Access Scalar
can be done easily while Traefik is running through: http://localhost/company/scalar/ 
if there is trouble with updating the database via Database-update specifically if you get this error: Unable to create a 'DbContext' of type 'CompanyDbContext'. The exception 'Could not load file or assembly 'C:\Users\The Holocron\source\repos\TrailBlaze-Companies.Api\Company.API\Company.API\bin\Debug\net10.0\company.Shared.dll'. En politik for programkontrol har blokeret denne fil. (0x800711C7)' was thrown while attempting to create an instance. For the different patterns supported at design time, see https://go.microsoft.com/fwlink/?linkid=851728 it is because the company.shared dll needs to be unblocked.
