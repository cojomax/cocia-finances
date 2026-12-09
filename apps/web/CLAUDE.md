# Cocia Web

React + Vite + TypeScript SPA, served by the BFF (ADR-0002). See the root `CLAUDE.md` for conventions.

## Commands
Run from `apps/web`. Requires Node 26+ (`engines` in `package.json`) and pnpm.
- Install: `pnpm install`
- Dev server: `pnpm dev`
- Build: `pnpm build`
- Regenerate the API client from `apps/api/openapi/cociafin.json`: `pnpm gen:api` (`dev`, `build` and `check` run it first)
- Format: `pnpm format` (check only: `pnpm format:check`)
- Lint: `pnpm lint` (warnings fail; auto-fix: `pnpm lint:fix`)
- Tests: `pnpm test` (watch: `pnpm test:watch`)
- All checks (API codegen, format, lint, typecheck, tests): `pnpm check`

## TypeScript
- `erasableSyntaxOnly` is on: write only JavaScript plus types that can be erased, so every file transpiles by plain type removal (Vite/esbuild, and Node's native type stripping for `.ts` scripts).
- Not allowed, with the alternative to use:
  - `enum` / `const enum` → a string-literal union, or an `as const` object plus a derived type when runtime values are needed:
    ```ts
    export const Status = { Pending: "pending", Posted: "posted" } as const;
    export type Status = (typeof Status)[keyof typeof Status];
    ```
  - Constructor parameter properties (`constructor(private x: T)`) → declare the field and assign it in the constructor.
  - `namespace` with runtime code → an ES module.
  - `import x = require('x')` / `export =` → ES `import` / `export`.
- Everything type-level stays fine: `interface`, `type`, generics, `satisfies`, `as const`, `import type`, field modifiers (`private`, `readonly`).

## Code Conventions
- Formatting is owned by oxfmt (`.oxfmtrc.json`): semicolons, double quotes. Run `pnpm format` rather than hand-formatting; `pnpm check` fails on unformatted files. Markdown is not formatted.
- Use template literals for interpolation, not string concatenation (not enforced by tooling).
- `src/api/generated/` is Orval output: gitignored, never edited by hand, excluded from formatting. Change the API contract instead and run `pnpm gen:api`.
- Fetch server data through the generated `use…` hooks (TanStack Query). Call `apiFetch` (`src/api/client.ts`) only as Orval's mutator, never directly from components.
- Import from `src` via the `@/` alias, not long relative paths.
- `src/components/ui/` holds shadcn components, which export variants alongside components by design; `react/only-export-components` is off there only.
