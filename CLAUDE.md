# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Repository overview

This is a monorepo for TAMGL, a general-ledger / accounting system. The active working scope (see `.claudeignore`) is three projects that all talk to the same SQL Server database:

- **TAMGL** — legacy production frontend. Create React App (react-scripts 5), JS (not TS), Bootstrap 5 + react-bootstrap, react-data-table-component, ApexCharts, SweetAlert2. This is the app currently in use.
- **TAMGL_V2** — new frontend rewrite in progress. See [.claude/TAMGL_V2/tamglv2.md](.claude/TAMGL_V2/tamglv2.md) for commands, architecture, and conventions specific to this project.
- **TAMGLWEBAPI** — main backend API. ASP.NET Core 8 Web API, JWT bearer auth, `Microsoft.Data.SqlClient` for raw ADO.NET (no ORM). Both `TAMGL` and `TAMGL_V2` call into this.

The repo also contains `TAMGLAPIPrint`, `TAMGLPrint`, and `TAMGLSpeedLink` (a second print API, a WinForms print app, and a Xamarin mobile app respectively) — these are excluded via `.claudeignore` and out of scope for normal work here.

## Commands

### TAMGL (legacy CRA frontend)
```
cd TAMGL
npm start      # dev server (CRA)
npm run build  # production build
npm test       # react-scripts test (Jest, watch mode by default)
```
Run a single test file: `npm test -- src/path/to/File.test.js`

### TAMGL_V2 (Vite frontend rewrite)
See [.claude/TAMGL_V2/tamglv2.md](.claude/TAMGL_V2/tamglv2.md) for commands and conventions.

### TAMGLWEBAPI (ASP.NET Core API)
```
cd TAMGLWEBAPI
dotnet build
dotnet run             # launches on the URL in Properties/launchSettings.json, Swagger UI at /swagger in Development
```
No automated test project exists — verification is manual via Swagger or the frontend.

## Database access for Claude

A `.env` file at the repo root (gitignored, never commit it) holds read-only SQL Server credentials so Claude can query the live database directly when needed (e.g. to inspect schema, check data, or verify a fix):

```
SQLSERVER_HOST=WINSERVER\SQLEXPRESS
SQLSERVER_USER=Claude_ReadOnly
SQLSERVER_PASSWORD=...
SQLSERVER_DATABASE=TAMGL_BE
```

- Use these credentials with `sqlcmd` (or an equivalent SQL Server client) to connect and run queries against `TAMGL_BE` — do not hardcode these values elsewhere, and do not use this login for schema or data changes.
- **Never read, open, or use `TAMGLWEBAPI/FldrClass/ClsGetConnection.cs` for database access.** It contains hardcoded production connection strings/credentials and is excluded via `.claudeignore`. It must not be modified to point at `Claude_ReadOnly` either — leave it untouched.
- If `.env` is missing or the credentials stop working, ask the user rather than falling back to the app's own connection strings or `ClsGetConnection.cs`.

## Architecture and conventions

### Naming conventions (apply across both C# backends and the JS frontend)
- **`FldrX` folders** group related files by concern, e.g. `FldrClass`, `FldrModel`, `FldrController`, `FldrBasic`, `FldrChartsOfAccount`, `FldrBankRecon`, `FldrVouchers`. This convention is used in both the C# projects and the `TAMGL` React app's `src/` tree.
- **`ClsX` classes** are helper/service classes (not data models) — e.g. `ClsGetConnection`, `ClsAutoNum`, `ClsValidation`, `ClsAlert`. Both C# and the legacy JS frontend follow this prefix.
- **Per-developer prefixes on controllers/classes**: many controllers and helper classes are prefixed with a developer's first name (`Rodrigo*`, `Francis*`, `Jhed*`, `Allen*`, `Mobile*`) rather than by feature — e.g. `RodrigoInsertController`, `RodrigoAutoNumController`, `FrancisAutoNumController`, `JhedAutoNumController`, `ClsRodrigoAutoNum`. When adding new endpoints, match the naming pattern of whichever module you're extending rather than inventing a new feature-based name.

### Backend (TAMGLWEBAPI)
- Controllers use raw `Microsoft.Data.SqlClient` (`SqlConnection`/`SqlCommand`/`SqlDataReader`) directly inside controller action methods — there is no repository/service layer or ORM (no EF Core). Each action opens its own connection via `new SqlConnection(new ClsGetConnection().PlsConnect())`.
- `ClsGetConnection.PlsConnect()` returns a hardcoded connection string (multiple environments — Azure SQL "online" server, various local SQL Express instances — are kept commented out in the same method and swapped by hand). Connection strings and DB credentials are committed directly in source, not read from `appsettings.json` or environment variables — be careful not to leak or further hardcode credentials when editing this file.
- Auto-numbering for document/voucher IDs goes through dedicated `ClsXAutoNum` classes/controllers (e.g. `ClsAutoNum`, `ClsRodrigoAutoNum`, `FrancisAutoNumController`, `JhedAutoNumController`) rather than DB identity columns.
- Auth is JWT bearer (`JwtAuthenticatonManagerAllUser`), configured in `Program.cs` with issuer/audience validation disabled (signing-key validation only). CORS is wide open (`AllowAnyMethod().AllowAnyHeader().SetIsOriginAllowed(_ => true).AllowCredentials()`).
- Routes are set via explicit `[Route("API/...")]` attributes per action (not `[Route("api/[controller]")]`), grouped under prefixes like `API/ListEntry/...`, `API/ListOthers/...`, `API/Entry/...`, `API/Mobile...`.

### Frontend (TAMGL legacy)
- API base URL is centralized in `src/FldrClass/ClsGetConnection.js` — `PlsConnect()` returns the API origin (several environments listed as commented-out alternatives, one active). Update this when switching between local/online API targets.
- Auth/session state is managed via `AuthContext`/`AuthProvider` (`src/FldrClass/Auth.js`) plus `ClsSession`'s `userSessionCredentials` / `ExpireComponentToken` for session-expiry handling, backed by `react-router-dom` navigation (no external state library).
- Voucher/report forms follow the `Frm*` naming convention (e.g. `FrmCheckWriter`, `FrmCategoryAdd/Edit/List`) grouped under feature folders (`FldrVouchers`, `FldrBasic`, `FldrChartsOfAccount`, `FldrBankRecon`).
- Reusable UI building blocks live under `src/Component/ReusablesComponents` (data tables, inputs, checkboxes, voucher table editors) and are shared across the `Frm*` forms rather than each form rolling its own table/input.

### Frontend (TAMGL_V2 rewrite)
See [.claude/TAMGL_V2/tamglv2.md](.claude/TAMGL_V2/tamglv2.md) for architecture and conventions specific to this project.
