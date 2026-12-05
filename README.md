# GHG Emissions Management System - .NET 10 - SQL Server - Angular

![License](https://img.shields.io/badge/License-GPL--3.0-003366?style=for-the-badge)
![Backend](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Frontend](https://img.shields.io/badge/Angular-22-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![Database](https://img.shields.io/badge/SQL%20Server-2025-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![CI](https://img.shields.io/badge/CI-GitHub%20Actions-2088FF?style=for-the-badge&logo=githubactions&logoColor=white)

A greenhouse gas inventory system that models the full chain from a company and its locations down to the monthly activity levels and the emissions calculated from them, with a .NET 10 API on top of SQL Server and an Angular front end.

* [1. Overview](#1-overview)
* [2. Stack](#2-stack)
* [3. Requirements](#3-requirements)
* [4. Getting started](#4-getting-started)
* [5. Repository layout](#5-repository-layout)
* [6. Backend API](#6-backend-api)
* [7. Database](#7-database)
* [8. Data model documentation](#8-data-model-documentation)
* [9. Frontend](#9-frontend)
* [10. Tests](#10-tests)
* [11. Continuous integration](#11-continuous-integration)
* [12. Configuration](#12-configuration)
* [13. Current state](#13-current-state)
* [14. License](#14-license)

## 1. Overview

The system records where emissions come from and how much was emitted. A **company** owns **locations**, each location holds **emission sources**, every source is linked to one or more **gases** through `gas_activity_sources`, and each of those links receives a **monthly activity level** (value, unit, year, month). The **emissions** table stores the calculated results per source, gas and period.

Two independent classification axes describe the inventory: **scopes** (1, 2, 3) and **emissions categories**, joined by `scopes_categories`, so a category can belong to more than one scope if the reporting rules require it (also you can use categories based on other reporting frameworks e.g. ISO 14064).

The backend is a minimal-API service built with ASP.NET Core and EF Core. The schema is not managed by EF migrations: `database/scripts/schema/schemas.sql` is the single source of DDL, and EF Core configurations are mapped to that schema. The integration test suite applies the script to a throwaway SQL Server container, so the database the tests run against is always the one defined in the repository.

## 2. Stack

| Layer | Technology |
| --- | --- |
| API | .NET 10, ASP.NET Core minimal APIs, EF Core 10 (SQL Server provider), Scalar / OpenAPI |
| Database | SQL Server 2025 (`2025-CU11-ubuntu-24.04`), plain T-SQL DDL and seed scripts |
| Front end | Angular 22 with server-side rendering (`@angular/ssr`), pnpm |
| Unit tests | xUnit, no database |
| Integration tests | xUnit + Testcontainers (SQL Server container), `WebApplicationFactory` |
| Tooling | Dev Containers, Docker Compose, tbls for schema documentation, GitHub Actions |

## 3. Requirements

* [Docker](https://docs.docker.com/engine/install/) with Docker Compose (Docker Desktop or Docker Engine).
* [Visual Studio Code](https://code.visualstudio.com/) with the **Container Tools** extension (recommended path), or a local .NET 10 SDK and Node.js 26 with pnpm if you prefer to run things outside the containers.
* For development the compose file runs SQL Server, the .NET container and the Angular container; the integration tests start an additional SQL Server container, and with low memory that container may fail to start.
* `.devcontainer/.env` with `MSSQL_SA_PASSWORD` defined. It is not committed, so create it with a strong password of your own.

## 4. Getting started

### Open the dev container

Open the repository in VS Code and choose **Dev Containers: Reopen in Container**, selecting one of the two configurations:

* `.devcontainer/backend/devcontainer.json` — starts `backend` and `mssql`, installs `tbls` and restores the .NET solution.
* `.devcontainer/frontend/devcontainer.json` — starts the Angular container.

Alternatively, start the whole stack from a terminal:

```bash
docker compose -f .devcontainer/compose.yml up -d --build
```

### Run the API

```bash
dotnet restore src/backend/Carbon_Emissions_Management.slnx
dotnet run --project src/backend/CEM.Api
```

With the `http` launch profile the API listens on port **5101**, and with the `https` profile on **7037** (plain HTTP still on 5101); both ports are forwarded by the dev container. The OpenAPI document and the Scalar reference UI are mapped **only** in the `Development` environment.

### Create the database

The integration tests build their own database automatically; the development database is created by running the scripts yourself against `mssql,1433` (user `sa`, password from `.devcontainer/.env`) with any SQL client — the dev container ships the MSSQL extension for VS Code.

1. `database/scripts/schema/schemas.sql` — creates `emissions_data` and the eleven tables.
2. `database/seed/development/01_companies.sql` … `11_emissions.sql` — in file-name order, sample data for local work.

### Run the front end

```bash
cd src/frontend/cem_web_app
pnpm install
pnpm start
```

## 5. Repository layout

```
.
├── .devcontainer/            Dev container configs, compose file, frontend Dockerfile
├── .github/workflows/        Backend CI (restore, build, tests)
├── database/
│   ├── scripts/schema/       schemas.sql — the only source of DDL
│   ├── seed/development/     Ordered seed scripts 01..11
│   ├── queries/              Example analytical queries
│   ├── migrations/           Placeholder; EF migrations are not used
│   └── scripts/              functions/, indexes/, views/ (reserved, empty)
├── docs/backend/             Backend documentation: endpoints, errors, structure
├── docs/database/            Generated schema docs (tbls) and ChartDB model
├── infrastructure/           docker/, logging/, telemetry/, vps/ (reserved, empty)
├── src/backend/
│   ├── CEM.Api/              The API: endpoints, EF Core, middleware, domain
│   ├── CEM.Api.Tests.Unit/   Domain unit tests
│   └── CEM.Api.Tests.Integration/  Endpoint tests against a real SQL Server
├── src/frontend/cem_web_app/ Angular 22 application with SSR
└── Carbon_Emissions_Management.slnx
```

## 6. Backend API

Requests, responses, name rules, status codes and the project layout live in their own documentation:

* **[docs/backend/README.md](docs/backend/README.md)** — index of the backend documentation.
* [company_endpoints.md](docs/backend/company_endpoints.md) — payloads, responses and company name rules.
* [errors.md](docs/backend/errors.md) — error responses and the two-layer duplicate detection.
* [structure.md](docs/backend/structure.md) — project layout and EF Core conventions.

## 7. Database

`database/scripts/schema/schemas.sql` is the single source of truth: it creates the database if it is missing and then the eleven tables with explicit constraint names. EF Core does not own the schema, so every configuration maps to that DDL.

Development data lives in `database/seed/development/*.sql`, applied in file-name order (`01_companies.sql` … `11_emissions.sql`).

The script is not idempotent: running it twice against the same database fails on the first `CREATE TABLE`. Drop the database to start over. The integration suite parses the script, compares tables **and columns** against the real database and, when an existing `emissions_data` does not match, stops with a message naming the missing table or column instead of silently testing against an outdated schema.

Table-by-table reference — columns, keys, constraints and relations: **[docs/database/schema/README.md](docs/database/schema/README.md)**.

## 8. Data model documentation

Everything under `docs/database/` is generated by tbls or importable into a diagram tool:

* [schema/README.md](docs/database/schema/README.md) — the eleven tables with columns, constraints and the ER diagram; every table has its own page and SVG next to it.
* [database_model.png](docs/database/database_model.png) — the whole model in one image.
* [ChartDB/database_model.dbml](docs/database/ChartDB/database_model.dbml) — importable into ChartDB, with a JSON export alongside.

Regenerate after a schema change with `tbls doc` (configuration in `.tbls.yml`).

## 9. Frontend

`src/frontend/cem_web_app` is an Angular 22 application with server-side rendering (`@angular/ssr`, Express server). It is currently the framework scaffold: routing, configuration and the server entry point exist, but there are no screens wired to the API yet. Package management is pnpm (`packageManager` is pinned in `package.json`), and the test runner is Vitest.

## 10. Tests

```bash
dotnet test src/backend/Carbon_Emissions_Management.slnx
```

* **Unit tests** (`CEM.Api.Tests.Unit`, 20 tests): company name validation and creation rules (required, whitespace, length limit, duplicates, trimming) and the exception-handling middleware (client errors keep their status, unexpected errors become `500`). No database involved.
* **Integration tests** (`CEM.Api.Tests.Integration`, 17 tests): the real API through `WebApplicationFactory`, against a SQL Server container started by Testcontainers. They cover listing, lookup by id (including ids that do not fit the column type), creation, invalid input, duplicate names (exact, different case and with a trailing space), a malformed JSON body, and the schema parsing and comparison logic.

Requirements and caveats:

* Docker must be reachable from where the tests run. Inside the dev container this works through the mounted Docker socket (`.devcontainer/compose.yml`); with a native Docker Engine the host socket path is different, see the comment in that file.
* The container image is pinned to `mcr.microsoft.com/mssql/server:2025-CU11-ubuntu-24.04` and must stay in sync with the `mssql` service in `.devcontainer/compose.yml`.
* Each run starts a SQL Server container, applies `schemas.sql` and drops the container afterwards, so a test run never touches your local database. Within a run the tests share that database and clean up the rows they assert on.

## 11. Continuous integration

`.github/workflows/backend-ci.yml` runs on `ubuntu-latest` for pushes and pull requests to `main`:

1. `dotnet restore` of `src/backend/Carbon_Emissions_Management.slnx`.
2. `dotnet build --configuration Release`.
3. `dotnet test --configuration Release --no-build`.

CI provides its own Docker daemon, which is what the Testcontainers-based integration tests need. The front end is not part of the pipeline yet.

## 12. Configuration

| Variable | Where it is used | Notes |
| --- | --- | --- |
| `ConnectionStrings__EmissionsData` | API | Required. The API refuses to start with a clear message when it is missing. The dev container sets it to the `mssql` service. |
| `MSSQL_SA_PASSWORD` | compose, `.devcontainer/.env` | Password for the `sa` user. Never commit it. |

Connection string shape used by the dev container (password replaced):

```
Server=mssql,1433;Database=emissions_data;User ID=sa;Password=<password>;Encrypt=True;TrustServerCertificate=True
```

The EF Core context uses `EnableRetryOnFailure(maxRetryCount: 3)` and a 30 second command timeout.

## 13. Current state

Implemented: the database schema and its seeds, the company endpoints with their validation and error semantics, the middleware, the EF Core model, and both test suites.

Not implemented yet: CRUD for locations, sources, gases, units, scopes and categories; the emissions calculation itself; authentication and authorization; pagination; and any front-end screen.

## 14. License

Distributed under the terms of the **GNU General Public License v3.0**. See [LICENSE](LICENSE).
