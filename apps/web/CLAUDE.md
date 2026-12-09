# Cocia Web

React + Vite + TypeScript SPA, served by the BFF (ADR-0002). See the root `CLAUDE.md` for conventions.

## Commands
Run from `apps/web`. Requires Node 26+ (`engines` in `package.json`) and pnpm.
- Install: `pnpm install`
- Dev server: `pnpm dev`
- Build: `pnpm build`
- All checks (API codegen, lint, typecheck, tests): `pnpm check`

## TypeScript
- `erasableSyntaxOnly` is on: write only JavaScript plus types that can be erased, so any file can run under Node's native type stripping.
- Not allowed, with the alternative to use:
  - `enum` / `const enum` → a string-literal union, or an `as const` object plus a derived type when runtime values are needed:
    ```ts
    export const Status = { Pending: 'pending', Posted: 'posted' } as const;
    export type Status = (typeof Status)[keyof typeof Status];
    ```
  - Constructor parameter properties (`constructor(private x: T)`) → declare the field and assign it in the constructor.
  - `namespace` with runtime code → an ES module.
  - `import x = require('x')` / `export =` → ES `import` / `export`.
- Everything type-level stays fine: `interface`, `type`, generics, `satisfies`, `as const`, `import type`, field modifiers (`private`, `readonly`).
