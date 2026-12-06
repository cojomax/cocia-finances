# Local setup

How to get a development environment running. Local only: production uses Azure Key Vault (ADR-0005).

## Prerequisites

- .NET SDK (version pinned in `global.json`)
- Docker (with Compose)

## 1. Create `.env`

```sh
cp .env.example .env
```

Set `POSTGRES_PASSWORD` to any local-only password. `.env` is git-ignored; never commit it.

`.env` is read by **Docker Compose only**. .NET does not read it (see [How configuration flows](#how-configuration-flows)).

## 2. Start Postgres

```sh
docker compose up -d
```

Postgres listens on `127.0.0.1:5432`. Compose refuses to start if `POSTGRES_PASSWORD` is unset.

## 3. Copy the connection string into user secrets

```sh
./scripts/dev-secrets.sh
```

This sets `ConnectionStrings:Default` in .NET user secrets. The API and other projects share a `UserSecretsId`, so one run covers all. Re-run it whenever `.env` is changed.

Check it with:

```sh
dotnet user-secrets list --project apps/api/Cocia.Api
```

## How configuration flows

```
.env ──► docker compose ──► Postgres container
  │
  └──► scripts/dev-secrets.sh ──► user secrets ──► Solution projects
```

## Next

Apply database migrations: see [database-migrations.md](database-migrations.md).
