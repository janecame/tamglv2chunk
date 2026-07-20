import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { useSalesOrderStore } from "../useSalesOrder";
import { useShallow } from "zustand/react/shallow";
import { useEffect, useState } from "react";
import { GetListtblWarehouse } from "@/contexts/GlobalData";
import { GetSalesmanCustomer } from "@/views/Hooks/SalesmanCustomer";
import { fetchData } from "@/contexts/ReusableFetching";
import { ReusableCombobox } from "@/components-ui-react/ReusableComboBox";
import { CustomerInterface, WarehouseInterface } from "../SalesOrderInterface";
import { ClsN2 } from "@/contexts/GlobalClass";

type Props = {
    totalSOAmt: number;
};

const Main1Input = ({ totalSOAmt }: Props) => {
    const { tDate, whCode, controlNo, reference, term, remarks, poNum, setField } =
        useSalesOrderStore(
            useShallow((s) => ({
                tDate: s.salesOrder.tDate,
                whCode: s.salesOrder.whCode,
                controlNo: s.salesOrder.controlNo,
                reference: s.salesOrder.reference,
                term: s.salesOrder.term,
                remarks: s.salesOrder.remarks,
                poNum: s.salesOrder.poNum,
                setField: s.setField,
            })),
        );
    const salesOrder = {
        tDate,
        whCode,
        controlNo,
        reference,
        term,
        remarks,
        poNum,
    };
    const [warehouseData, setWarehouseData] = useState<WarehouseInterface[]>(
        [],
    );
    const [customerData, setCustomerData] = useState<CustomerInterface[]>([]);

    useEffect(() => {
        fetchData(GetListtblWarehouse, setWarehouseData);
        fetchData(GetSalesmanCustomer, setCustomerData);
    }, []);

    return (
        <Card className="shadow-sm">
            <CardHeader className="pb-3">
                <CardTitle className="text-lg font-medium">
                    Transaction Details
                </CardTitle>
            </CardHeader>
            <CardContent>
                <div className="grid grid-cols-1 lg:grid-cols-3 gap-4">
                    {/* DATE */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">Date</Label>
                        <div className="relative">
                            <Input
                                type="date"
                                className=""
                                value={salesOrder.tDate}
                                onChange={(e) =>
                                    setField("tDate", e.target.value)
                                }
                            />
                        </div>
                    </div>
                    {/* WAREHOUSE */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Warehouse
                        </Label>
                        <ReusableCombobox
                            items={warehouseData}
                            value={salesOrder.whCode}
                            onChange={(warehouseData) =>
                                setField("whCode", warehouseData)
                            }
                            getLabel={(warehouseData) => warehouseData.whDesc}
                            getValue={(warehouseData) =>
                                warehouseData.whCode.toString()
                            }
                            placeholder="Select Warehouse"
                        />
                    </div>
                    {/* CUSTOMER */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Customer
                        </Label>
                        <ReusableCombobox
                            items={customerData}
                            value={salesOrder.controlNo}
                            onChange={(customerData) => {
                                if (!customerData) {
                                    setField("controlNo", null);
                                    setField("term", 0);
                                    return;
                                }

                                setField("controlNo", customerData);
                                setField("term", Number(customerData.term));
                            }}
                            getLabel={(customerData) => customerData.custName}
                            getValue={(customerData) =>
                                customerData.controlNo.toString()
                            }
                            placeholder="Select Customer"
                        />
                    </div>
                </div>
                {/* ROW 2 */}
                <div className="grid grid-cols-1 lg:grid-cols-3 gap-4 mt-3">
                    {/* REFERENCE */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Reference
                        </Label>
                        <Input
                            placeholder="Enter Reference"
                            value={salesOrder.reference}
                            onChange={(e) =>
                                setField("reference", e.target.value)
                            }
                        />
                    </div>
                    {/* AMOUNT */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">Amount</Label>
                        <Input
                            className="text-right font-mono font-bold bg-muted/30"
                            value={ClsN2(totalSOAmt)}
                            readOnly
                        />
                    </div>
                    {/* TERM */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Term (Days)
                        </Label>
                        <Input
                            disabled
                            type="number"
                            value={salesOrder.term}
                            onChange={(e) =>
                                setField("term", Number(e.target.value))
                            }
                        />
                    </div>
                </div>
                {/* ROW 3 */}
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-4 mt-3">
                    {/* REMARKS */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">Remarks</Label>
                        <Input
                            value={salesOrder.remarks}
                            onChange={(e) =>
                                setField("remarks", e.target.value)
                            }
                        />
                    </div>
                    {/* PO NUMBER */}
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            PO Number
                        </Label>
                        <Input
                            value={salesOrder.poNum}
                            onChange={(e) => setField("poNum", e.target.value)}
                        />
                    </div>
                </div>
            </CardContent>
        </Card>
    );
};

export default Main1Input;
