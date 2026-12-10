# CEM.Api - Carbon Emissions Management

The Carbon Emissions Management API lets you record emission activities, calculate GHG emissions for defined source emissions, and retrieve data records and emission reports. It is designed for server-side use and supports monthly reporting.

All requests are made over HTTPS. The API returns JSON responses for all endpoints, including errors.

## Base URL
```shell
http://localhost:5101
https://localhost:7037
```

## Related documentation

* [Database schema](../database/schema/README.md) — generated table-by-table reference and ER diagram.
* [Api Project Structure](project_structure.md) - Project layout, EF Core mapping against schemas.sql, Result/Error flow, OpenAPI metadata, and unit/integration tests.
* [Error handling](error_handling.md) - Formats unhandled exceptions,Result/Error failures as application/problem+json, and enforcing uniqueness via database constraints.

## Endpoints

Select a feature below to view its available endpoints, request/response schemas, and error cases.

* [Companies](./endpoints/companies.md)
