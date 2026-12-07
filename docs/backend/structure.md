# Project structure

```
src/backend/
├── CEM.Api/
│   ├── Configuration/     Service registration: database and API docs
│   ├── DataContext/       CemDbContext, Configurations/ and the Result-returning save adapter
│   ├── Domain/            Entities/ with one file per entity, Common/Result.cs, Common/Error.cs
│   ├── Endpoints/         Minimal API routes and their WithName/Produces OpenAPI metadata
│   ├── ErrorHandling/     ApiExceptionHandler, the Error-to-HTTP mapping and its registration
│   └── Program.cs         Composition root
├── CEM.Api.Tests.Unit/
└── CEM.Api.Tests.Integration/
```

## Composition root

`Program.cs` only wires things together: `AddApiDocumentation()`, `AddApiExceptionHandling()` with `app.UseExceptionHandler()`, `AddDatabase(configuration)`, and the endpoint mappings. Any new feature follows the same shape — a `Map…Endpoints` extension in `Endpoints/` and, if it needs services, an `Add…` extension in the folder that owns the feature: `Configuration/` for infrastructure such as the database and the API docs, `ErrorHandling/` for the exception handler.

`Configuration/DatabaseConfiguration.cs` reads `ConnectionStrings:EmissionsData` and fails at startup with an explicit message when it is missing, rather than booting a broken container. The context uses `EnableRetryOnFailure(maxRetryCount: 3)` and a 30 second command timeout.

## Schema mapping conventions

The database schema is defined once, in `database/scripts/schema/schemas.sql`. EF Core does **not** own it:

* No migrations: the `Migrations/` folder is gone, `Microsoft.EntityFrameworkCore.Design` is not referenced, and nothing calls `Migrate()` or `EnsureCreated()`.
* `DataContext/Configurations/` has one `IEntityTypeConfiguration<T>` per table, and every mapping is written explicitly: `ToTable`, `HasColumnName`, `HasColumnType`, keys, foreign keys and the names of the unique indexes and constraints.
* Column types are expressed in T-SQL (`varchar(255)`, `tinyint`, `smallint`, `numeric` as `decimal(16,4)`, `smalldatetime`, `uniqueidentifier`), so the model and the script stay readable side by side.
* Primary keys are `ValueGeneratedOnAdd()`; for `uniqueidentifier` keys that means EF generates the GUID client side, which matches a column without a `DEFAULT NEWID()`.

`CemDbContext` exposes a `DbSet` per table and applies all configurations from the assembly, so adding an entity means adding the entity, its configuration and the `DbSet` — nothing else registers itself.

## Endpoint metadata

Every route names its operation with `.WithName("…")` and declares its responses with `.Produces<T>(…)` (JSON bodies) or `.ProducesProblem(…)` (`application/problem+json`). The declarations do not change runtime behaviour; they are what fills the OpenAPI document behind `/openapi/v1.json` and Scalar, so generated clients get a stable `operationId` and a schema per status code. Error statuses use `ProducesProblem` because the body is a `ProblemDetails` document, while successful ones declare `CompanyResponse`, the public contract, even when the handler returns the entity.

## Validation and results

Domain rules live in `Domain/` and return `Result<T>` (`Domain/Common/Result.cs`) with an `Error` (`Domain/Common/Error.cs`) carrying a `Code`, a `Description` and an `ErrorType` (`Validation`, `Conflict`, `NotFound`, `Failure`). The domain does not know about HTTP: `ErrorHandling/ErrorHttpExtensions.ToHttpResult()` maps the `ErrorType` to `400`, `409`, `404` or `500`. Mapping by type instead of by `Code` string means a new error of an existing kind needs no endpoint change, and a typo in a code cannot silently become a `500`.

`Result<T>` is annotated with `MemberNotNullWhen`, so checking `IsSuccess` or `IsFailure` is enough for the compiler to prove that `Value` or `Error` is not null: the endpoints read `result.Value` and `result.Error` without `!`.

Company creation lives with the entity: `Domain/Entities/Company.cs` exposes `Company.Create(name, description)`, which trims both values (a whitespace-only description becomes `null`), rejects a missing name and enforces `Company.MaxNameLength` (255, the width of the column); `CompanyErrors`, in the same file, holds the `Error` constants next to it. It does not check duplicate names: that is the job of the unique index, see [errors.md](errors.md).

`Create` is the only way to build a `Company`: the property setters and the parameterless constructor are private (`new Company { Name = "" }` does not compile), so the rules are an invariant rather than a convention. EF Core materializes the entity through that private constructor and its backing fields. An `internal CreateUnsafe` exists for the integration test that needs a row the domain refuses, which is what proves the save adapter only swallows unique violations.

Persistence follows the same shape. `DataContext/DbContextResultExtensions.AddAndSaveAsync` adds an entity and saves it, returning `Result<T>`: a unique-index violation (SQL Server 2601/2627) becomes a failed result with the `Error` the caller chose, and the entity is detached so the request's `DbContext` does not retry it. Any other database error still throws. The `try/catch` therefore lives in that one adapter, not in each endpoint, and a new table only needs its own `Error` constant.

## Tests

* `CEM.Api.Tests.Unit` — domain rules, the `Error` → HTTP mapping and the exception handler. No database, no host.
* `CEM.Api.Tests.Integration` — the real API through `WebApplicationFactory` against a SQL Server container. `Infrastructure/SqlServerTestHost.cs` holds the container fixture, its xUnit collection and the base class that gives each test a client; `Infrastructure/ApiFactory.cs` points the application at the container; `Infrastructure/DatabaseSchema.cs` creates `emissions_data` with a case-sensitive collation (`SQL_Latin1_General_CP1_CS_AS`) and then applies `schemas.sql`, skipping the batches whose objects already exist (SQL Server 2714 and 2627) so the script can run against a container that already has them. Creating the database case-sensitive is deliberate: the duplicate-name and collation tests then prove that `companies.name` declares its own collation instead of inheriting the server's. `CompaniesEndpointsTests` exercises the HTTP contract, `Persistence/DbContextResultExtensionsTests` exercises the save adapter directly against the same database. The collation rule is covered end to end by the duplicate-name cases in `CompaniesEndpointsTests`, which run against that case-sensitive database.
