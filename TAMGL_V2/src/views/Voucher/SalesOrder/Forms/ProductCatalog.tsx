import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import { ChevronLeft, ChevronRight, Search } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { InputGroup, InputGroupAddon, InputGroupInput } from "@/components/ui/input-group";
import { Button } from "@/components/ui/button";
import { useShallow } from "zustand/react/shallow";
import { useSalesOrderStore } from "../useSalesOrder";
import {
    GetProductsPaged,
    GetProductsUM1,
    GetProductsUM2,
    GetProductsSellingPriceEncode,
} from "@/views/Hooks/Products";
import { fetchData } from "@/contexts/ReusableFetching";
import { CustomizeError, ErrorToast } from "@/contexts/Sileos";
import { ProductsInterface, ProductUM1, ProductUM2 } from "../SalesOrderInterface";
import ProductCard from "./ProductCard";
import ProductDetailDialog, { LineDetails } from "./ProductDetailDialog";

const PAGE_SIZE = 12;

/** The cart line for this product+um, read from the store at call time so the card
 *  handlers don't change identity on every cart edit (which re-renders every card). */
const findCartLine = (product: ProductsInterface, um: string) =>
    useSalesOrderStore
        .getState()
        .items.find(
            (item) =>
                item.stockNumber?.stockNumber === product.stockNumber &&
                item.um === um,
        ) ?? null;

