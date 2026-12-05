# Project structure

```
src/backend/
├── CEM.Api/
│   ├── Configuration/     Service registration: database, API docs, exception handling
│   ├── DataContext/       CemDbContext, Configurations/ and the Result-returning save adapter
│   ├── Domain/            Entities/, Common/Result.cs, company creation rules
│   ├── Endpoints/         Minimal API route registration
│   └── Program.cs         Composition root
├── CEM.Api.Tests.Unit/
└── CEM.Api.Tests.Integration/
```

## Composition root

`Program.cs` only wires things together: `AddApiDocumentation()`, `AddApiExceptionHandling()` with `app.UseExceptionHandler()`, `AddDatabase(configuration)`, and the endpoint mappings. Any new feature follows the same shape — a `Map…Endpoints` extension in `Endpoints/` and, if it needs services, an `Add…` extension in `Configuration/`.

`Configuration/DatabaseConfiguration.cs` reads `ConnectionStrings:EmissionsData` and fails at startup with an explicit message when it is missing, rather than booting a broken container. The context uses `EnableRetryOnFailure(maxRetryCount: 3)` and a 30 second command timeout.

## Schema mapping conventions

The database schema is defined once, in `database/scripts/schema/schemas.sql`. EF Core does **not** own it:

* No migrations: the `Migrations/` folder is gone, `Microsoft.EntityFrameworkCore.Design` is not referenced, and nothing calls `Migrate()` or `EnsureCreated()`.
* `DataContext/Configurations/` has one `IEntityTypeConfiguration<T>` per table, and every mapping is written explicitly: `ToTable`, `HasColumnName`, `HasColumnType`, keys, foreign keys and the names of the unique indexes and constraints.
* Column types are expressed in T-SQL (`varchar(255)`, `tinyint`, `smallint`, `numeric` as `decimal(16,4)`, `smalldatetime`, `uniqueidentifier`), so the model and the script stay readable side by side.
* Primary keys are `ValueGeneratedOnAdd()`; for `uniqueidentifier` keys that means EF generates the GUID client side, which matches a column without a `DEFAULT NEWID()`.

`CemDbContext` exposes a `DbSet` per table and applies all configurations from the assembly, so adding an entity means adding the entity, its configuration and the `DbSet` — nothing else registers itself.

## Validation and results

Domain rules live in `Domain/` and return `Result<T>` (`Domain/Common/Result.cs`) with an `Error` carrying a `Code` and a `Description`. Endpoints translate codes into HTTP statuses; the domain does not know about HTTP.

Persistence follows the same shape. `DataContext/DbContextResultExtensions.AddAndSaveAsync` adds an entity and saves it, returning `Result<T>`: a unique-index violation (SQL Server 2601/2627) becomes a failed result with the `Error` the caller chose, and the entity is detached so the request's `DbContext` does not retry it. Any other database error still throws. The `try/catch` therefore lives in that one adapter, not in each endpoint, and a new table only needs its own `Error` constant.

## Tests

* `CEM.Api.Tests.Unit` — domain rules and the middleware. No database, no host.
* `CEM.Api.Tests.Integration` — the real pipeline through `WebApplicationFactory` against a SQL Server container. `Infrastructure/SqlServerTestHost.cs` holds the container fixture, its xUnit collection and the base class that gives each test a client; `Infrastructure/ApiFactory.cs` points the application at the container; `Infrastructure/DatabaseSchema.cs` applies `schemas.sql` and checks it matches; and `Persistence/SchemaDefinitionTests.cs` covers the parsing and comparison helpers without starting a database.
