# ADR 0011: API contract: OpenAPI document + Orval-generated client

- Status: accepted
- Date: 2026-12-07

## Context
The React app (ADR-0001, ADR-0008) calls the API through the BFF (ADR-0002). C# and TypeScript must not drift apart: a change to a response shape should fail the frontend's type-check, not production. ADR-0001 and ADR-0008 left the client generator open.

## Options considered
OpenAPI document:
1. Swashbuckle: pros: long-established. cons: dropped from .NET templates since .NET 9; third-party.
2. `Microsoft.AspNetCore.OpenApi`: pros: built in, maintained by Microsoft, understands minimal APIs and `TypedResults`, OpenAPI 3.1 in .NET 10. cons: newer, fewer extension examples.

Client generator:
1. Kiota (Microsoft): pros: multi-language, enterprise-backed. cons: own request-builder style; no TanStack Query integration.
2. NSwag: pros: mature, .NET-centric. cons: class-based clients, heavier output.
3. openapi-typescript: pros: types only, tiny. cons: hooks and fetch wrappers written by hand.
4. Orval: pros: generates types **and TanStack Query hooks** (`useListInstitutions()`); custom fetch "mutator"; popular in React codebases. cons: another config file; generated hook style is Orval's.

## Decision
**Document**
- `Microsoft.AspNetCore.OpenApi` in `Cocia.Api`: `AddOpenApi()` + `MapOpenApi()` (runtime document at `/openapi/v1.json`).
- **Generated at build time** with `Microsoft.Extensions.ApiDescription.Server` (`PrivateAssets="all"`) into `apps/api/openapi/Cocia.Api.json` (`OpenApiGenerateDocuments`, `OpenApiDocumentsDirectory`). **This file is committed**: PRs show API changes as a diff, and the frontend generates from it without a running API.
- **Scalar** (`Scalar.AspNetCore`) as the interactive API reference, **Development only**.
- Startup code must not touch the database during document generation (no seeding or migrations on normal startup; see `seed` command).

**Endpoint conventions** (so the document, and the client, are good)
- Every endpoint has `.WithName("<UseCase>")`: becomes the generated function/hook name.
- Return `TypedResults` / `Results<…>` so response types and status codes appear without manual `.Produces<T>()`.
- Each slice defines its own `Response` record; domain entities are never returned.
- Route groups carry `.WithTags("<Area>")`.
- Enums serialise as strings (configured once in JSON options).

**Client**
- **Orval** in `apps/web`, configured in `orval.config.ts`, reads `../api/openapi/Cocia.Api.json`.
- Generates TypeScript types + **TanStack Query hooks** into `src/api/generated/` (one file per tag). Generated code is **not committed** and never edited by hand; `pnpm gen:api` regenerates it; the `dev` and `build` scripts run it first (chained explicitly, not via pre-scripts), and CI runs it before typecheck.
- A custom fetch mutator (`src/api/client.ts`) sends requests to the BFF (`/api` base path, same-origin cookies), and is the one place for error handling.

**CI**
- After `dotnet build`, fail if `apps/api/openapi/Cocia.Api.json` differs from the committed file (the document was not regenerated).
- The web job runs `gen:api` before lint, typecheck and test, so an incompatible API change fails the frontend build.

## Consequences
- Changing a `Response` record → rebuild → regenerated client → TypeScript errors wherever the old shape was used.
- `Program.cs` must stay safe to start without a database (document generation runs it at build time).
- The BFF only proxies, so it needs no client; if it ever must call the API itself, generate a C# client from the same document.
- Switching generators later only affects `apps/web/src/api/`: the OpenAPI document is the stable contract.
