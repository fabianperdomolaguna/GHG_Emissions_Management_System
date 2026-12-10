# Error handling

## Exceptions and problem details

`AddApiExceptionHandling()` and `ApiExceptionHandler` (`IExceptionHandler`) plug into `app.UseExceptionHandler()` to format unhandled errors as application/problem+json without *type* or *traceId* in the payload (the trace ID is logged with method, path, and exception details).

- `BadHttpRequestException` keeps its HTTP status (400, 413, etc.) with title "The request is invalid." (logged as warning).
- Other exceptions return 500 with title "An unexpected error occurred." (logged as error). If the response has already started, the exception rethrows.

## Domain errors and status mapping

Domain rules return `Result<T>` with an Error (Code, Description, Type) and map via `ToHttpResult()` to application/problem+json (title, status, and code):

## Duplicate handling

`Company.Create` validates required and max-length rules only; uniqueness is enforced by the `UQ_companies_name` unique index and case-insensitive collation (SQL_Latin1_General_CP1_CI_A) on companies.name. AddAndSaveAsync catches SQL Server errors 2601 and 2627, detaches the failed entity, and returns the caller's conflict Error, letting other database errors propagate as 500.
