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

This sets `ConnectionStrings:Default` in .NET user secrets. The API and Worker share one `UserSecretsId`, so one run covers both. Re-run it whenever you change `.env`.

Check it with:

```sh
dotnet user-secrets list --project apps/api/Cocia.Api
```

## How configuration flows

```
.env ──► docker compose ──► Postgres container
  │
  └──► scripts/dev-secrets.sh ──► user secrets ──► Cocia.Api / Cocia.Worker
```

.NET builds configuration from these sources, later ones winning:

1. `appsettings.json`, then `appsettings.{Environment}.json`
2. User secrets (Development environment only)
3. Environment variables (`ConnectionStrings__Default`; `__` stands for `:`)
4. Command-line arguments

`.env` is not one of them, and .NET does not expand `${...}` inside config values. The script bridges the two: it loads `.env` into its own process and writes the finished connection string to user secrets. The password therefore lives in two places; `.env` is the source, user secrets is a copy.

### What the script does

The core is a standard POSIX idiom:

```sh
set -a; . ./.env; set +a
```

- `set -a` turns on "allexport": every variable assigned from then on is exported to child processes.
- `. ./.env` (`source` in bash/zsh) runs `.env` as shell code, so each `KEY=value` becomes a variable.
- `set +a` turns allexport off again.

Because it runs inside the script, nothing leaks into your terminal. If you run the idiom by hand, wrap it in a subshell, `( set -a; . ./.env; set +a; ... )`, or the password stays loaded until you close the shell.

`.env` must therefore be valid shell syntax: no spaces around `=`, and quote values containing spaces, `;` or `$`. Avoid the common `export $(cat .env | xargs)` variant; it breaks on comments, spaces and quotes.
