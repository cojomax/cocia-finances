# Database migrations

How to create and apply EF Core migrations. Set up a local environment first ([local-setup.md](local-setup.md)).

## Which projects are involved

`dotnet ef` works with two projects. Ours are different, so every command passes both.

| Option | Project | What it's for |
|---|---|---|
| `--project` (the target) | `libs/Cocia.Data` | Holds `AppDbContext` and the `Migrations/` folder. It's the *migrations assembly*: migration files are written here and EF loads them from here at runtime. |
| `--startup-project` | `apps/api/Cocia.Api` | The app EF builds and runs at design time to get a fully configured `AppDbContext`: Npgsql, snake_case naming, and `ConnectionStrings:Default` from user secrets. |

Cocia.Data is a plain class library with no host or configuration, so EF can't build the context from it alone. Cocia.Api supplies that through `AppHost`.

What each command uses:

| Command | From Cocia.Data | From Cocia.Api |
|---|---|---|
| `migrations add` | Writes the migration files and the model snapshot | Supplies the configured context to compare the model against |
| `database update` | Supplies the compiled migrations | Supplies the connection string and provider |

"Startup project" here is the EF option, not the project your IDE launches on F5.

## Prerequisites

- Postgres is running and `ConnectionStrings:Default` is in user secrets (see [local-setup.md](local-setup.md)).
- The `dotnet-ef` tool is installed: `dotnet tool restore` (it's pinned in the repo's tool manifest).
- Cocia.Api references `Microsoft.EntityFrameworkCore.Design` (it already does; don't remove it).

## Commands

Run these from the repo root.

```sh
# Add a migration
dotnet ef migrations add <Name> \
  --project libs/Cocia.Data \
  --startup-project apps/api/Cocia.Api

# Apply pending migrations to the local database
dotnet ef database update \
  --project libs/Cocia.Data \
  --startup-project apps/api/Cocia.Api

# Remove the last migration (only if it hasn't been applied anywhere)
dotnet ef migrations remove \
  --project libs/Cocia.Data \
  --startup-project apps/api/Cocia.Api

# Generate an idempotent SQL script (e.g. to review or deploy)
dotnet ef migrations script --idempotent \
  --project libs/Cocia.Data \
  --startup-project apps/api/Cocia.Api
```

## Troubleshooting

### "Your target project 'Cocia.Api' doesn't match your migrations assembly 'Cocia.Data'"

EF was told to write migrations into Cocia.Api, usually because the command was run from `apps/api/Cocia.Api` without `--project`. The migrations assembly defaults to the one containing the `DbContext`, which is Cocia.Data. Use the commands above.

Don't follow the error's suggestion to call `MigrationsAssembly("Cocia.Api")`. Migrations belong in Cocia.Data so the Worker can share them with the API (ADR-0009).

### "Connection string 'Default' is not configured"

EF runs the Cocia.Api host to build the context, and `AppHost` throws without a connection string. Run `./scripts/dev-secrets.sh` (see [local-setup.md](local-setup.md)).
