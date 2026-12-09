# Cocia.Api

ASP.NET Core API (.NET 10), minimal APIs with vertical slices (ADR-0009). See the root `CLAUDE.md` for conventions.

## Commands
- Build (also regenerates the OpenAPI spec): `dotnet build apps/api/Cocia.Api`
- Run: `dotnet run --project apps/api/Cocia.Api`

## OpenAPI spec
- `apps/api/openapi/cociafin.json` is generated on every build and committed. Never hand-edit it.
- Commit the regenerated file with any change that alters endpoints or their request/response types.
- On merge conflicts in the spec: take either side, rebuild, commit the result.
- Generation runs the app's entry point at build time. Keep startup free of database or other I/O work, or skip it when the entry assembly is `GetDocument.Insider`.
