# Error handling

## Exception handling

`Configuration/ApiExceptionHandler.cs` implements ASP.NET Core's `IExceptionHandler`. `Program.cs` registers it with `AddApiExceptionHandling()` and puts it first in the pipeline with `app.UseExceptionHandler()`, so the project owns no middleware of its own. Any exception that escapes an endpoint becomes a JSON response:

```json
{ "status": 400, "title": "The request is invalid.", "traceId": "0HN7…:00000001" }
```

| Exception | Status | Title | Logged as |
| --- | --- | --- | --- |
| `BadHttpRequestException` | Its own status code (`400`, `413`…) | `The request is invalid.` | warning |
| Anything else | `500` | `An unexpected error occurred.` | error, with the full exception |

`traceId` is `Activity.Current?.Id`, or the connection trace identifier when there is no activity, so a client report can be matched against the log line.

A client mistake is never reported as a server error: the handler reads the status from `BadHttpRequestException` instead of assuming `500`.

Once the response has started, the handler is not called at all — `UseExceptionHandler()` rethrows and the connection is aborted, because the status line and headers are already on the wire.

## Where each status comes from

| Status | Source |
| --- | --- |
| `400` | Domain validation (`Company.InvalidName`, `Company.NameTooLong`) or the framework, for a body that is not valid JSON. |
| `404` | The endpoint, for a missing company or an id outside the column range. |
| `409` | Domain validation (`Company.DuplicateName`) or a unique-index violation caught while saving. |
| `500` | Anything the middleware catches. |

Malformed JSON is rejected by the route handler while binding the body, before the endpoint runs. Outside the `Development` environment the framework writes a `400` directly; in `Development` it throws `BadHttpRequestException`, which is why the middleware preserves the status there too.

## Duplicate names: two layers

1. **In memory, before saving.** `CompanyCreationValidator` loads the existing names and compares the trimmed name case-insensitively. This produces a friendly `409` without touching the database, including for names that differ only in surrounding spaces.
2. **At the database, as the last line of defence.** `companies.name` has the `UQ_companies_name` unique index. SQL Server reports the violation as error **2601** (duplicate key in a unique index) or **2627** (unique constraint), depending on how the index is enforced.

The insert goes through `DataContext/DbContextResultExtensions.cs`, not through a `try/catch` in the endpoint: `AddAndSaveAsync` adds the entity, saves it and, when the inner `SqlException` carries 2601 or 2627, detaches the rejected entity and returns a **failed `Result`** with the `Error` the caller passed (`CompanyErrors.DuplicateName` for companies). This covers the case the in-memory check cannot see — two requests racing each other between the read and the `INSERT` — and the exception handling exists once for every table, instead of once per endpoint.

Any other `DbUpdateException` is not swallowed: it propagates and ends as a `500`, because it means something the API did not anticipate.

## Why not catch everything

The list of SQL Server errors that map to a client error is deliberately short. Adding numbers "just in case" would hide real bugs behind a `4xx`; when a new client-controlled failure appears, it gets its own validation rule and its own test.
