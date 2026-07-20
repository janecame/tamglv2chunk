import { useState } from "react";
import { ShoppingCart, Trash2, ChevronDown, ChevronUp } from "lucide-react";
import {
    Sheet,
    SheetContent,
    SheetHeader,
    SheetTitle,
    SheetFooter,
    SheetTrigger,
} from "@/components/ui/sheet";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";
import { Badge } from "@/components/ui/badge";
import { Separator } from "@/components/ui/separator";
import { useSalesOrderStore } from "../useSalesOrder";
import { useShallow } from "zustand/react/shallow";
import { ClsN2 } from "@/contexts/GlobalClass";
import { useCreditStatus } from "../useCreditStatus";
import { cn } from "@/lib/utils";

type Props = {
    onCheckout: () => void;
};

const CartPanel = ({ onCheckout }: Props) => {
    const { items, updateItem, removeRow, clearItems } = useSalesOrderStore(
        useShallow((s) => ({
            items: s.items,
            updateItem: s.updateItem,
            removeRow: s.removeRow,
            clearItems: s.clearItems,
        })),
    );
    const [open, setOpen] = useState(false);
    const [expandedIndex, setExpandedIndex] = useState<number | null>(null);

    const { total, limit, remaining, isOver } = useCreditStatus();

    return (
        <Sheet open={open} onOpenChange={setOpen}>
            <SheetTrigger asChild>
                <Button variant="outline" className="gap-2 h-11 px-4 shadow-sm">
                    <ShoppingCart className="h-5 w-5" />
                    <span className="hidden sm:inline">Cart</span>
                    <Badge variant={items.length > 0 ? "default" : "secondary"}>
                        {items.length}
                    </Badge>
                </Button>
            </SheetTrigger>

            <SheetContent side="right" className="w-full sm:max-w-md">
                <SheetHeader>
                    <SheetTitle className="flex items-center gap-2">
                        <ShoppingCart className="h-4.5 w-4.5" />
                        Cart
                        <Badge variant="secondary">{items.length}</Badge>
                    </SheetTitle>
                </SheetHeader>

                <div className="flex-1 overflow-y-auto px-4 space-y-2">
                    {items.length === 0 ? (
                        <p className="text-center text-sm text-muted-foreground italic py-10">
                            No items yet. Tap a product to add it here.
                        </p>
                    ) : (
                        items.map((item, index) => {
                            const expanded = expandedIndex === index;
                            return (
                                <div
                                    key={index}
                                    className="rounded-md border bg-muted/20"
                                >
                                    <div className="flex items-center gap-2 p-2.5">
                                        <div className="flex-1 min-w-0">
                                            <p className="text-sm font-medium truncate">
                                                {item.stockNumber?.stockDesc}
                                            </p>
                                            <p className="text-xs text-muted-foreground">
                                                {ClsN2(item.up)} x {item.pOut}{" "}
                                                {item.um}
                                            </p>
                                        </div>
                                        <p className="text-sm font-mono font-semibold whitespace-nowrap">
                                            {ClsN2(item.soAmt)}
                                        </p>
                                        <Button
                                            variant="ghost"
                                            size="icon-sm"
                                            onClick={() =>
                                                setExpandedIndex(
                                                    expanded ? null : index,
                                                )
                                            }
                                        >
                                            {expanded ? (
                                                <ChevronUp className="h-4 w-4" />
                                            ) : (
                                                <ChevronDown className="h-4 w-4" />
                                            )}
                                        </Button>
                                        <Button
                                            variant="ghost"
                                            size="icon-sm"
                                            className="text-destructive hover:text-destructive"
                                            onClick={() => removeRow(index)}
                                        >
                                            <Trash2 className="h-4 w-4" />
                                        </Button>
                                    </div>

                                    {expanded && (
                                        <div className="grid grid-cols-2 gap-2.5 p-2.5 pt-0">
                                            <div className="space-y-1">
                                                <Label className="text-xs">
                                                    Qty
                                                </Label>
                                                <Input
                                                    className="h-8 text-right font-mono"
                                                    value={item.pOut}
                                                    onChange={(e) =>
                                                        updateItem(
                                                            index,
                                                            "pOut",
                                                            e.target.value,
                                                        )
                                                    }
                                                />
                                            </div>
                                            <div className="space-y-1">
                                                <Label className="text-xs">
                                                    Unit Price
                                                </Label>
                                                <Input
                                                    className="h-8 text-right font-mono"
                                                    value={item.up}
                                                    onChange={(e) =>
                                                        updateItem(
                                                            index,
                                                            "up",
                                                            e.target.value,
                                                        )
                                                    }
                                                />
                                            </div>
                                            <div className="space-y-1">
                                                <Label className="text-xs">
                                                    Peso Discount
                                                </Label>
                                                <Input
                                                    className="h-8 text-right font-mono"
                                                    value={item.pDisct}
                                                    onChange={(e) =>
                                                        updateItem(
                                                            index,
                                                            "pDisct",
                                                            e.target.value,
                                                        )
                                                    }
                                                />
                                            </div>
                                            <div className="space-y-1">
                                                <Label className="text-xs">
                                                    Less 1 (%)
                                                </Label>
                                                <Input
                                                    className="h-8 text-right font-mono"
                                                    value={item.d1}
                                                    onChange={(e) =>
                                                        updateItem(
                                                            index,
                                                            "d1",
                                                            e.target.value,
                                                        )
                                                    }
                                                />
                                            </div>
                                            <div className="space-y-1">
                                                <Label className="text-xs">
                                                    Less 2 (%)
                                                </Label>
                                                <Input
                                                    className="h-8 text-right font-mono"
                                                    value={item.d2}
                                                    onChange={(e) =>
                                                        updateItem(
                                                            index,
                                                            "d2",
                                                            e.target.value,
                                                        )
                                                    }
                                                />
                                            </div>
                                            <div className="space-y-1">
                                                <Label className="text-xs">
                                                    Less 3 (%)
                                                </Label>
                                                <Input
                                                    className="h-8 text-right font-mono"
                                                    value={item.d3}
                                                    onChange={(e) =>
                                                        updateItem(
                                                            index,
                                                            "d3",
                                                            e.target.value,
                                                        )
                                                    }
                                                />
                                            </div>
                                        </div>
                                    )}
                                </div>
                            );
                        })
                    )}
                </div>

                <SheetFooter>
                    <Separator className="mb-1" />
                    <div className="flex items-center justify-between">
                        <Button
                            variant="ghost"
                            size="sm"
                            className="gap-1.5 -ml-2 text-destructive hover:text-destructive"
                            disabled={items.length === 0}
                            onClick={() => {
                                clearItems();
                                setExpandedIndex(null);
                            }}
                        >
                            <Trash2 className="h-4 w-4" />
                            Empty Cart
                        </Button>
                    </div>
                    <div className="flex items-center justify-between mb-1">
                        <span className="text-sm font-semibold">Total</span>
                        <span
                            className={cn(
                                "text-lg font-mono font-bold",
                                isOver && "text-amber-600 dark:text-amber-400",
                            )}
                        >
                            {ClsN2(total)}
                        </span>
                    </div>
                    {isOver && (
                        <p className="mb-1 text-xs text-amber-700 dark:text-amber-400">
                            Over the {ClsN2(limit)} credit limit by{" "}
                            {ClsN2(-remaining)}.
                        </p>
                    )}
                    <Button
                        className="w-full h-11 text-base shadow-md"
                        disabled={items.length === 0}
                        onClick={() => {
                            setOpen(false);
                            onCheckout();
                        }}
                    >
                        Checkout
                    </Button>
                </SheetFooter>
            </SheetContent>
        </Sheet>
    );
};

export default CartPanel;
