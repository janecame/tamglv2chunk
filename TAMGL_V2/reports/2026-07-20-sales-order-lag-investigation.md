# Sales Order Page — UI Lag Investigation

**Date:** 2026-07-20
**Scope:** `/sales-order` (TAMGL_V2), backing endpoints in TAMGLWEBAPI
**Trigger:** Reported delay when selecting inputs (e.g. Product combobox) or clicking "Add Product", on local dev.

## Issues found and fixes

### 1. Render-body network call (fixed)
**File:** `src/views/Voucher/SalesOrder/SalesOrder.tsx`
`GetAutoNum6().then(...)` was called directly in the component render body instead of inside `useEffect`. Every re-render fired a new network request and a new `setAutoNum` state update, which triggered another re-render — a self-sustaining loop.
**Fix:** moved the call into the existing `useEffect(() => {...}, [])` so it only runs once on mount.

### 2. Zustand store subscribed without selectors (fixed)
**Files:** `SalesOrder.tsx`, `Forms/Main1Input.tsx`, `Forms/Main2Input.tsx`, `Forms/TableOrders.tsx`
All four components called `useSalesOrderStore()` with no selector, so editing *any* field in the store re-rendered *all four* components on every keystroke.
**Fix:** converted all four to `useShallow` selectors that pick only the fields each component actually reads:
- `SalesOrder.tsx` — subscribes only to the stable `setField` action; reads `salesOrder`/`items` via `useSalesOrderStore.getState()` inside `handleSubmit` (never used in JSX).
- `Main1Input.tsx` — selects `tDate, whCode, controlNo, reference, term, remarks, poNum, setField`.
- `Main2Input.tsx` — selects `row0 (subModelTblMain7[0]), whCodeObj, setSubModel, addItem`.
- `TableOrders.tsx` — selects `items, removeRow`.

### 3. Combobox filtering with no debounce/memoization (fixed)
**File:** `src/components-ui-react/ReusableComboBox.tsx`
Every keystroke ran `.filter()` over the full items array and re-rendered the whole result list synchronously, with no memoization.
**Fix:** added a 150ms debounced `searchTerm` state and wrapped filtering in `useMemo`.

### 4. `pointerEvents`/`overflow` `setTimeout` hack (removed, confirmed redundant)
**File:** `Forms/Main2Input.tsx`
A `setTimeout(() => { document.body.style.pointerEvents/overflow = "auto" }, 100)` ran after product selection — a workaround for the page appearing to lock up right after selecting a product.
**Verified via Playwright** (`bodyPointerEventsBlockedForMs`): measured `0` both with the hack present and after removing it, once fix #2 was in place. Confirms this was a symptom of the re-render storm (#2), not an independent Base UI bug. Hack removed.

### 5. Unbounded product list — 5,077 rows fetched and rendered client-side (in progress)
**Files:** `TAMGLWEBAPI/Controllers/FrancisListController.cs` (`GetProducts`), `src/components-ui-react/ReusableComboBox.tsx`, `src/views/Voucher/SalesOrder/Forms/Main2Input.tsx`
This is the dominant remaining lag source. `GetProducts` returns **all 5,077 active products** for the company with no pagination or search filter. Even with the debounce fix (#3), a broad keystroke like "a" still matched ~5,000 products and took ~1.9s to filter + render as real DOM nodes (measured empirically, not virtualized).

**Fix in progress:**
- Added `GET /API/WebAPI/GetProductsSearch?cncode=&searchTerm=` to `FrancisListController.cs` — server-side `WHERE StockDesc LIKE @SearchTerm` with `TOP 50`, so the API never returns more than 50 matches.
- Added `GetProductsSearch(searchTerm)` to `src/views/Hooks/Products.ts`.
- Extended `ReusableCombobox` with an optional `onSearch` prop — when provided, filtering is delegated to the async server call instead of client-side `.filter()` on a preloaded list (existing Warehouse/Customer/UM comboboxes are unaffected — they don't pass this prop and keep their original client-filtered behavior).
- `Main2Input.tsx`'s product combobox now passes `onSearch={GetProductsSearch}` and no longer eagerly fetches the full 5,077-row list on mount.

**Status:** implemented, **not yet verified** — needs the locally running `TAMGLWebAPI.exe` restarted to pick up the new controller endpoint (it's running outside a `dotnet watch` process, likely launched from Visual Studio), then a re-run of the Playwright lag test.

## Related issues found, not part of this fix (flagged, unresolved)

### Customer dropdown returns 400 (data issue, not code)
`GET /API/SWMGLWebAPI/Import/SalesmanCustomer` 400s with `strURISMCode` empty. Root cause: the logged-in test user's `tblUser.SMCode` is blank/NULL in the DB, and the backend's required-field validation rejects the empty value. This needs a DB data correction (assign a valid `SMCode` to the test user matching a real value in `ViewListCustomer`) — not a code bug, not actioned.

### Pre-existing type mismatch in `AuthProvider.tsx`
`UserSessionData.userCode: number` is not assignable to `ModelUserSession.userCode: string`. Pre-existing, unrelated to the lag work. Flagged, not yet fixed or declined by the user.

## Verification method
All fixes above (except #5, pending) were verified empirically via a headless Playwright script (not just read/asserted from code) measuring: time-to-filter after a keystroke, number of rendered combobox options, and how long `document.body`'s `pointer-events` stayed `none` after a selection.
