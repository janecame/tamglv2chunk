import { useState } from "react";
import { PackagePlus } from "lucide-react";
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";
import { computeLineTotals, SalesOrderSubModel } from "../useSalesOrder";
import { ProductsInterface } from "../SalesOrderInterface";
import { ClsN2 } from "@/contexts/GlobalClass";

export type LineDetails = Pick<
    SalesOrderSubModel,
    "pOut" | "up" | "pDisct" | "d1" | "d2" | "d3"
>;

type Props = {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    product: ProductsInterface;
    um: string;
    /** The line already in the cart for this product+um, if any — the form edits it in place. */
    existing: LineDetails | null;
    defaultPrice: number;
    onAdd: (details: LineDetails) => void;
};

/** Fields are held as strings so a half-typed value (e.g. "" or "1.") doesn't get coerced mid-edit. */
type FormState = Record<keyof LineDetails, string>;

const ProductDetailDialog = ({
    open,
    onOpenChange,
    product,
    um,
    existing,
    defaultPrice,
    onAdd,
}: Props) => {
    const [form, setForm] = useState<FormState>({
        pOut: String(existing?.pOut ?? 1),
        up: String(existing?.up ?? defaultPrice),
        pDisct: String(existing?.pDisct ?? 0),
        d1: String(existing?.d1 ?? 0),
        d2: String(existing?.d2 ?? 0),
        d3: String(existing?.d3 ?? 0),
    });

    const setValue = (field: keyof LineDetails, value: string) =>
        setForm((prev) => ({ ...prev, [field]: value }));

    const details: LineDetails = {
        pOut: Number(form.pOut) || 0,
        up: Number(form.up) || 0,
        pDisct: Number(form.pDisct) || 0,
        d1: Number(form.d1) || 0,
        d2: Number(form.d2) || 0,
        d3: Number(form.d3) || 0,
    };

    const { soAmt, actDisct } = computeLineTotals(details);

    const fields: { key: keyof LineDetails; label: string }[] = [
        { key: "pOut", label: "Qty" },
        { key: "up", label: "Unit Price" },
        { key: "pDisct", label: "Peso Discount" },
        { key: "d1", label: "Less 1 (%)" },
        { key: "d2", label: "Less 2 (%)" },
        { key: "d3", label: "Less 3 (%)" },
    ];

    return (
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="max-w-md">
                <DialogHeader>
                    <DialogTitle className="leading-snug">
                        {product.stockDesc}
                    </DialogTitle>
                    <DialogDescription className="font-mono">
                        {product.stockNumber} &middot; {um}
                        {existing && " · already in cart"}
                    </DialogDescription>
                </DialogHeader>

                <div className="grid grid-cols-2 gap-3">
                    {fields.map(({ key, label }) => (
                        <div key={key} className="space-y-1.5">
                            <Label className="text-xs font-semibold">
                                {label}
                            </Label>
                            <Input
                                type="number"
                                inputMode="decimal"
                                className="h-11 text-right font-mono"
                                value={form[key]}
                                onFocus={(e) => e.target.select()}
                                onChange={(e) => setValue(key, e.target.value)}
                            />
                        </div>
                    ))}
                </div>

                <div className="rounded-md bg-muted/30 p-3 space-y-1">
                    <div className="flex items-center justify-between text-xs text-muted-foreground">
                        <span>Total Discount</span>
                        <span className="font-mono">{ClsN2(actDisct)}</span>
                    </div>
                    <div className="flex items-center justify-between">
                        <span className="text-sm font-semibold">
                            Line Total
                        </span>
                        <span className="text-xl font-mono font-bold">
                            {ClsN2(soAmt)}
                        </span>
                    </div>
                </div>

                <DialogFooter>
                    <Button variant="outline" onClick={() => onOpenChange(false)}>
                        Cancel
                    </Button>
                    <Button
                        className="gap-2"
                        disabled={details.pOut <= 0}
                        onClick={() => onAdd(details)}
                    >
                        <PackagePlus className="h-4 w-4" />
                        {existing ? "Update Cart" : "Add to Cart"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
};

export default ProductDetailDialog;
