# TAMGL_V2 → TAMGLWEBAPI Connection

**Base URL** (`TAMGL_V2/src/contexts/Connection.ts`): hardcoded to `https://localhost:7033` (single active endpoint, no commented-out alternatives).

## API calls currently made (via axios, base URL + path)

| File | Method | Endpoint |
|---|---|---|
| `Authentication/AuthProvider.tsx` | GET | `/API/WebAPI/tblUserAll/GetLoginlALlUserInfo` |
| `contexts/GlobalClass.ts` | GET | `/API/WebAPI/GetEntryAutoNum` |
| `contexts/GlobalClass.ts` | GET | `/API/WebAPI/LoginUser/UserExist` |
| `contexts/GlobalClass.ts` | GET | `/API/VMACV/ListEntry/ListCompanyName` |
| `contexts/GlobalData.ts` | GET | `/API/WebAPI/GetListtblWarehouse` |
| `views/Register.tsx` | POST | `/API/WEBAPI/RegisterAppkey` |
| `views/Voucher/SalesOrder/SalesOrder.tsx` | POST | `/API/WEBAPI/Voucher/InsertMain6` |
| `views/Hooks/AutoNums.ts` | GET | `/API/WebAPI/GetAutoNum` |
| `views/Hooks/SalesmanCustomer.ts` | GET | `/API/SWMGLWebAPI/Import/SalesmanCustomer` |
| `views/Hooks/Products.ts` | GET | `/API/WebAPI/GetProducts` |
| `views/Hooks/Products.ts` | GET | `/API/WebAPI/GetIndProductsEncodeCostUP` |
| `views/Hooks/Products.ts` | GET | `/API/WebAPI/GetIndProductsEncode` |
| `views/Hooks/Products.ts` | GET | `/API/WebAPI/GetListtblUM` |
| `views/Hooks/Products.ts` | GET | `/API/WebAPI/GetListtblUM1` |

Note: inconsistent casing on route segments (`WebAPI` vs `WEBAPI`) — matches the mixed casing style already present in `TAMGLWEBAPI` controllers.
