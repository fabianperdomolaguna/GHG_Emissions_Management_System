# Backend — CEM.Api

Documentation for the `CEM.Api` service: .NET 10 minimal APIs with EF Core on SQL Server.

| Document | Contents |
| --- | --- |
| [company_endpoints.md](company_endpoints.md) | Routes, request bodies, responses, status codes and company name rules. |
| [errors.md](errors.md) | Error contract: the problem-details response for exceptions, which statuses are preserved and how duplicate names are detected. |
| [structure.md](structure.md) | Project layout, EF Core conventions and how the model is mapped to `schemas.sql`. |

Related documentation:

* [Database schema](../database/schema/README.md) — generated table-by-table reference and ER diagram.
* [Main README](../../README.md) — requirements, dev container and how to run the API.

## Quick reference

| Method | Route | `operationId` | Responses |
| --- | --- | --- | --- |
| `GET` | `/api/companies` | `GetCompanies` | `200` |
| `GET` | `/api/companies/{id}` | `GetCompanyById` | `200`, `404` |
| `POST` | `/api/companies` | `CreateCompany` | `201`, `400`, `409` |

Each route declares its name and responses with `.WithName()` and `.Produces<T>()` / `.ProducesProblem()`, so the OpenAPI document carries that `operationId` and a schema per status code. Success responses declare `CompanyResponse`; error responses declare `ProblemDetails`, which is what the endpoints actually return.

The OpenAPI document and the Scalar reference UI are mapped only when `ASPNETCORE_ENVIRONMENT` is `Development`.
