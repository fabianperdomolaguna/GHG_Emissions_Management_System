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

The comparison is case-insensitive, ignores trailing spaces and stores the name trimmed: `"Acme"`, `"ACME"` and `"Acme "` all collide with each other.

Example:

```bash
curl -i -X POST http://localhost:5101/api/companies \
  -H "Content-Type: application/json" \
  -d '{"name": "Acme", "description": "Example"}'
```

## Name rules

Implemented in `Domain/CompanyCreation.cs` (`CompanyCreationValidator` and `CompanyCreator`):

* Required: `null`, empty or whitespace-only is `Company.InvalidName` → `400`.
* Maximum length: 255 characters, the width of `companies.name` → `Company.NameTooLong` → `400`. The limit is checked against the trimmed value, because that is what gets stored.
* Uniqueness: case-insensitive match of the trimmed name against the existing names → `Company.DuplicateName` → `409`.
* The stored value is always trimmed.

The error codes are the contract between the domain and the endpoint: the endpoint maps `Company.InvalidName` and `Company.NameTooLong` to `400` and `Company.DuplicateName` to `409`. See [errors.md](errors.md) for the second, database-level duplicate check.
