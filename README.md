# Cocia Finances

A privacy-first personal finance app for a household: insight into spending, investments and estate, plus planning tools.

> **Status:** early development. Foundations and the walking skeleton are in progress; see [docs/plan.md](docs/plan.md).

## Features

- **Spending:** bank sync via Finverse, CSV and PDF statement imports, editable categorisation, trends, search and filtering.
- **Investments:** holdings and performance from Interactive Brokers (planned).
- **Estate:** assets, liabilities and net worth.
- **Planning:** goals, projections and retirement scenarios.
- **Household:** every account has an owner; everything can be filtered by person and account.
- **Multi-currency:** amounts stay in their original currency; totals and net worth are reported in USD.

Data stays in a self-owned Azure subscription, with sensitive fields encrypted using keys held in Key Vault.

## Architecture

| Component | Tech | Role |
|---|---|---|
| `apps/web` | React, Vite, TypeScript, shadcn/ui, TanStack | UI |
| `apps/bff` | ASP.NET Core (.NET 10) | Serves the SPA, owns the session, proxies to the API, SignalR |
| `apps/api` | ASP.NET Core (.NET 10), minimal APIs | Domain API, vertical slices, OpenAPI |
| `apps/worker` | .NET Worker Service | Bank syncs, FX rates, scheduled jobs |
| `libs/` | .NET class libraries | Domain logic, imports, Finverse client, EF Core data access |
| Database | PostgreSQL + EF Core | Primary store |
| `infra/` | Terraform | Azure Container Apps, PostgreSQL, Key Vault, ACR |

## Getting started

Prerequisites: the .NET SDK (pinned in `global.json`) and Docker.

```sh
cp .env.example .env          # set POSTGRES_PASSWORD
docker compose up -d          # start Postgres
./scripts/dev-secrets.sh      # copy the connection string into user secrets
```

Then apply migrations ([docs/database-migrations.md](docs/database-migrations.md)). Full details: [docs/local-setup.md](docs/local-setup.md).

## Documentation

- [Product spec](docs/spec.md)
- [Delivery plan](docs/plan.md)
- [Architecture decision records](docs/adr/)
- [Design system](docs/design-system/)
