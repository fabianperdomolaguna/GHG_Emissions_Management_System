# Error handling

All error responses use `application/problem+json`. They share `title`, `status` and `traceId`; they do not include `type` or a custom `code`.

## Unhandled exceptions

`AddApiExceptionHandling()` registers `ApiExceptionHandler` (`IExceptionHandler`) and configures `AddProblemDetails`, which removes `type` but keeps `traceId` (`src/backend/CEM.Api/ErrorHandling/ExceptionHandlingConfiguration.cs`). It plugs into `app.UseExceptionHandler()` in `Program.cs`.

- `BadHttpRequestException` (for example malformed JSON) keeps its HTTP status (400, 413, etc.) with title "The request is invalid." and is logged as a warning (`ApiExceptionHandler.cs`).
- Other exceptions return 500 with title "An unexpected error occurred." and are logged as an error with method, path and trace ID.
- These responses include `instance` (the request path) and `traceId`. If the response has already started, the handler returns false and the exception propagates.

## Domain errors

Domain rules return `Result<T>` with an `Error` (`Code`, `Description`, `Type`). `ErrorHttpExtensions.ToHttpResult()` maps `Error.Type` to a generic `title`, `status` and `detail` (the error description), and `Results.Problem` adds `traceId`:

| `ErrorType` | Status | `title` |
|---|---|---|
| `Validation` | 400 | `Bad Request` |
| `NotFound` | 404 | `Not Found` |
| `Conflict` | 409 | `Conflict` |
| `Failure` (default) | 500 | `Internal Server Error` |

`Error.Code` stays in the domain but is not sent in the response (`src/backend/CEM.Api/ErrorHandling/ErrorHttpExtensions.cs`).

## Validation errors

Endpoint validators use FluentValidation. When validation fails, the endpoint returns `Results.ValidationProblem(...)`:

```json
{
  "title": "One or more validation errors occurred.",
  "status": 400,
  "errors": {
    "Name": ["Company name cannot be null or whitespace."]
  },
  "traceId": "0HN7G8R2V6QJ3:00000002"
}
```

The messages are grouped by request field in `errors`. There is no `detail`. The OpenAPI example for 400 mirrors this shape (`src/backend/CEM.Api/OpenApi/EndpointErrorExtensions.cs`).

## Duplicate names and foreign keys

`Company.Create`/`Update` validate required and max-length rules; uniqueness is enforced by the `UQ_companies_name` unique index and the case-insensitive collation `SQL_Latin1_General_CP1_CI_AS` on `companies.name`.

- `DbContextResultExtensions.AddAndSaveAsync` catches SQL Server errors 2601 and 2627, detaches the failed entity and returns the caller's conflict error (409 `Conflict`, `detail` = error description). Other database errors propagate as 500 (`CemDbContext` adapter in `src/backend/CEM.Api/DataContext/DbContextResultExtensions.cs`).
- `SaveChangesWithConflictAsync` does the same for updates without detaching.
- `DeleteCompanyHandler` catches SQL Server error 547 (row referenced by `locations`) and returns 409 `Company.HasLocations`. This rule is temporary; deletion rules for related data will be evaluated later (`src/backend/CEM.Api/Features/Companies/DeleteCompany/DeleteCompany.Handler.cs`).
