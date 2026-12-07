# Endpoints

All routes are registered under `api/companies`. Payloads are JSON and property names use camelCase.

## `GET /api/companies`

Returns every company, ordered by name.

```json
[
  { "id": 1, "name": "Bocado", "description": "Oil&Gas company" },
  { "id": 2, "name": "Lumina", "description": "Chemical production company" }
]
```

`200 OK`. The list is not paginated yet.

## `GET /api/companies/{id}`

Returns one company.

```json
{ "id": 1, "name": "Bocado", "description": "Oil&Gas company" }
```

| Status | When |
| --- | --- |
| `200` | The company exists. |
| `404` | No company with that id, or the id cannot be stored in the column (`companies.id` is `TINYINT`, so the valid range is 0–255). |

The id is bound as `int` and checked against the column range before querying, so `256`, `300`, `-1` or `abc` answer `404` instead of failing during parameter conversion.

The body of a `404` is `application/problem+json`, like every other error: `Company.NotFound` as `title` and `code`.

```http
HTTP/1.1 404 Not Found
Content-Type: application/problem+json

{
  "title": "The company does not exist.",
  "status": 404,
  "code": "Company.NotFound"
}
```

## `POST /api/companies`

Creates a company.

```json
{
  "name": "Acme",
  "description": "Optional text"
}
```

| Status | When |
| --- | --- |
| `201` | Created. The `Location` header points to `/api/companies/{id}` and the body is the created company, including its generated `id`. |
| `400` | The name is missing, empty or whitespace-only, or longer than 255 characters. |
| `409` | A company with the same name already exists. |

The name is stored trimmed and uniqueness is enforced by the `UQ_companies_name` index, so `"Acme"`, `"ACME"` and `"Acme "` all collide with each other. Case-insensitivity is declared on the column — `COLLATE SQL_Latin1_General_CP1_CI_AS` in `schemas.sql`, repeated as `UseCollation()` in `CompanyConfiguration` — instead of inherited from the server, so the rule survives a database created with a case-sensitive collation.

Example:

```bash
curl -i -X POST http://localhost:5101/api/companies \
  -H "Content-Type: application/json" \
  -d '{"name": "Acme", "description": "Example"}'
```

## Name rules

Implemented in `Domain/Entities/Company.cs` (`Company.Create`), the only way to build a `Company`: the setters and the parameterless constructor are private, so an invalid instance cannot be created in code. The errors are declared in the same file, as `CompanyErrors`:

* Required: `null`, empty or whitespace-only is `Company.InvalidName` → `400`.
* Maximum length: 255 characters, the width of `companies.name` → `Company.NameTooLong` → `400`. The limit is checked against the trimmed value, because that is what gets stored.
* Uniqueness: not checked in memory. `companies.name` has the `UQ_companies_name` unique index, and the violation (SQL Server 2601/2627) becomes `Company.DuplicateName` → `409`. Nothing is read before the insert, so two concurrent requests cannot both pass the check.
* The name and description are trimmed. A description that is only whitespace is stored as `NULL`, the same value a missing description gets.

Each `Error` carries an `ErrorType`, and `ToHttpResult()` maps it to a status: `Validation` → `400`, `Conflict` → `409`. The response is `application/problem+json`, with the `Description` as `title` and the `Code` (`Company.InvalidName`…) as a `code` extension. See [errors.md](errors.md) for the exception path and the duplicate check.
