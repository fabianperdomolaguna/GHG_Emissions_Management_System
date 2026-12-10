# Companies endpoints

Payloads are JSON and property names use camelCase.

Base URL: `https://localhost:3000`

| Method  | Endpoint | Description |
| :--- | :--- | :--- |
| GET | /api/companies  | [Retrieves a list of all companies](#retrieves-a-list-of-all-companies) |
| GET | /api/companies/{id} | [Retrieves a company by its ID](#retrieves-a-company-by-its-id) |
| POST | /api/companies | [Create a new company](#create-a-new-company) |

## Retrieves a list of all companies

Returns a list of all companies sorted alphabetically by name.

**Endpoint**

GET /api/companies

**Example request (python)**

```python
import requests

requests.get("http://localhost:5101/api/companies")
```

**Example response**

```json
[
  { "id": 1, "name": "Bocado", "description": "Oil&Gas company" },
  { "id": 2, "name": "Lumina", "description": "Chemical production company" }
]
```

**Status codes**

| Status  | Title | Code |
| :--- | :--- | :--- |
| 200 |  | OK |

## Retrieves a company by its ID

Returns a single company by its unique identifier.

**Endpoint**

GET /api/companies/{id}

**Example request (python)**

```python
import requests

requests.get("http://localhost:5101/api/companies/1")
```

**Example response**

```json
{ "id": 1, "name": "Bocado", "description": "Oil&Gas company" }
```

| Status  | Title | Code |
| :--- | :--- | :--- |
| 200 |  | OK |
| 404 | The company does not exist | Company.NotFound |

## Create a new company

Creates a new company and returns the created resource with its assigned ID and Location header (/api/companies/{id}).

**Endpoint**

POST /api/companies

**Example request (python)**

```python
import requests

requests.post("http://localhost:5101/api/companies",
    headers={
      "Content-Type": "application/json"
    },
    json={
      "Name": "Zanahoria Oil",
      "Description": "Oil Midstream Company"
    }
)
```

**Example response**

```http
HTTP/1.1 201 Created
Location: /api/companies/3
Content-Type: application/json
```

```json
{
  "Id": 3,
  "Name": "Zanahoria Oil",
  "Description": "Oil Midstream Company"
}
```
| Status  | Title | Code |
| :--- | :--- | :--- |
| 201 |  | Created (Location header included) |
| 400 | Company name cannot be null or whitespace | Company.InvalidName |
| 409 | A company with this name already exists | Company.DuplicateName |
