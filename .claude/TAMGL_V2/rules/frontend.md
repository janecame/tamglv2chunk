# TAMGL_V2 Frontend Rules

TAMGL_V2 is the in-progress rewrite of the legacy TAMGL frontend. Vite + React 19 + TypeScript. Most functionality still only exists in `TAMGL` — only a handful of views are ported so far (Login, Register, dashboard, Voucher/SalesOrder).

## Stack
- **Build tool**: Vite (`npm run dev` on port 3000, `npm run build` runs `tsc -b && vite build`)
- **Components**: shadcn CLI (`components.json`), style `radix-nova`, base color `neutral`, icons via `lucide-react`
- **Primitives**: `radix-ui` and `@base-ui/react` under the hood
- **Styling**: Tailwind CSS v4 via `@tailwindcss/vite` (no `tailwind.config.js` — CSS-based config in `src/App.css`), `tailwind-merge`, `class-variance-authority` (cva) for variants, `tw-animate-css` for animation utilities
- **Fonts/theme**: `@fontsource-variable/geist`, `next-themes` (see `src/components/ui/theme-provider.tsx`) for light/dark mode
- **Tables**: `@tanstack/react-table` (not `react-data-table-component` like legacy TAMGL)
- **State**: Zustand — no Redux, no Context-based global state beyond auth
- **Toasts**: `sonner`

## Conventions
- Path alias `@/` maps to `src/` (see `vite.config.ts` / `tsconfig.app.json`)
- UI primitives (shadcn-generated) live in `src/components/ui/` — use/extend these before adding a new dependency for a common UI need (dialog, select, table, etc.)
- App-specific composite components live in `src/components-ui-react/` and `src/components/`
- Feature views live under `src/views/`, with data-fetching/business-logic hooks colocated per feature (e.g. `src/views/Voucher/SalesOrder/useSalesOrder.ts`, `src/views/Hooks/`)
- Routing is centralized in `src/router.tsx` via `createBrowserRouter`; protected routes wrap in `<AuthProvider>` + `<RequireAuth>` (`src/Authentication/`)
- API base URL is set in `src/contexts/Connection.ts` (`PlsConnect()`) — same pattern as legacy TAMGL's `ClsGetConnection.js` but TypeScript
- Follow existing `FldrX`/`ClsX`/`Frm*` naming only where it already appears in ported code — new TAMGL_V2 code otherwise follows standard React/TS naming, not the legacy per-developer-prefix convention

## When adding new UI
- Prefer shadcn CLI generation over hand-rolling primitives, to keep `radix-nova` style consistent
- Match existing component variant patterns (cva) rather than inline conditional className strings
- No test runner is configured yet in this project — don't assume Jest/Vitest tooling exists
