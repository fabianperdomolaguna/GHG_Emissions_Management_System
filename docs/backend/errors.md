# Error handling

## Exception handling

`ErrorHandling/ExceptionHandlingConfiguration.cs` holds `AddApiExceptionHandling()`, which registers the handler and calls `AddProblemDetails()` with a `CustomizeProblemDetails` that strips `type` and `traceId` from every body (see below); the handler itself is `ErrorHandling/ApiExceptionHandler.cs` (ASP.NET Core's `IExceptionHandler`), next to the registration. `Program.cs` adds the handler to the pipeline with `app.UseExceptionHandler()`, so the project owns no middleware of its own: the class is not a `RequestDelegate`, it is the handler that the framework middleware consults. Any exception that escapes an endpoint becomes an `application/problem+json` response:

```json
{
  "status": 400,
  "title": "The request is invalid.",
  "instance": "/api/companies"
}
```

| Exception | Status | Title | Logged as |
| --- | --- | --- | --- |
| `BadHttpRequestException` | Its own status code (`400`, `413`…) | `The request is invalid.` | warning |
| Anything else | `500` | `An unexpected error occurred.` | error, with the exception, the method and the path |

The body is written by `IProblemDetailsService`, not by the handler: the handler fills a `ProblemDetails` (status, title and instance) and lets the registered problem-details service serialize it, so `ProblemDetailsOptions.CustomizeProblemDetails` still applies. That customization removes the `type` derived from the status code and the `traceId` the writer adds, because a client only branches on `status`, `title` and `code`. The trace id is not lost: the handler writes it to the log line together with the exception, the method and the path, so a client report is matched against that entry.

A client mistake is never reported as a server error: the handler reads the status from `BadHttpRequestException` instead of assuming `500`.

Once the response has started, the handler is not called at all — `UseExceptionHandler()` rethrows and the connection is aborted, because the status line and headers are already on the wire. When no problem-details writer can write the response, `TryWriteAsync` returns `false` and the exception propagates the same way.

## Where each status comes from

| Status | Source |
| --- | --- |
| `400` | Domain validation (`Company.InvalidName`, `Company.NameTooLong`, both `ErrorType.Validation`) or the framework, for a body that is not valid JSON. |
| `404` | `ErrorType.NotFound` (`Company.NotFound`), returned by the endpoint for a missing company or an id outside the column range. |
| `409` | `ErrorType.Conflict` (`Company.DuplicateName`), raised by the unique index while saving. |
| `500` | Anything the exception handler catches, or an `Error` left at the default `ErrorType.Failure`. |

Malformed JSON is rejected by the route handler while binding the body, before the endpoint runs. Outside the `Development` environment the framework writes a `400` directly; in `Development` it throws `BadHttpRequestException`, which is why the handler preserves the status there too.

## Domain errors vs exceptions

Domain rules do not throw. `Company.Create` returns a `Result<Company>` with an `Error` (`Code`, `Description`, `Type`), and `ErrorHandling/ErrorHttpExtensions.ToHttpResult()` turns the `ErrorType` into a status:

| `ErrorType` | Status |
| --- | --- |
| `Validation` | `400` |
| `Conflict` | `409` |
| `NotFound` | `404` |
| `Failure` (the default) | `500` |

Mapping by type rather than by comparing `Code` strings is deliberate: a new error of an existing kind needs no change in the endpoint, and a typo in a code can no longer turn a validation failure into a `500`.

The response is a problem details document, the same shape the exception handler produces for exceptions, with the `Description` as `title` and the `Code` as a `code` extension so a client can branch on it without parsing prose:

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "title": "A company with this name already exists.",
  "status": 409,
  "code": "Company.DuplicateName"
}
```

The exception handler additionally sets `instance` to the request path; a domain error does not, because `ToHttpResult()` never sees the `HttpContext`. Neither path sends `type` or `traceId`: the first is derived from the status code and adds nothing a client uses, and the second is meant for the log.

## Duplicate names: the unique index

`Company.Create` checks only what it can check on its own — the name is required and cannot exceed 255 characters. It does **not** read the table, because loading the existing names would scan `companies` on every `POST` and would still leave a race between the read and the `INSERT`.

Uniqueness is enforced by `companies.name` and its `UQ_companies_name` unique index. SQL Server reports the violation as error **2601** (duplicate key in a unique index) or **2627** (unique constraint), depending on how the index is enforced.

The insert goes through `DataContext/DbContextResultExtensions.cs`, not through a `try/catch` in the endpoint: `AddAndSaveAsync` adds the entity, saves it and, when the inner `SqlException` carries 2601 or 2627, detaches the rejected entity and returns a **failed `Result`** with the `Error` the caller passed (`CompanyErrors.DuplicateName` for companies). The detach matters: without it the entity would stay `Added` and the next `SaveChanges` on the same `DbContext` would retry the same failing insert. The exception handling therefore exists once for every table, instead of once per endpoint.

Two consequences worth knowing:

* The collision semantics are the column's. Names are stored trimmed (`"Acme "` is inserted as `"Acme"`), and `"Acme"` and `"ACME"` collide because of the column collation. That collation is declared, not inherited: `schemas.sql` pins `COLLATE SQL_Latin1_General_CP1_CI_AS` on `companies.name` and `CompanyConfiguration` repeats it with `UseCollation()`, so a database created with a case-sensitive collation no longer changes the rule. The rule is covered end to end by `CompaniesEndpointsTests.CreateCompany_ShouldReturnConflict_WhenNameExistsWithDifferentCase`, which runs against a database created case-sensitive.
* Any other `DbUpdateException` is not swallowed: it propagates and ends as a `500`.

## Why not catch everything

The list of SQL Server errors that map to a client error is deliberately short. Adding numbers "just in case" would hide real bugs behind a `4xx`; when a new client-controlled failure appears, it gets its own validation rule and its own test.
