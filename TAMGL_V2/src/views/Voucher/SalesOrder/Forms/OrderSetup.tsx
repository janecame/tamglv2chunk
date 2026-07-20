import { useEffect, useState } from "react";
import { ArrowRight, CalendarDays, User } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Label } from "@/components/ui/label";
import { Input } from "@/components/ui/input";
import { Button } from "@/components/ui/button";
import { useShallow } from "zustand/react/shallow";
import { useSalesOrderStore } from "../useSalesOrder";
import { fetchData } from "@/contexts/ReusableFetching";
import { GetListtblWarehouse } from "@/contexts/GlobalData";
import { GetSalesmanCustomer } from "@/views/Hooks/SalesmanCustomer";
import { ReusableCombobox } from "@/components-ui-react/ReusableComboBox";
import { CustomerInterface, WarehouseInterface } from "../SalesOrderInterface";
import { CustomizeError } from "@/contexts/Sileos";
import { GetCustomerInfo } from "@/views/Hooks/Customer";
import { ClsN2 } from "@/contexts/GlobalClass";

const OrderSetup = () => {
    const { tDate, whCode, controlNo, creditLimit, setField, setCreditLimit, setStep } =
        useSalesOrderStore(
            useShallow((s) => ({
                tDate: s.salesOrder.tDate,
                whCode: s.salesOrder.whCode,
                controlNo: s.salesOrder.controlNo,
                creditLimit: s.creditLimit,
                setField: s.setField,
                setCreditLimit: s.setCreditLimit,
                setStep: s.setStep,
            })),
        );

    const [customerData, setCustomerData] = useState<CustomerInterface[]>([]);

    // The warehouse is no longer picked by hand — every order defaults to the
    // main warehouse (falling back to the first one the company has).
    useEffect(() => {
        GetListtblWarehouse().then((warehouses: WarehouseInterface[] | null) => {
            const list = warehouses ?? [];
            const main =
                list.find((w) => w.whDesc?.toLowerCase().includes("main")) ??
                list[0];
            if (main) setField("whCode", main);
        });
        fetchData(GetSalesmanCustomer, setCustomerData);
    }, [setField]);

    const loadCreditLimit = async (controlNumber: string) => {
        setCreditLimit(null);
        const info = await GetCustomerInfo(controlNumber);
        setCreditLimit(Number(info?.creditLimit) || 0);
    };

    const handleStart = () => {
        if (!whCode || !controlNo) {
            CustomizeError("Please select a customer to start the order.");
            return;
        }
        setStep("shopping");
    };

    return (
        <div className="flex items-center justify-center min-h-[60vh]">
            <Card className="w-full max-w-xl shadow-sm">
                <CardHeader className="pb-3">
                    <CardTitle className="text-xl font-medium">
                        Start New Order
                    </CardTitle>
                    <p className="text-sm text-muted-foreground">
                        Select the customer for this order before browsing
                        products.
                    </p>
                </CardHeader>
                <CardContent className="space-y-6">
                    <div className="space-y-2">
                        <Label className="text-sm font-semibold flex items-center gap-1.5">
                            <CalendarDays className="h-4 w-4" />
                            Date
                        </Label>
                        <Input
                            type="date"
                            className="h-14 text-lg md:text-lg"
                            value={tDate}
                            onChange={(e) => setField("tDate", e.target.value)}
                        />
                    </div>

                    <div className="space-y-2">
                        <Label className="text-sm font-semibold flex items-center gap-1.5">
                            <User className="h-4 w-4" />
                            Customer
                        </Label>
                        <ReusableCombobox
                            className="h-14 text-lg md:text-lg"
                            items={customerData}
                            value={controlNo}
                            onChange={(value) => {
                                if (!value) {
                                    setField("controlNo", null);
                                    setField("term", 0);
                                    setCreditLimit(null);
                                    return;
                                }
                                setField("controlNo", value);
                                setField("term", Number(value.term));
                                loadCreditLimit(value.controlNo);
                            }}
                            getLabel={(value) => value.custName}
                            getValue={(value) => value.controlNo.toString()}
                            placeholder="Select Customer"
                        />
                        {controlNo && (
                            <p className="text-xs text-muted-foreground">
                                Credit limit:{" "}
                                <span className="font-mono font-medium">
                                    {creditLimit === null
                                        ? "—"
                                        : creditLimit > 0
                                          ? ClsN2(creditLimit)
                                          : "not set"}
                                </span>
                            </p>
                        )}
                    </div>

                    <Button
                        className="w-full gap-2 shadow-md h-11 text-base"
                        onClick={handleStart}
                    >
                        Start Order
                        <ArrowRight className="h-4 w-4" />
                    </Button>
                </CardContent>
            </Card>
        </div>
    );
};

export default OrderSetup;
