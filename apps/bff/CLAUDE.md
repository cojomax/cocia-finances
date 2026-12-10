# Cocia.Bff

ASP.NET Core Backend-for-Frontend (.NET 10, ADR-0002). The only public service: the browser talks to the BFF and nothing else. See the root `CLAUDE.md` for conventions.

## Commands
- Build: `dotnet build apps/bff/Cocia.Bff`
- Run: `dotnet run --project apps/bff/Cocia.Bff` (`http` profile, http://localhost:5018)
- Tests: `dotnet test --project tests/Cocia.Bff.Tests`
- Publish (with the SPA): `dotnet publish apps/bff/Cocia.Bff -c Release -o out/bff`. Needs Node + pnpm (see `apps/web/CLAUDE.md`).

## What it does
| Path | Handled by |
|---|---|
| `/api/{**rest}` | YARP: forwarded to Cocia.Api as `/{rest}` (prefix stripped), method, query, body and status unchanged |
| `/health/live` | The BFF's own liveness check (does not call the API) |
| anything else | Static files from `wwwroot`, falling back to `index.html` for client-side routes |

- Routes and transforms live in `appsettings.json` under `ReverseProxy`. Prefer config over code for proxy changes.
- `/api/*` never falls back to `index.html`: an unknown API path returns the API's own 404.
- If the API is unreachable, the BFF returns 502.
- Caching: `index.html` (and the fallback) is sent with `Cache-Control: no-cache`; `/assets/*` (Vite-fingerprinted) with `public, max-age=31536000, immutable`.

## Configuration
- API address: `ReverseProxy:Clusters:api:Destinations:default:Address`.
  - Development: `http://localhost:5077` (Cocia.Api's `http` profile) in `appsettings.Development.json`.
  - Containers / Azure: set the env var `ReverseProxy__Clusters__api__Destinations__default__Address`.
  - Left empty, the BFF refuses to start (`No address found for destination 'default' on cluster 'api'`).
- `wwwroot` is not committed. Locally, use the Vite dev server instead (below).

## Production build (SPA in `wwwroot`)
`dotnet publish` runs the `CfinPublishWebApp` target in `Cocia.Bff.csproj`: `pnpm install --frozen-lockfile` and `pnpm build` in `apps/web`, then publishes `apps/web/dist/**` as `wwwroot/**` (source maps excluded). `dotnet build` / `dotnet run` never build the web app.
- Publish fails if the web build fails or produces no `index.html`.
- The project's own `wwwroot/` is never published (it may hold a stale build): the output's `wwwroot/` comes only from the web build.
- Every publish runs `pnpm install` and the full web build (no incremental check), so it touches your `apps/web/node_modules` and regenerates `src/api/generated`.
- `-p:CfinSkipWebBuild=true` publishes without the SPA (no `wwwroot/` in the output). Use it in a Dockerfile that builds the web app in a Node stage and copies `dist` into `/app/wwwroot`, so the .NET SDK image needs no Node.
- Anywhere that publishes with the web build (CI runner, Docker Node stage) needs Node 26+, the pinned pnpm (corepack or `pnpm/action-setup`), and `apps/api/openapi/cociafin.json`: `pnpm build` runs `gen:api` first, so a Docker build context needs `apps/api/openapi/`, not just `apps/web`.

Run the published build locally (from its own folder: the content root, and so `wwwroot`, is the working directory, not the DLL's folder):
```sh
dotnet publish apps/bff/Cocia.Bff -c Release -o out/bff
cd out/bff
ReverseProxy__Clusters__api__Destinations__default__Address=http://localhost:5077 \
ASPNETCORE_URLS=http://localhost:5018 \
  dotnet Cocia.Bff.dll
```
`wwwroot` must exist when the BFF starts; if it's missing, no static files (and no SPA fallback) are served until a restart.

## Local development
Browser → Vite (`pnpm dev`, :5173, HMR) → BFF (:5018) → Cocia.Api (:5077). Vite proxies `/api` to the BFF unchanged, keeping the browser's `Host` (no `changeOrigin`); the BFF strips the prefix. The web app never knows the API's address.

`AllowedHosts` in Development is localhost-only, and Vite forwards the browser's `Host`. So opening the dev server from another device (`pnpm dev --host`, then `http://192.168.x.x:5173`) gets 400 on every `/api` call. When you need that, add the host for your machine only, without committing it: e.g. `dotnet user-secrets set AllowedHosts "localhost;127.0.0.1;[::1];192.168.x.x" --project apps/bff/Cocia.Bff` (needs a `UserSecretsId` on the project), or the env var `AllowedHosts=...` when running the BFF.

## Logging
`Yarp` logs at Warning: at Information it logs every proxied URL including the query string, which will carry financial filter values (no financial data in logs).

## Not yet here
- **No external ingress before Phase 2 auth.** Everything under `/api/*` is forwarded anonymously, so until login ships the BFF must stay private (or behind IP restriction / ACA Easy Auth). Never deploy with `ASPNETCORE_ENVIRONMENT=Development` (it exposes `/api/openapi`).
- OIDC login and the cookie session (Phase 2). When added:
  - proxy the auth paths (e.g. `/signin-oidc`, `/bff/*`) from Vite the same way as `/api` (no `changeOrigin`), so redirect URIs use the Vite origin;
  - strip `Cookie` and `Authorization` on the `api` route, attach the BFF's own token, and drop `Set-Cookie` from API responses;
  - require an anti-CSRF header (e.g. `X-CSRF: 1`) on `/api/*`, plus a `SameSite` session cookie.
- BFF → API service-to-service auth (ADR-0002 consequences).
- Before the first Azure deploy: `UseForwardedHeaders` (`XForwardedFor | XForwardedProto`, known networks limited to the ACA environment), a concrete `AllowedHosts`, and security headers (HSTS, CSP, `nosniff`, `frame-ancestors`, `Referrer-Policy`). Don't ship source maps in `wwwroot`.
  - **`AllowedHosts` vs health probes:** host filtering runs before every endpoint, `/health/live` included. ACA probes call the container directly, so their `Host` is the container IP/name, not the public hostname; with a strict `AllowedHosts` they get 400 and ACA restarts the app. Set a `Host` header on the probe (ACA probes support custom headers) or list the probe's host. Same for Compose: a container calling the BFF by service name sends `Host: bff`.
- SignalR hub.
- Narrowing which API paths are exposed: today everything under `/api/*` is forwarded, including the API's `/health/*` and, in Development, `/openapi`.
