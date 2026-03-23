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
Before you do this it is necessary to create a .env file that looks like this:
GITHUB_TOKEN=your_GithubToken 
where your_githubtoken is replaced with a github token.

1. Start the infrastructure and services:

```bash
docker compose up --build
```

2. The API will be available at `http://localhost:7147`
3. API docs are served at `/scalar/v1`

### Run Tests

Docker Desktop must be running before executing tests.

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Production'
dotnet test company.Tests\company.Tests.csproj
```
#### Test Suites

The test project contains two suites, both using xUnit and Testcontainers:

**`ApiTests` — HTTP integration tests** (`[Collection("integration")]`)

These spin up the full API via `ApiClassFixture` and exercise the REST layer end-to-end against a real PostgreSQL instance. Each test cleans up Marten event and document stores via `CleanupAsync` to ensure isolation.

| Test | Description |
|------|-------------|
| `ShouldCreateCompanyAndReturnIt` | `PUT /Company/company` returns 200 and a valid `CompanyCreated` event |
| `ShouldDeleteCreatedCompanyAndReturnIt` | Creates then deletes a company; asserts `CompanyDeleted` is returned |
| `ShouldCreateCompanyAndGetit` | Creates a company and retrieves it by ID via `GET /Company/company/Get/{id}` |
| `ShouldUpdatePaymentinformationOfCreatedCompany` | Updates payment info twice via `PUT /Company/company/update/paymentinformation/{id}` |
| `ShouldReturnInvalidCompanyIDError` | `GET` with a random GUID returns a non-success status code |

**`KafkaTests` — event/messaging tests**

These use an isolated `KafkaContainer` (and where needed a `PostgreSqlContainer`) spun up per test class, verifying the outbox-to-Kafka flow and the subscriber consumer independently.

| Test class | Test | Description |
|------------|------|-------------|
| `EventDispatcherTests` | `Should_Publish_CompanyCreated_To_Kafka` | Creates a company via the API, manually dispatches outbox messages, and asserts the `CompanyCreated` event arrives on the `company-dev` topic |
| `EventDispatcherTests` | `Should_Publish_SkillsUpdated_To_Kafka_When_New_Requirements_Set` | Updates company requirements and asserts a `SkillsUpdated` event (containing the new skill) is published to `company-dev` |
| `SubscriberKafkaTests` | `Should_Save_Received_Student_Skills_To_Database` | Produces a `student_skills_recieved` Dafda envelope to `student-dev` and asserts the skill is persisted to the database |
| `SubscriberKafkaTests` | `Should_Not_Save_Duplicate_Skills_When_Same_Message_Received_Twice` | Produces the same skill message twice and asserts only one record is saved (idempotency) |
## Event-Driven Design

The service uses the **outbox pattern** for reliable event publishing:

1. Domain events are persisted via Marten's event store
2. Events are written to an outbox table
3. The `EventDispatcher` polls the outbox every 10 seconds and publishes to Kafka
4. The `Subscriber` consumes events from other services (e.g., student-company connections)

*Kafka Topics:*
- `company-dev` — outbound events published by this service (e.g. `CompanyCreated`, `SkillsUpdated`)
- `student-dev` — inbound events consumed by the subscriber (e.g. `student_skills_recieved`)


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
