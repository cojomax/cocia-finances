# Cocia Finances

Personal finance app: insight into spending, investments and estate, plus planning tools.

## Status
POCs exist for CSV import, PDF parsing (PdfPig) and Finverse; main projects not initialised yet. Delivery plan: `docs/plan.md`. Product intent lives in `docs/spec.md`; decisions in `docs/adr/`.
Read both (and `docs/plan.md`) before planning any feature.

## Stack
- Frontend: React + Vite + TypeScript; TanStack Query for server state (ADR-0001). UI: shadcn/ui (Base UI primitives) + Tailwind, tables via TanStack Table (shadcn Data Table), charts via shadcn charts (Recharts); screens use our wrapper components (ADR-0008)
- Web server: ASP.NET Core BFF (.NET 10): serves the SPA, owns the session, proxies to the API, SignalR (ADR-0002)
- Backend: ASP.NET Core API (.NET 10) + .NET Worker Service for syncs and scheduled jobs (ADR-0002)
- Backend structure: minimal APIs, vertical slices in apps, pure domain/shared code in `libs/`, no mediator (mediator-ready handlers) (ADR-0009)
- Frontend tooling: pnpm (pinned via `packageManager` in `apps/web/package.json`); commit `pnpm-lock.yaml` only, never `package-lock.json`
- API contract: built-in OpenAPI document generated at build time to `apps/api/openapi/Cocia.Api.json` (committed); Orval generates TS types + TanStack Query hooks; Scalar in Development (ADR-0011)
- Database: PostgreSQL via EF Core (migrations from day one)
- Testing: xUnit v3, Testcontainers, Vitest, Playwright
- Containers: Docker (Compose locally)
- Hosting: Azure Container Apps, Azure Database for PostgreSQL, Key Vault, ACR, managed identities (ADR-0005)
- Infrastructure as code: Terraform in `infra/`, remote state in Azure Storage, applied from GitHub Actions via OIDC (ADR-0006)
- Source/CI: GitHub + GitHub Actions; AI review on PRs
- External services: Finverse (banks), IBKR gateway (investments, v2), FX rates: Open Exchange Rates + Frankfurter/ECB (ADR-0007)
Update this section (and add an ADR) as each choice is made.

## Rules
- Never read a .env file.
- Always check with me before reading or using a password.

## Git Preferences

### Branches

#### Naming

There are no feature number or bug tickets, so an alternative strategy will be used for now:
All branch names will follow this format: `bc/{type}/{xxx}-{description}`, where
- `{type}` is 'chore', 'bug', or another conventional commit type.
- `{xxx}` is a three-digit number starting from 001, per type.
- `{description}` should describe the work, very succinctly, using kebab case.
- Example: `bc/chore/001-setup-docker`

### Pull Requests
- Only I am allowed to merge branches into `main`. You may create pull requests and review mine.
- Title: use a conventional commit prefix followed by a description of the task. e.g. `chore: add first migration` and `docs: add README`.


## Layout
- Repo root: shared Claude config (`.claude/`), this file, `docs/`.
- Apps: `apps/web`, `apps/bff`, `apps/api`, `apps/worker`; infrastructure in `infra/`.
- Shared .NET libraries in `libs/`: `Cocia.Domain` (pure: no EF/ASP.NET/I/O), `Cocia.Imports`, `Cocia.Finverse`, `Cocia.Data` (EF Core), `Cocia.TestData` (ADR-0009).
- API features: `apps/api/Features/<Area>/<UseCase>.cs`.
- Each project gets its own `CLAUDE.md` for project-specific commands and conventions.

## Commands
Create Pull Request: `gh pr create --base main --head <branch-name> --title <title>`

## Workflow
1. Non-trivial work starts in Plan Mode (or via the `planner` agent). Get approval before editing.
2. Write or update tests first (`test-writer` agent), then implement until they pass.
3. Before opening a PR: run `code-reviewer`, and `security-reviewer` for anything touching money, auth, imports or personal data.
4. Significant decisions get an ADR in `docs/adr/` (copy `0000-template.md`).

## Conventions

### Code & Data

- Money (ADR-0010): never floating point. C# `decimal`, Postgres `numeric(19,4)`, always via the strict `Money` type (no more decimals than the currency's ISO 4217 minor unit; round explicitly with `Money.Round`). Amounts stay in their original currency; USD is the reporting currency (ADR-0003). Convert and sum at full precision, round once at the end. Negative = money out of the account.
- IDs: UUIDv7 (`Guid.CreateVersion7()`) for every table. Source IDs (e.g. Finverse's) are stored as `source_key` on raw rows, never used as keys.
- Dates (ADR-0010): calendar dates (`posted_date`, `value_date`) are `DateOnly` / `date`; moments in time are `DateTimeOffset` / `timestamptz` in UTC. Never Postgres `timestamp` or `DateTime.Now`: inject `TimeProvider`. "Today" and month boundaries are computed in Africa/Johannesburg; convert to local time only for display.
- Entity properties of type string (used by EF Core) should be assigned a max length. 

### Practices

- Imports: always keep the raw source payload (text, unparsed) and original files; canonical transactions must be rebuildable from them.
- Real financial data never goes into fixtures, tests, logs, screenshots or commits. Use synthetic data.
- Secrets: dotnet user secrets locally; Azure Key Vault in production (managed identity). Never hard-code keys or commit env files.
- UI follows the design system in `docs/design-system/` (README = rules, `tokens.json` = source of truth, `tokens.css` generated from it). Read its README before building UI. Browsable copy: https://claude.ai/artifact/NSv7scAqkJAVuMrooXjRYf
- Backend slices (ADR-0009): one file per use case with a `Command`/`Query` record, a `Handler` class with a single `Handle(request, ct)` method, and `Map(RouteGroupBuilder)`. Endpoints stay thin: no business logic in lambdas. Handlers never call other handlers; shared logic goes in `Cocia.Domain`.
- Small, focused PRs; one feature or fix each
