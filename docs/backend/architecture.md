# Architecture: CEM.Api backend

CEM.Api is an ASP.NET Core (.NET 10) minimal API for greenhouse gas emission data. It has one host (src/backend/CEM.Api/Program.cs) and one SQL Server database, emissions_data, defined by database/scripts/schema/schemas.sql. Only the Companies feature has endpoints today. The other ten tables have EF Core entities and mappings but no use cases. The solution has 3 projects: the API, unit tests and integration tests.

## Run and read

1. `src/backend/CEM.Api/Program.cs` — composition root and middleware.
2. `src/backend/CEM.Api/Configuration/DatabaseConfiguration.cs` — DbContext and connection string.
3. `src/backend/CEM.Api/DataContext/` — the single CemDbContext and save helpers.
4. `src/backend/CEM.Api/Features/Companies/` — the implemented feature.
5. `src/backend/CEM.Api/ErrorHandling/ and OpenApi/` — error mapping and API docs.
6. Build and test: `dotnet test src/backend/Carbon_Emissions_Management.slnx`
7. Run: `dotnet run --project src/backend/CEM.Api`. HTTP listens on 5101, HTTPS on 7037.
8. Create the database by running schemas.sql and the seed scripts in file order.

## Stack

| Area | What | Where |
|---|---|---|
| Runtime | .NET 10, nullable enabled | CEM.Api.csproj |
| Web | ASP.NET Core minimal APIs + Carter 10 | Program.cs |
| Validation | FluentValidation 12 | CEM.Api.csproj |
| Data | EF Core 10 (SQL Server) | CEM.Api.csproj |
| Docs | OpenAPI + Scalar (Development only) | OpenApi/ |
| Tests | xUnit, Testcontainers, WebApplicationFactory | test projects |

## Projects

- CEM.Api: the web host. Holds the composition root, CemDbContext, Features/<Name> folders, domain Result and Error types, error handling and OpenAPI helpers.
- CEM.Api.Tests.Unit: domain and error-handling tests, no database.
- CEM.Api.Tests.Integration: endpoint and persistence tests with a SQL Server Testcontainer.

## Style

Single project with vertical slices over one shared DbContext. Use cases live in Feature folders with handler and validator together (CreateCompany, GetCompanies, GetCompanyById, UpdateCompany, DeleteCompany). Handlers register by assembly scan through the IHandler marker interface. There are no controllers, repositories or AutoMapper.

## How modules talk

- Host to features: DI scan over IHandler and FluentValidation validators.
- Use case to data: direct call, handlers take CemDbContext.
- Other entities share DbContext and FK navigation (for example Location.Company).
- No broker, event bus or outbox. Cross-feature access goes through CemDbContext.

## Data

One DbContext, CemDbContext, on database emissions_data. It maps all 11 tables. There are no EF migrations: the schema lives in schemas.sql. The app never calls MigrateAsync or EnsureCreated. Entity mappings live in Features/<Name>/<Name>.Mapping.cs. Integration tests run schemas.sql themselves.

## Configuration

- Connection string name: EmissionsData, read by DatabaseConfiguration.cs. Missing value throws.
- appsettings.json sets logging and AllowedHosts. appsettings.Development.json only changes logging levels.
- Compose services: backend, mssql and frontend (`.devcontainer/compose.yml`).
- No external HTTP APIs are called.

## One request end to end

POST /api/companies:

1. Carter maps the body to CreateCompanyRequest. Bad JSON returns 400.
2. FluentValidation checks Name (required, max 255) and Country (max 150). Failure returns 400 with errors per field.
3. Company.Create trims values and returns Result<Company>. Errors return 400 via Error.ToHttpResult().
4. db.AddAndSaveAsync saves. SQL Server errors 2601/2627 return 409 Conflict. Other errors return 500.
5. Success returns 201 with CompanyResponse and a Location header.
6. PUT and DELETE accept an int id. Ids outside short range return 404. DELETE returns 409 when locations point to the company (SQL Server 547).

## Background work

None.

## Tests

- Unit tests: Company.Create/Update rules and ApiExceptionHandler output. No Docker.
- Integration tests: WebApplicationFactory with a SQL Server Testcontainer. Docker is required. The test database is case-sensitive to prove the companies.name collation.
- CI runs the solution in Release on ubuntu-latest (`.github/workflows/backend-ci.yml`).

## Glossary

| Term | Meaning |
|---|---|
| Company | Root entity: short Id, Name (max 255), Country, Description |
| CompanyErrors | Typed errors: InvalidName, NameTooLong, CountryTooLong, DuplicateName, NotFound, HasLocations |
| Result / Error | Expected-failure wrapper and typed error (Code, Description, ErrorType). Code is not sent to clients |
| IHandler | Marker interface scanned at startup |
| CompanyResponse | API DTO: Id, Name, Country, Description |
| Other entities | Location, SourceEmission, GasActivitySource, MonthlyActivityLevel, Emission, Gas, Unit, Scope, EmissionCategory, ScopeCategory. Entity and mapping only |

## Things to know

- The database is not created by EF. Tables must exist from schemas.sql.
- companies.name applies collation SQL_Latin1_General_CP1_CI_AS. The test database is case-sensitive on purpose.
- DELETE returns 409 for any FK violation with a temporary comment. Delete rules for related data are not decided.
- OpenAPI 400 examples always show the field name Name.
- Domain errors do not include instance. Only unhandled exceptions include it, with traceId.
