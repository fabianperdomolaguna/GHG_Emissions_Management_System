# Project structure

```
src/backend/
├── CEM.Api/
│   ├── Configuration/     Service registration: database
│   ├── DataContext/       Database context and the Result-returning save adapter
│   ├── Domain/Common      Result wrapper and typed error definitions
│   ├── ErrorHandling/     ApiExceptionHandler and Error-to-HTTP mapping
│   ├── Features/          Feature slices with entities, schema mappings, and endpoints
│   ├── OpenApi/           OpenApi service registration and helper for documentation
│   └── Program.cs         Composition root
├── CEM.Api.Tests.Unit/
└── CEM.Api.Tests.Integration/
```

## Composition root

`Program.cs` wires startup extensions (`AddApiDocumentation`, `AddApiExceptionHandling`, `AddDatabase`, `UseExceptionHandler`) and endpoint maps.

Each feature lives in `Features/<Feature>/` with its entity and domain errors, EF Core mapping (`IEntityTypeConfiguration<T>`), request/response DTOs and mappers, and endpoint definitions.

## Schema mapping conventions

`database/scripts/schema/schemas.sql` is the single source of truth for the schema; EF Core does not manage migrations or schema creation (`Migrate` and `EnsureCreated` are not used).

- Each table has an explicit `IEntityTypeConfiguration<T>` under `Features/<Feature>/<Feature.Mapping.cs>` using T-SQL column types and named unique indexes/constraints.
- Primary keys use `ValueGeneratedOnAdd()`, generating GUIDs client-side when no database default is set.
- `CemDbContext` exposes a `DbSet<T>` per table and applies configurations from the assembly.

## Endpoint metadata

Endpoints define `.WithName(...)`, `.WithTags(...)`, `.WithSummary(...)` and `.WithDescription(...)` for OpenApi endpoints documentation. Additionally, the project uses EndpointExtensions to document Examples (`ProducesExample`), Requests (`ProducesRequestExample`) and Errors (`ProducesError`) under `/openapi/v1.json` and Scalar. Consult OpenApi folder in the project.

## Validation and results

Domain logic returns `Result<T>` and typed `Error` values (`Validation`, `Conflict`, `NotFound`, `Failure`) instead of throwing on expected failures. `ErrorHttpExtensions.ToHttpResult()` maps each `ErrorType` to its HTTP status code (`400`, `409`, `404`, or `500`).

Entities encapsulate construction invariants via factory methods (such as `Company.Create`) with private setters and constructors, while `DbContextResultExtensions.AddAndSaveAsync` translates SQL Server unique-constraint violations (2601/2627) into `Result<T>` failures and detaches failed entities.

## Tests

- `CEM.Api.Tests.Unit` — tests domain rules, error-to-HTTP mapping, and exception handling without a host or database.
- `CEM.Api.Tests.Integration` — runs against a SQL Server container via `WebApplicationFactory`, applying `schemas.sql` on a case-sensitive database to verify endpoints, persistence, and collation behavior end to end.