const ProductCatalog = () => {
    const { whCode, items, addItemDirect, upsertItemDetailed } =
        useSalesOrderStore(
            useShallow((s) => ({
                whCode: s.salesOrder.whCode,
                items: s.items,
                addItemDirect: s.addItemDirect,
                upsertItemDetailed: s.upsertItemDetailed,
            })),
        );

    const cartQtyByStock = useMemo(() => {
        const map: Record<string, number> = {};
        for (const item of items) {
            const stockNumber = item.stockNumber?.stockNumber;
            if (!stockNumber) continue;
            map[stockNumber] = (map[stockNumber] || 0) + (Number(item.pOut) || 0);
        }
        return map;
    }, [items]);

    const [products, setProducts] = useState<ProductsInterface[]>([]);
    const [totalCount, setTotalCount] = useState(0);
    const [productUM1, setProductUM1] = useState<ProductUM1[]>([]);
    const [productUM2, setProductUM2] = useState<ProductUM2[]>([]);
    const [search, setSearch] = useState("");
    const [page, setPage] = useState(1);
    const [loadingStock, setLoadingStock] = useState<string | null>(null);
    // Set by a long press — holds the product, its resolved UM/price, and the
    // cart line being edited (if any) while the detail form is open.
    const [detail, setDetail] = useState<{
        product: ProductsInterface;
        um: string;
        price: number;
        existing: LineDetails | null;
    } | null>(null);
    // Tracked in a ref (not state) so a burst of taps on the same card is
    // blocked synchronously — React state updates land after a re-render,
    // which is too late to stop taps that fire within the same tick.
    const pendingStockRef = useRef<Set<string>>(new Set());

    const totalPages = Math.max(1, Math.ceil(totalCount / PAGE_SIZE));

    useEffect(() => {
        fetchData(GetProductsUM1, setProductUM1);
        fetchData(GetProductsUM2, setProductUM2);
    }, []);

    // Server-side paged fetch — only PAGE_SIZE rows come over the wire per
    // page, with the true total row count driving the page count (instead of
    // the old unbounded/TOP-50 fetches that caused the catalog lag).
    useEffect(() => {
        const term = search.trim();
        const timeout = setTimeout(() => {
            GetProductsPaged(term, page, PAGE_SIZE).then((response) => {
                setProducts(response?.items ?? []);
                setTotalCount(response?.totalCount ?? 0);
            });
        }, 250);

        return () => clearTimeout(timeout);
    }, [search, page]);

    // The default UM for a product, or null once the reason has been reported.
    const resolveUM = useCallback(
        (product: ProductsInterface) => {
            if (!whCode?.whCode) {
                CustomizeError("Select a warehouse before adding products.");
                return null;
            }

            const umList = product.ib === 0 ? productUM2 : productUM1;
            const defaultUM = umList[0]?.um;
            if (!defaultUM) {
                CustomizeError(
                    "No unit of measure is configured for this product.",
                );
                return null;
            }

            return defaultUM;
        },
        [whCode, productUM1, productUM2],
    );

    const fetchPrice = useCallback(
        async (product: ProductsInterface, um: string) => {
            pendingStockRef.current.add(product.stockNumber);
            setLoadingStock(product.stockNumber);
            try {
                const response = await GetProductsSellingPriceEncode(
                    product.stockNumber,
                    "01",
                    um,
                    whCode?.whCode ?? "",
                );
                return Number(response?.appliedSellingPrice) || 0;
            } catch (error) {
                console.error(error);
                ErrorToast();
                return null;
            } finally {
                pendingStockRef.current.delete(product.stockNumber);
                setLoadingStock(null);
            }
        },
        [whCode],
    );

    const handleAdd = useCallback(
        async (product: ProductsInterface) => {
            if (pendingStockRef.current.has(product.stockNumber)) return;

            const um = resolveUM(product);
            if (!um) return;

            // An existing line just gets its qty bumped, so its price is already known.
            const existing = findCartLine(product, um);
            if (existing) {
                addItemDirect(product, um, existing.up);
                return;
            }

            const price = await fetchPrice(product, um);
            if (price !== null) addItemDirect(product, um, price);
        },
        [resolveUM, fetchPrice, addItemDirect],
    );

    const handleLongPress = useCallback(
        async (product: ProductsInterface) => {
            if (pendingStockRef.current.has(product.stockNumber)) return;

            const um = resolveUM(product);
            if (!um) return;

            // Editing a line already in the cart — seed the form from it rather
            // than re-pricing, so the qty built up by tapping is what shows.
            const existing = findCartLine(product, um);
            if (existing) {
                setDetail({ product, um, price: existing.up, existing });
                return;
            }

            const price = await fetchPrice(product, um);
            if (price !== null)
                setDetail({ product, um, price, existing: null });
        },
        [resolveUM, fetchPrice],
    );

    return (
        <Card className="shadow-sm h-full flex flex-col">
            <CardHeader className="pb-3">
                <CardTitle className="text-lg font-medium">Products</CardTitle>
                <p className="text-xs text-muted-foreground">
                    Tap a product to add it &middot; press and hold to set qty,
                    price and discounts.
                </p>
                <InputGroup>
                    <InputGroupAddon>
                        <Search className="h-4 w-4" />
                    </InputGroupAddon>
                    <InputGroupInput
                        placeholder="Search products by name or code..."
                        value={search}
                        onChange={(e) => {
                            setSearch(e.target.value);
                            setPage(1);
                        }}
                    />
                </InputGroup>
            </CardHeader>
            <CardContent className="flex-1 overflow-y-auto">
                {products.length === 0 ? (
                    <p className="text-center text-sm text-muted-foreground italic py-10">
                        No products found.
                    </p>
                ) : (
                    <div className="grid grid-cols-2 md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-5 gap-4 p-1">
                        {products.map((product) => (
                            <ProductCard
                                key={product.stockNumber}
                                product={product}
                                isLoading={loadingStock === product.stockNumber}
                                cartQty={cartQtyByStock[product.stockNumber] || 0}
                                onAdd={handleAdd}
                                onLongPress={handleLongPress}
                            />
                        ))}
                    </div>
                )}
            </CardContent>

            {products.length > 0 && (
                <div className="flex items-center justify-between gap-3 px-4 py-3 border-t">
                    <p className="text-xs text-muted-foreground">
                        Page {page} of {totalPages} · {totalCount} products
                    </p>
                    <div className="flex items-center gap-2">
                        <Button
                            variant="outline"
                            size="icon-sm"
                            disabled={page <= 1}
                            onClick={() => setPage((p) => Math.max(1, p - 1))}
                        >
                            <ChevronLeft className="h-4 w-4" />
                        </Button>
                        <Button
                            variant="outline"
                            size="icon-sm"
                            disabled={page >= totalPages}
                            onClick={() =>
                                setPage((p) => Math.min(totalPages, p + 1))
                            }
                        >
                            <ChevronRight className="h-4 w-4" />
                        </Button>
                    </div>
                </div>
            )}

            {detail && (
                <ProductDetailDialog
                    key={detail.product.stockNumber}
                    open
                    onOpenChange={(open) => !open && setDetail(null)}
                    product={detail.product}
                    um={detail.um}
                    existing={detail.existing}
                    defaultPrice={detail.price}
                    onAdd={(details) => {
                        upsertItemDetailed(detail.product, detail.um, details);
                        setDetail(null);
                    }}
                />
            )}
        </Card>
    );
};

export default ProductCatalog;
