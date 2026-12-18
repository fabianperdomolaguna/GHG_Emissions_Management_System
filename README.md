# GHG Emissions Management System - .NET 10 - SQL Server - Angular

![License](https://img.shields.io/github/license/fabianperdomolaguna/GHG_Emissions_Management_System?style=for-the-badge)
![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![Frontend](https://img.shields.io/badge/Angular-22-DD0031?style=for-the-badge&logo=angular&logoColor=white)
![Database](https://img.shields.io/badge/SQL%20Server-2025-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)
![CI](https://img.shields.io/badge/CI-GitHub%20Actions-2088FF?style=for-the-badge&logo=githubactions&logoColor=white)

An enterprise greenhouse gas (GHG) emissions management platform built with .NET 10, SQL Server, and Angular, modeling the full operational chain from the company and its locations down to monthly activity levels and carbon footprint calculations.

**Database schema:** View the [ERD diagram - Database Schema](https://fabianperdomolaguna.github.io/GHG_Emissions_Management_System/) to inspect tables, columns, keys, and relationships.

* [1. Overview](#1-overview)
* [2. Stack](#2-stack)
* [3. Requirements](#3-requirements)
* [4. Getting started](#4-getting-started)
* [5. Repository layout](#5-repository-layout)
* [6. Backend API](#6-backend-api)
* [7. Frontend](#7-frontend)
* [8. Database](#8-database)
* [9. Tests](#9-tests)
* [10. Continuous integration](#10-continuous-integration)
* [11. Current state](#11-current-state)

## 1. Overview

The system records where emissions come from and how much was emitted. A **company** owns **locations**, each location holds **emission sources**, every source is linked to one or more **gases** through `gas_activity_sources`, and each of those links receives a **monthly activity level** (value, unit, year, month). The **emissions** table stores the calculated results per source, gas and period.

Two independent classification axes describe the inventory: **scopes** (1, 2, 3) and **emissions categories**, joined by `scopes_categories`, so a category can belong to more than one scope if the reporting rules require it (also you can use categories based on other reporting frameworks e.g. ISO 14064).

The backend is a minimal-API service built with ASP.NET Core and EF Core. The schema is not managed by EF migrations: `database/scripts/schema/schemas.sql` is the single source of DDL, and EF Core configurations are mapped to that schema. The integration test suite applies the script to a throwaway SQL Server container, so the database the tests run against is always the one defined in the repository.

## 2. Stack

| Layer | Technology |
| --- | --- |
| API | .NET 10, ASP.NET Core minimal APIs with Carter 10, FluentValidation 12, EF Core 10 (SQL Server provider), Scalar / OpenAPI |
| Database | SQL Server 2025 (`2025-CU11-ubuntu-24.04`), plain T-SQL DDL and seed scripts |
| Front end | Angular 22 with pnpm |
| Unit tests | xUnit, no database |
| Integration tests | xUnit + Testcontainers (SQL Server container), `WebApplicationFactory` |
| Tooling | Dev Containers, Docker Compose, tbls for schema documentation, GitHub Actions |

## 3. Requirements

* [Docker](https://docs.docker.com/engine/install/) with Docker Compose (Docker Desktop or Docker Engine).
* [Visual Studio Code](https://code.visualstudio.com/) with the **Container Tools** extension (if you use antoher code editor that support devcontainers e.g.[Zed](https://zed.dev/) comment `customizations` property in `devcontainer.json`), or a local .NET 10 SDK and Node.js 26 with pnpm if you prefer to run things outside the containers.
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

The integration tests build their own database automatically; the development database is created by running the scripts yourself against `mssql,1433` (user `sa`, password from `.devcontainer/.env`) with any SQL client (e.g. install [DBeaver](https://dbeaver.io/) or [dbflux](https://github.com/0xErwin1/dbflux/), additionally the dev container ships the MSSQL extension for VS Code for your use.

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
├── .github/workflows/        Backend CI / ERD DB Schema CI
├── database/
│   ├── scripts/schema/       schemas.sql — the only source of DDL
│   ├── seed/development/     Ordered seed scripts 01..11
│   ├── queries/              Example analytical queries
│   └── migrations/           Placeholder; EF migrations are not used
├── docs/backend/             Backend documentation: endpoints, errors, architecture
├── docs/frontend/            Frontend documentation
├── docs/database/            Generated schema docs (tbls) and ChartDB model
├── src/backend/
│   ├── CEM.Api/              The API: endpoints, error handling, EF Core, Entities, domain
│   ├── CEM.Api.Tests.Unit/   Domain and error-handling unit tests
│   ├── CEM.Api.Tests.Integration/  Endpoint tests against a real SQL
│   └── Carbon_Emissions_Management.slnx  Dotnet solution
└── src/frontend/cem_web_app/ Angular 22 application
```

## 6. Backend API

Requests, responses, name rules, status codes and the project layout live in their own documentation:

* **[docs/backend/README.md](docs/backend/README.md)** — index of the backend documentation.

## 7. Frontend

Angular 22 app built with pnpm and plain CSS. It has a sidebar, a topbar and a Companies page to list, search, sort, create, edit and delete companies. It calls the API at `http://localhost:5101`.

* **[docs/frontend/README.md](docs/frontend/README.md)** — how to run it, folders, routes and main parts.

## 8. Database

`database/scripts/schema/schemas.sql` is the single source of truth: it creates the database if it is missing and then the eleven tables with explicit constraint names. EF Core does not own the schema, so every configuration maps to that DDL.

Development data lives in `database/seed/development/*.sql`, applied in file-name order (`01_companies.sql` … `11_emissions.sql`).

The script is not idempotent: running it twice against the same database fails on the first `CREATE TABLE`. Drop the database to start over.

Everything under `docs/database/` is generated by tbls or importable into a diagram tool:

* [schema/README.md](docs/database/schema/README.md) — the eleven tables with columns, constraints and the ER diagram; every table has its own page and SVG next to it.
* [database_model.png](docs/database/database_model.png) — the whole model in one image.
* [ChartDB/database_model.dbml](docs/database/ChartDB/database_model.dbml) — importable into ChartDB or DbDiagram.io, with a JSON export alongside.

Regenerate after a schema change with `tbls doc` (configuration in `.tbls.yml`).

## 9. Tests

```bash
dotnet test src/backend/Carbon_Emissions_Management.slnx
```

* **Unit tests** (`CEM.Api.Tests.Unit`): validate company domain rules (name, country, description and their limits), and `ApiExceptionHandler` problem-details output without a database.
* **Integration tests** (`CEM.Api.Tests.Integration`): exercise the API via `WebApplicationFactory` and the persistence adapter against a SQL Server Testcontainer, covering CRUD/queries, invalid or malformed payloads, duplicate/collation rules (`SQL_Latin1_General_CP1_CI_AS`), and database error handling.

Requirements and notes:

* **Docker access:** Docker must be reachable from the test runner (via the mounted Docker socket in the dev container or the host socket in a native Docker setup; see `.devcontainer/compose.yml`).
* **SQL Server image:** Uses `mcr.microsoft.com/mssql/server:2025-CU11-ubuntu-24.04` and should stay aligned with the `mssql` service in `.devcontainer/compose.yml`.
* **Isolation:** Spins up a temporary SQL Server container per run, applies `schemas.sql` to its own database, uses unique data per test, and removes the container afterward without touching your local database.

## 10. Continuous integration

GitHub Actions runs two workflows on `ubuntu-latest`:

* **Backend CI** (`.github/workflows/backend-ci.yml` — on `push` and `pull_request` to `main`): restores, builds (`Release`), and runs the unit and Testcontainers-based integration tests against `src/backend/Carbon_Emissions_Management.slnx`.

* **ERD Build** (`.github/workflows/erd-build.yml` — on `push` to `main`): generates the database ER diagram from `docs/database/schema/schema.json` using `@liam-hq/cli` and deploys it to GitHub Pages.

## 11. Current state

Implemented: the database schema and its seeds, the company endpoints with their validation and error semantics, the EF Core model, and both test suites.

Not implemented yet: CRUD for the remaining tables (locations, sources, gases, units, scopes, categories, scopes_categories, gas_activity_sources, monthly_activity_levels and emissions); the emissions calculation itself; authentication and authorization; pagination; and front-end screens for the remaining tables.