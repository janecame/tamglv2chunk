import { useEffect, useRef, useState } from "react";
import { AlertTriangle, RotateCcw, Store, User } from "lucide-react";
import { Button } from "@/components/ui/button";
import MainHeader from "./Forms/MainHeader";
import OrderSetup from "./Forms/OrderSetup";
import ProductCatalog from "./Forms/ProductCatalog";
import CartPanel from "./Forms/CartPanel";
import CheckoutDialog from "./Forms/CheckoutDialog";
import { computeLineTotals, useSalesOrderStore } from "./useSalesOrder";
import axios from "axios";
import PlsConnect from "@/contexts/Connection";
import { GetAutoNum6 } from "@/views/Hooks/AutoNums";
import { CustomizeError, ErrorToast, SuccessToast } from "@/contexts/Sileos";
import { useCreditStatus } from "./useCreditStatus";
import { ClsN2 } from "@/contexts/GlobalClass";
import { UserSession } from "@/Authentication/SessionComponent";
import { useShallow } from "zustand/react/shallow";

const SalesOrder = () => {
    const { step, salesOrder, items, setField, setStep, reset } =
        useSalesOrderStore(
            useShallow((s) => ({
                step: s.step,
                salesOrder: s.salesOrder,
                items: s.items,
                setField: s.setField,
                setStep: s.setStep,
                reset: s.reset,
            })),
        );

    const [autoNum, setAutoNum] = useState("Loading...");
    const [isLoading, setIsLoading] = useState(false);
    const [isSaveAndPrint, setIsSaveAndPrint] = useState(false);
    const [showCheckout, setShowCheckout] = useState(false);

    const applySessionFields = () => {
        const session = UserSession();
        if (session) {
            setField("userCode", session.userCode);
            setField("asmCode", session.smCode);
            setField("cnCode", session.cnCode);
        }
    };

    useEffect(() => {
        GetAutoNum6().then((response) => setAutoNum(response));
        applySessionFields();
    }, []);

    const { total, limit, remaining, isOver } = useCreditStatus();

    // Fire the credit warning only as the cart crosses the limit, not on every
    // tap while over it. Held in a ref so re-arming doesn't itself re-render.
    const warnedRef = useRef(false);
    useEffect(() => {
        if (isOver && !warnedRef.current) {
            warnedRef.current = true;
            CustomizeError(
                `Credit limit reached — cart ${ClsN2(total)} exceeds the ${ClsN2(limit)} limit by ${ClsN2(-remaining)}. You can still check out.`,
            );
        } else if (!isOver) {
            warnedRef.current = false;
        }
    }, [isOver, total, limit, remaining]);

    const handleConfirm = async () => {
        setIsLoading(true);

        try {
            const computedItems = items.map((x) => {
                const totals = computeLineTotals(x);
                return {
                    ...x,
                    ...totals,
                    stockNumber: x.stockNumber?.stockNumber || "",
                    um: x.um || "",
                    orderQty: x.pOut,
                };
            });

            const payload = {
                ...salesOrder,
                userCode: salesOrder.userCode || "SYSTEM",
                whCode: salesOrder.whCode?.whCode || "",
                controlNo: salesOrder.controlNo?.controlNo || "",
                docNum: autoNum,
                de: salesOrder.de
                    ? new Date(salesOrder.de).toISOString()
                    : null,
                soAmt: total,
                subModelTblMain7: computedItems,
            };

            const response = await axios.post(
                `${PlsConnect()}/API/WEBAPI/Voucher/InsertMain6`,
                payload,
            );

            if (response.data === "OK") {
                SuccessToast();

                reset();
                applySessionFields();
                setShowCheckout(false);
                setAutoNum("Loading...");
                GetAutoNum6().then((res) => setAutoNum(res));
            }
        } catch (error) {
            console.error(error);
            ErrorToast();
        } finally {
            setIsLoading(false);
        }
    };

    return (
        <div className="p-4 md:p-8 w-full max-w-full mx-auto space-y-6">
            <MainHeader docNum={autoNum} />

            {step === "setup" ? (
                <OrderSetup />
            ) : (
                <>
                    <div className="flex flex-wrap items-center justify-between gap-3 bg-card p-3 rounded-lg border shadow-sm">
                        <div className="flex flex-wrap items-center gap-4 text-sm">
                            <span className="flex items-center gap-1.5 font-medium">
                                <Store className="h-4 w-4 text-muted-foreground" />
                                {salesOrder.whCode?.whDesc}
                            </span>
                            <span className="flex items-center gap-1.5 font-medium">
                                <User className="h-4 w-4 text-muted-foreground" />
                                {salesOrder.controlNo?.custName}
                            </span>
                            <Button
                                variant="ghost"
                                size="sm"
                                onClick={() => setStep("setup")}
                            >
                                Change
                            </Button>
                            <Button
                                variant="ghost"
                                size="sm"
                                className="gap-1.5 text-muted-foreground"
                                onClick={reset}
                            >
                                <RotateCcw className="h-3.5 w-3.5" />
                                Reset Order
                            </Button>
                        </div>

                        <CartPanel onCheckout={() => setShowCheckout(true)} />
                    </div>

                    {isOver && (
                        <div className="flex flex-wrap items-center gap-2 rounded-lg border border-amber-500/50 bg-amber-500/10 px-3 py-2.5 text-sm text-amber-800 dark:text-amber-300">
                            <AlertTriangle className="h-4 w-4 shrink-0" />
                            <span className="font-semibold">
                                Credit limit reached
                            </span>
                            <span className="text-amber-700/90 dark:text-amber-300/80">
                                Cart {ClsN2(total)} of {ClsN2(limit)} limit ·
                                over by {ClsN2(-remaining)}. Checkout is still
                                allowed.
                            </span>
                        </div>
                    )}

                    <div className="h-[75vh]">
                        <ProductCatalog />
                    </div>

                    <CheckoutDialog
                        open={showCheckout}
                        onOpenChange={setShowCheckout}
                        total={total}
                        isSaveAndPrint={isSaveAndPrint}
                        setIsSaveAndPrint={setIsSaveAndPrint}
                        isLoading={isLoading}
                        onConfirm={handleConfirm}
                    />
                </>
            )}
        </div>
    );
};

export default SalesOrder;
