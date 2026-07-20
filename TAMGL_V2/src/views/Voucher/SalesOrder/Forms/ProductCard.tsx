import { memo, useEffect, useRef } from "react";
import { Loader2, PackagePlus } from "lucide-react";
import { Card } from "@/components/ui/card";
import { Badge } from "@/components/ui/badge";
import { cn } from "@/lib/utils";
import { ProductsInterface } from "../SalesOrderInterface";

/** How long a press must be held before it opens the detail form instead of quick-adding. */
const LONG_PRESS_MS = 500;
/** Pointer travel (px) that counts as a scroll/drag and cancels the long press. */
const MOVE_TOLERANCE = 10;

type Props = {
    product: ProductsInterface;
    isLoading: boolean;
    cartQty: number;
    onAdd: (product: ProductsInterface) => void;
    onLongPress: (product: ProductsInterface) => void;
};

const ProductCard = ({
    product,
    isLoading,
    cartQty,
    onAdd,
    onLongPress,
}: Props) => {
    const timerRef = useRef<number | null>(null);
    const originRef = useRef({ x: 0, y: 0 });
    // Set once the hold fires, so the click that follows the release is swallowed
    // instead of also quick-adding the product.
    const firedRef = useRef(false);

    const cancelPress = () => {
        if (timerRef.current !== null) {
            clearTimeout(timerRef.current);
            timerRef.current = null;
        }
    };

    useEffect(() => cancelPress, []);

    const handlePointerDown = (e: React.PointerEvent) => {
        if (isLoading) return;
        firedRef.current = false;
        originRef.current = { x: e.clientX, y: e.clientY };
        timerRef.current = window.setTimeout(() => {
            timerRef.current = null;
            firedRef.current = true;
            onLongPress(product);
        }, LONG_PRESS_MS);
    };

    const handlePointerMove = (e: React.PointerEvent) => {
        if (timerRef.current === null) return;
        const { x, y } = originRef.current;
        if (
            Math.abs(e.clientX - x) > MOVE_TOLERANCE ||
            Math.abs(e.clientY - y) > MOVE_TOLERANCE
        ) {
            cancelPress();
        }
    };

    const handleClick = () => {
        if (firedRef.current) {
            firedRef.current = false;
            return;
        }
        if (!isLoading) onAdd(product);
    };

    return (
        <Card
            role="button"
            aria-disabled={isLoading}
            onClick={handleClick}
            onPointerDown={handlePointerDown}
            onPointerMove={handlePointerMove}
            onPointerUp={cancelPress}
            onPointerLeave={cancelPress}
            onPointerCancel={cancelPress}
            onContextMenu={(e) => e.preventDefault()}
            className={cn(
                "relative flex flex-col justify-between gap-3 p-4 h-32 border border-border shadow-sm select-none cursor-pointer transition-all active:scale-95 hover:border-primary hover:shadow-md",
                isLoading && "pointer-events-none opacity-60",
            )}
        >
            {cartQty > 0 && (
                <Badge className="absolute top-2 right-2 h-6 min-w-6 justify-center rounded-full border-transparent bg-red-600 px-1.5 text-white shadow-sm dark:bg-red-600">
                    {cartQty}
                </Badge>
            )}

            <div className="space-y-1">
                <p className="text-sm font-semibold leading-snug line-clamp-2">
                    {product.stockDesc}
                </p>
                <p className="text-xs text-muted-foreground font-mono">
                    {product.stockNumber}
                </p>
            </div>

            <div className="flex items-center justify-end">
                {isLoading ? (
                    <Loader2 className="h-5 w-5 animate-spin text-primary" />
                ) : (
                    <PackagePlus className="h-5 w-5 text-primary/70" />
                )}
            </div>
        </Card>
    );
};

export default memo(ProductCard);
