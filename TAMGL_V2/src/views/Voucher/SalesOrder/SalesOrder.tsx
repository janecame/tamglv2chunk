import { useEffect, useState } from "react";
import { Save, Printer } from "lucide-react";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";
import { Switch } from "@/components/ui/switch";
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog";
import Main1Input from "./Forms/Main1Input";
import Main2Input from "./Forms/Main2Input";
import MainHeader from "./Forms/MainHeader";
import TableOrders from "./Forms/TableOrders";
import { useSalesOrderStore } from "./useSalesOrder";
import axios from "axios";
import PlsConnect from "@/contexts/Connection";
import { GetAutoNum6 } from "@/views/Hooks/AutoNums";
import { CustomizeError, ErrorToast, SuccessToast } from "@/contexts/Sileos";
import { UserSession } from "@/Authentication/SessionComponent";

const SalesOrder = () => {
    const [isSaveAndPrint, setIsSaveAndPrint] = useState(false);
    const setField = useSalesOrderStore((s) => s.setField);
    const reset = useSalesOrderStore((s) => s.reset);
    const [autoNum, setAutoNum] = useState("Loading...");
    const [isLoading, setIsLoading] = useState(false);
    const [totalSOAmtProps, setTotalSOAmt] = useState(0);
    const [showConfirmSave, setShowConfirmSave] = useState(false);

    const applySessionFields = () => {
        const session = UserSession();
        if (session) {
            setField("userCode", session.userCode);
            setField("asmCode", session.smCode);
            setField("cnCode", session.cnCode);
        }
    };

    useEffect(() => {
        GetAutoNum6().then((response) => {
            setAutoNum(response);
        });

        applySessionFields();
    }, []);

    const handleSaveClick = () => {
        if (isLoading) return;

        const { items } = useSalesOrderStore.getState();

        if (!items || items.length === 0) {
            CustomizeError("Please add at least one item before saving.");
            return;
        }

        setShowConfirmSave(true);
    };

    const handleSubmit = async () => {
        setShowConfirmSave(false);

        const { salesOrder, items } = useSalesOrderStore.getState();

        setIsLoading(true);

        try {
            let totalSOAmt = 0;

            const computedItems = items.map((x) => {
                const base = (Number(x.up) || 0) * (Number(x.pOut) || 0);

                let running = base;
                let totalDiscount = 0;

                const pesoDiscount = Number(x.pDisct) || 0;
                running -= pesoDiscount;
                totalDiscount += pesoDiscount;

                if (running < 0) running = 0;

                const d1Amt = running * ((Number(x.d1) || 0) / 100);
                running -= d1Amt;
                totalDiscount += d1Amt;

                const d2Amt = running * ((Number(x.d2) || 0) / 100);
                running -= d2Amt;
                totalDiscount += d2Amt;

                const d3Amt = running * ((Number(x.d3) || 0) / 100);
                running -= d3Amt;
                totalDiscount += d3Amt;

                totalSOAmt += running;

                setTotalSOAmt(totalSOAmt);

                return {
                    ...x,
                    soAmt: running,
                    actDisct: totalDiscount,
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
                soAmt: totalSOAmt,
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
                setTotalSOAmt(0);
                setAutoNum("Loading...");
                GetAutoNum6().then((res) => {
                    setAutoNum(res);
                });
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
            <Main1Input totalSOAmt={totalSOAmtProps} />
            <Main2Input />
            <TableOrders />

            <div className="flex flex-col lg:flex-row justify-between items-center gap-6 bg-card p-6 rounded-lg border shadow-sm">
                <div className="flex items-center space-x-4 bg-muted/30 px-4 py-2 rounded-full border">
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

                <div className="flex flex-col sm:flex-row items-center gap-3 w-full lg:w-auto">
                    <Button
                        variant="ghost"
                        className="w-full sm:w-auto"
                        onClick={() => window.location.reload()}
                    >
                        Discard Changes
                    </Button>
                    <Button
                        className="w-full sm:w-auto gap-2 shadow-md"
                        onClick={handleSaveClick}
                        disabled={isLoading}
                    >
                        {isLoading ? (
                            <span className="animate-spin h-4 w-4 border-2 border-white border-t-transparent rounded-full" />
                        ) : isSaveAndPrint ? (
                            <Printer />
                        ) : (
                            <Save />
                        )}

                        {isLoading
                            ? "Processing..."
                            : isSaveAndPrint
                              ? "Process & Print Order"
                              : "Save Order"}
                    </Button>
                </div>
            </div>

            <Dialog open={showConfirmSave} onOpenChange={setShowConfirmSave}>
                <DialogContent>
                    <DialogHeader>
                        <DialogTitle>Confirm Save Order</DialogTitle>
                        <DialogDescription>
                            {isSaveAndPrint
                                ? "This will save the order and send it to print. Continue?"
                                : "This will save the order. Continue?"}
                        </DialogDescription>
                    </DialogHeader>
                    <DialogFooter>
                        <Button
                            variant="outline"
                            onClick={() => setShowConfirmSave(false)}
                        >
                            Cancel
                        </Button>
                        <Button onClick={handleSubmit}>Confirm</Button>
                    </DialogFooter>
                </DialogContent>
            </Dialog>
        </div>
    );
};

export default SalesOrder;
