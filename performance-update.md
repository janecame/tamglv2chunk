# Product Catalog Performance Update (TAMGL_V2 + TAMGLWEBAPI)

## Context

The Sales Order page (`/sales-order`) was rebuilt into a POS-style flow: pick
warehouse/customer → browse a product card grid → tap to add to cart. The
first pass of the new **Product Catalog** grid reused the existing product
endpoints, which caused visible lag when opening the catalog and when typing
in the search box. This doc covers the fix.

## The old (non-performant) path

**Backend** — `TAMGLWEBAPI/Controllers/FrancisListController.cs`

```csharp
[HttpGet]
[Route("API/WebAPI/GetProducts")]
public async Task<List<ClsModelProducts>> GetProducts(string cncode)
{
    var query = @"SELECT StockNumber, StockDesc, IB, Piece, Active 
                  FROM tblStocks 
                  WHERE Active = 1 AND CNCode = @CNCode 
                  ORDER BY StockDesc";
    // ... returns every active product for the company, no LIMIT/OFFSET
}
```

`GetProductsSearch` (also still present) is a step better but still capped
with a blind `TOP 50` and no total count, so it can't drive real pagination:

```csharp
var query = @"SELECT TOP 50 StockNumber, StockDesc, IB, Piece, Active
              FROM tblStocks
              WHERE Active = 1 AND CNCode = @CNCode AND StockDesc LIKE @SearchTerm
              ORDER BY StockDesc";
```

**Frontend** — the catalog called `GetProducts()` once on mount and rendered
the *entire* result set into the card grid client-side. Any search/filtering
happened in-browser over the full array.

### Why it was slow
- Every catalog open pulled the whole active product list for the company
  over the wire and into memory, regardless of how many the user would ever
  scroll to.
- The DOM had to mount a card for every product in the list at once — no
  virtualization, no pagination — so render cost scaled with total catalog
  size, not with what was visible.
- No total-row-count was available anywhere, so there was no way to page
  without a second round trip, and `TOP 50` search results silently dropped
  matches past the 50th with no indication more existed.

## The new (paged) path

**Backend** — new endpoint added alongside the old ones (old ones left
untouched for compatibility):

```csharp
[HttpGet]
[Route("API/WebAPI/GetProductsPaged")]
public async Task<ClsModelProductsPaged> GetProductsPaged(
    string cncode, string searchTerm = "", int page = 1, int pageSize = 12)
{
    var offset = (Math.Max(page, 1) - 1) * pageSize;
    var query = @"SELECT StockNumber, StockDesc, IB, Piece, Active, COUNT(*) OVER() AS TotalCount
                  FROM tblStocks
                  WHERE Active = 1 AND CNCode = @CNCode AND StockDesc LIKE @SearchTerm
                  ORDER BY StockDesc
                  OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";
    // ... returns only `pageSize` rows + true TotalCount, in one round trip
}
```

New model (`TAMGLWEBAPI/FldrModel/ClsModelGetSomething.cs`):

```csharp
public class ClsModelProductsPaged
{
    public List<ClsModelProducts>? Items { get; set; }
    public int TotalCount { get; set; }
}
```

**Frontend** — `views/Hooks/Products.ts` gained `GetProductsPaged(searchTerm,
page, pageSize)`, and `ProductCatalog.tsx` now:
- Tracks `page` / `totalCount` in state, requests `PAGE_SIZE = 12` rows at a
  time.
- Debounces search input 250ms before refetching (`setTimeout` + cleanup in
  the fetch effect) instead of filtering a fully-loaded in-memory array.
- Resets to page 1 on search change (done inline in the input's `onChange`
  handler, not a separate effect, to avoid a `react-hooks/set-state-in-effect`
  lint warning from cascading renders).
- Renders "Page X of Y · N products" with Prev/Next buttons driven by the
  server's `totalCount`.

### Why it's faster
- `COUNT(*) OVER()` + `OFFSET/FETCH` gets both the page of rows and the true
  total count in a **single** round trip — no second query needed to know how
  many pages exist.
- Only 12 rows cross the wire and get mounted as cards per page, so both
  network payload and render cost are constant regardless of catalog size.
- Debounced search means keystrokes don't each trigger a request; only the
  settled search term does, and each request is still capped to a page.

## Net effect

| | Old (`GetProducts` / `GetProductsSearch`) | New (`GetProductsPaged`) |
|---|---|---|
| Rows returned | All active products (or blind `TOP 50` for search) | Exactly `pageSize` (12) |
| Total count available | No | Yes, via `COUNT(*) OVER()` in the same query |
| Round trips to paginate | N/A (no real pagination) | 1 per page |
| Cards mounted at once | Entire result set | 12 |
| Search behavior | Client-side filter over fully-loaded array, or server `TOP 50` with silently truncated results | Server-side `LIKE` filter, debounced, always paged with accurate counts |


## Status
- `tsc -b` and `eslint` clean on all touched files.
- Backend compiles clean; the local `TAMGLWEBAPI` dev process needs a restart
  to pick up `GetProductsPaged` (it wasn't running the new build at the time
  this was written).
- Old `GetProducts` / `GetProductsSearch` endpoints were left in place
  (not removed) — other callers may still depend on them; only the Sales
  Order catalog was migrated to the paged endpoint.
