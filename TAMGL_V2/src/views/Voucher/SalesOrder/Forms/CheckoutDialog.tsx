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
import { Switch } from "@/components/ui/switch";
import { AlertTriangle, Printer, Save } from "lucide-react";
import { useShallow } from "zustand/react/shallow";
import { useSalesOrderStore } from "../useSalesOrder";
import { ClsN2 } from "@/contexts/GlobalClass";
import { useCreditStatus } from "../useCreditStatus";

type Props = {
    open: boolean;
    onOpenChange: (open: boolean) => void;
    total: number;
    isSaveAndPrint: boolean;
    setIsSaveAndPrint: (value: boolean) => void;
    isLoading: boolean;
    onConfirm: () => void;
};

const CheckoutDialog = ({
    open,
    onOpenChange,
    total,
    isSaveAndPrint,
    setIsSaveAndPrint,
    isLoading,
    onConfirm,
}: Props) => {
    const { controlNo, whCode, reference, poNum, remarks, term, setField } =
        useSalesOrderStore(
            useShallow((s) => ({
                controlNo: s.salesOrder.controlNo,
                whCode: s.salesOrder.whCode,
                reference: s.salesOrder.reference,
                poNum: s.salesOrder.poNum,
                remarks: s.salesOrder.remarks,
                term: s.salesOrder.term,
                setField: s.setField,
            })),
        );

    const { limit, remaining, isOver } = useCreditStatus();

    return (
        <Dialog open={open} onOpenChange={onOpenChange}>
            <DialogContent className="max-w-md">
                <DialogHeader>
                    <DialogTitle>Checkout</DialogTitle>
                    <DialogDescription>
                        {controlNo?.custName} &middot; {whCode?.whDesc}
                    </DialogDescription>
                </DialogHeader>

                <div className="space-y-3">
                    <div className="flex items-center justify-between rounded-md bg-muted/30 p-3">
                        <span className="text-sm font-semibold">
                            Order Total
                        </span>
                        <span className="text-xl font-mono font-bold">
                            {ClsN2(total)}
                        </span>
                    </div>

                    {isOver && (
                        <div className="flex items-start gap-2 rounded-md border border-amber-500/50 bg-amber-500/10 p-3 text-xs text-amber-800 dark:text-amber-300">
                            <AlertTriangle className="h-4 w-4 shrink-0" />
                            <span>
                                This order is over the customer's{" "}
                                {ClsN2(limit)} credit limit by{" "}
                                {ClsN2(-remaining)}. It can still be saved — it
                                may be held for credit approval.
                            </span>
                        </div>
                    )}

                    <div className="grid grid-cols-2 gap-3">
                        <div className="space-y-1.5">
                            <Label className="text-xs font-semibold">
                                Reference
                            </Label>
                            <Input
                                value={reference}
                                onChange={(e) =>
                                    setField("reference", e.target.value)
                                }
                            />
                        </div>
                        <div className="space-y-1.5">
                            <Label className="text-xs font-semibold">
                                PO Number
                            </Label>
                            <Input
                                value={poNum}
                                onChange={(e) =>
                                    setField("poNum", e.target.value)
                                }
                            />
                        </div>
                    </div>

                    <div className="grid grid-cols-2 gap-3">
                        <div className="space-y-1.5">
                            <Label className="text-xs font-semibold">
                                Term (Days)
                            </Label>
                            <Input disabled value={term} />
                        </div>
                        <div className="space-y-1.5">
                            <Label className="text-xs font-semibold">
                                Remarks
                            </Label>
                            <Input
                                value={remarks}
                                onChange={(e) =>
                                    setField("remarks", e.target.value)
                                }
                            />
                        </div>
                    </div>

                    <div className="flex items-center space-x-3 bg-muted/30 px-4 py-2.5 rounded-full border w-fit">
                        <Switch
                            id="print-mode"
                            checked={isSaveAndPrint}
                            onCheckedChange={setIsSaveAndPrint}
                        />
                        <Label
                            htmlFor="print-mode"
                            className="cursor-pointer text-sm font-medium"
                        >
                            {isSaveAndPrint ? "Save & Print" : "Save Only"}
                        </Label>
                    </div>
                </div>

                <DialogFooter>
                    <Button
                        variant="outline"
                        onClick={() => onOpenChange(false)}
                        disabled={isLoading}
                    >
                        Cancel
                    </Button>
                    <Button
                        className="gap-2"
                        onClick={onConfirm}
                        disabled={isLoading}
                    >
                        {isLoading ? (
                            <span className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" />
                        ) : isSaveAndPrint ? (
                            <Printer className="h-4 w-4" />
                        ) : (
                            <Save className="h-4 w-4" />
                        )}
                        {isLoading
                            ? "Processing..."
                            : isSaveAndPrint
                              ? "Process & Print"
                              : "Confirm Order"}
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
};

export default CheckoutDialog;
