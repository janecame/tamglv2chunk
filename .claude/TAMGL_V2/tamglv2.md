# TAMGL_V2 — guidance for Claude Code

TAMGL_V2 is the in-progress rewrite of the legacy `TAMGL` frontend: Vite + React 19 + TypeScript, Tailwind v4, shadcn/radix-ui components, TanStack Table, Zustand. Only a handful of views exist so far (Login, Register, dashboard, Voucher/SalesOrder) — most functionality still lives only in `TAMGL`. It talks to the same `TAMGLWEBAPI` backend as the legacy app.

## Commands
```
cd TAMGL_V2
npm run dev      # vite dev server on port 3000
npm run build    # tsc -b && vite build
npm run lint     # eslint .
npm run preview
```
No test runner is configured in this project yet.

## Architecture and conventions
- Routing is defined centrally in `src/router.tsx` using `createBrowserRouter`; protected routes are wrapped in `<AuthProvider>` + `<RequireAuth>` (`src/Authentication/`).
- API base URL is set in `src/contexts/Connection.ts` (`PlsConnect()`), same pattern as the legacy app but TypeScript. Currently hardcoded to `https://localhost:7033` with no commented-out alternatives (unlike the legacy app's multi-environment list).
- UI primitives are shadcn-generated components under `src/components/ui/` (configured via `components.json`); app-specific composite components live in `src/components-ui-react/` and `src/components/`.
- Feature views live under `src/views/`, with data-fetching/business-logic hooks colocated per feature (e.g. `src/views/Voucher/SalesOrder/useSalesOrder.ts`, `src/views/Hooks/`).
- Path alias `@/` is configured (see `vite.config.ts` / `tsconfig.app.json`) for `src/`.

## Known TAMGLWEBAPI calls in use

See [api-list.md](api-list.md) for the current list of endpoints TAMGL_V2 calls (file, method, route). Note the inconsistent casing on route segments (`WebAPI` vs `WEBAPI`) — this matches the mixed casing already present in `TAMGLWEBAPI` controllers, not a bug to fix opportunistically.

See also [rules/frontend.md](rules/frontend.md) for additional frontend-specific rules.
