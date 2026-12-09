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

## 4. Apply migrations

See [database-migrations.md](database-migrations.md).

## 5. Seed sample data (optional)

```sh
dotnet run --project apps/api/Cocia.Api -- seed
```

This applies any pending migrations, fills the local database with synthetic data, then exits without starting the web server. The seed data lives in `apps/api/Cocia.Api/Development/Seeder.cs`.

- **Development only.** The API throws if `seed` is passed in any other environment. `dotnet run` uses the `http` launch profile, which sets `ASPNETCORE_ENVIRONMENT=Development`.
- **Migrates first.** You can skip step 4, because seeding creates the database if needed and applies every pending migration. That includes one you've just added and may still want to change. If so, roll it back with `dotnet ef database update <PreviousMigration>` (same `--project`/`--startup-project` flags) before `migrations remove`.
- **`seed` must be the first argument** after `--`.
- **Safe to re-run.** If the database already has institutions, it skips seeding and logs that it did. To start over, drop the database and run `seed` again:

  ```sh
  dotnet ef database drop --force \
    --project libs/Cocia.Data \
    --startup-project apps/api/Cocia.Api
  ```

Seed data must stay synthetic: never add real institution or account details.

## 6. Run the app

Three processes, each in its own terminal:

```sh
dotnet run --project apps/api/Cocia.Api   # API on http://localhost:5077
dotnet run --project apps/bff/Cocia.Bff   # BFF on http://localhost:5018
cd apps/web && pnpm dev                    # SPA on http://localhost:5173
```

Open http://localhost:5173. Requests flow:

```
browser ──/api/*──► Vite (:5173) ──► BFF (:5018) ──strips /api──► API (:5077) ──► Postgres
```

The web app only ever calls `/api/*` on its own origin; only the BFF knows where the API is (see `apps/bff/CLAUDE.md`).

## How configuration flows

```
.env ──► docker compose ──► Postgres container
  │
  └──► scripts/dev-secrets.sh ──► user secrets ──► Solution projects
```
