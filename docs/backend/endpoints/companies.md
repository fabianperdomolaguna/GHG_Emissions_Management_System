# Companies endpoints

Payloads are JSON and property names use camelCase.

Base URL: `https://localhost:3000`

| Method  | Endpoint | Description |
| :--- | :--- | :--- |
| GET | /api/companies  | [Retrieves a list of all companies](#retrieves-a-list-of-all-companies) |
| GET | /api/companies/{id} | [Retrieves a company by its ID](#retrieves-a-company-by-its-id) |
| POST | /api/companies | [Create a new company](#create-a-new-company) |
| PUT | /api/companies/{id} | [Update an existing company](#update-an-existing-company) |
| DELETE | /api/companies/{id} | [Deletes an existing company](#deletes-an-existing-company) |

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
  {
    "id": 1,
    "name": "Lumina",
    "country": "United States",
    "description": "Chemical production company"
  },
  {
    "id": 2,
    "name": "Bocado",
    "country": "Canada",
    "description": "Oil&Gas company"
  }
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
{
  "id": 1,
  "name": "Lumina",
  "country": "United States",
  "description": "Chemical production company"
}
```

**Status codes**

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
      "name": "Zanahoria Oil",
      "country": "United States",
      "description": "Oil Midstream Company"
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
  "id": 3,
  "name": "Zanahoria Oil",
  "country": "United States",
  "description": "Oil Midstream Company"
}
```

**Status codes**

| Status  | Title | Code |
| :--- | :--- | :--- |
| 201 |  | Created (Location header included) |
| 400 | Company name cannot be null or whitespace | Company.InvalidName |
| 400 | Company name cannot exceed 255 characters | Company.NameTooLong |
| 400 | Company country cannot exceed 150 characters | Company.CountryTooLong |
| 409 | A company with this name already exists | Company.DuplicateName |

## Update an existing company

Updates an existing company and returns the updated resource with its ID.

**Endpoint**

PUT /api/companies/{id}

**Example request (python)**

```python
import requests

requests.put("http://localhost:5101/api/companies/1",
    headers={
      "Content-Type": "application/json"
    },
    json={
      "name": "Lumina Change",
      "country": "United States",
      "description": "Chemical production company"
    }
)
```

**Example response**

```json
{
  "id": 1,
  "name": "Lumina Change",
  "country": "United States",
  "description": "Chemical production company"
}
```

**Status codes**

| Status  | Title | Code |
| :--- | :--- | :--- |
| 200 |  | OK |
| 400 | Company name cannot be null or whitespace | Company.InvalidName |
| 400 | Company name cannot exceed 255 characters. | Company.NameTooLong |
| 400 | Company country cannot exceed 150 characters | Company.CountryTooLong |
| 404 | The company does not exist | Company.NotFound |
| 409 | A company with this name already exists | Company.DuplicateName |

## Deletes an existing company

Deletes an existing company by its unique identifier.

**Endpoint**

DELETE /api/companies/{id}

**Example request (python)**

```python
import requests

requests.delete("http://localhost:5101/api/companies/1")
```

**Example response**

```json
No Body
```

**Status codes**

| Status  | Title | Code |
| :--- | :--- | :--- |
| 204 |  | No Content |
| 404 | The company does not exist | Company.NotFound |
| 409 | The company has locations and cannot be deleted | Company.HasLocations |
