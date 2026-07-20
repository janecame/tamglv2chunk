import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card";
import { PlusCircle } from "lucide-react";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import { Button } from "@/components/ui/button";
import { useSalesOrderStore } from "../useSalesOrder";
import { useShallow } from "zustand/react/shallow";
import { ProductUM1, ProductUM2 } from "../SalesOrderInterface";
import {
    GetProductsSearch,
    GetProductsUM1,
    GetProductsUM2,
    GetProductsSellingPriceEncode,
} from "@/views/Hooks/Products";
import { useEffect, useState } from "react";
import { fetchData } from "@/contexts/ReusableFetching";
import { ReusableCombobox } from "@/components-ui-react/ReusableComboBox";

const Main2Input = () => {
    const { row0, whCodeObj, setSubModel, addItem } = useSalesOrderStore(
        useShallow((s) => ({
            row0: s.salesOrder.subModelTblMain7[0],
            whCodeObj: s.salesOrder.whCode,
            setSubModel: s.setSubModel,
            addItem: s.addItem,
        })),
    );
    const salesOrder = { subModelTblMain7: [row0], whCode: whCodeObj };
    const [productUM1, setProductUM1] = useState<ProductUM1[]>([]);
    const [productUM2, setProductUM2] = useState<ProductUM2[]>([]);
    const [csBalance, setCSBalance] = useState("");
    const [ibBalance, setIBBalance] = useState("");
    const [pcBalance, setPCBalance] = useState("");

    useEffect(() => {
        fetchData(GetProductsUM1, setProductUM1);
        fetchData(GetProductsUM2, setProductUM2);
    }, []);

    const selectedProduct = salesOrder.subModelTblMain7[0]?.stockNumber;
    const umOptions = selectedProduct?.ib === 0 ? productUM2 : productUM1;
    const selectedUM =
        umOptions.find(
            (item) => item.um === salesOrder.subModelTblMain7[0]?.um,
        ) || null;
    const stockNumber =
        salesOrder.subModelTblMain7[0]?.stockNumber?.stockNumber;
    const um = salesOrder.subModelTblMain7[0]?.um;
    const whCode = salesOrder.whCode?.whCode;

    useEffect(() => {
        if (!stockNumber || !um || !whCode) return;

        const fetchDetails = async () => {
            try {
                const response = await GetProductsSellingPriceEncode(
                    stockNumber,
                    "01",
                    um,
                    whCode,
                );

                const price = response?.appliedSellingPrice;
                setCSBalance(response?.appliedConvertCSBalance);
                setPCBalance(response?.appliedConvertPCBAlance);
                setIBBalance(response?.appliedConvertIBBalance);

                if (price !== undefined) {
                    setSubModel(0, "up", price);
                }
            } catch (error) {
                console.error(error);
            }
        };
        fetchDetails();
    }, [stockNumber, um, whCode]);

    useEffect(() => {
        if (!selectedProduct) return;
        const list = selectedProduct.ib === 0 ? productUM2 : productUM1;

        if (list.length > 0) {
            window.requestAnimationFrame(() => {
                setSubModel(0, "um", list[0].um);
            });
        }
    }, [selectedProduct, productUM1, productUM2]);
    return (
        <Card className="shadow-sm ">
            <CardHeader className="pb-3 ">
                <CardTitle className="text-lg font-medium">
                    Product Details
                </CardTitle>
            </CardHeader>
            <CardContent>
                {/* Product Selection */}
                <div className="grid grid-cols-1 lg:grid-cols-1 gap-x-6 gap-4">
                    <div className="space-y-2 relative">
                        <Label className="text-xs font-semibold">
                            Products
                        </Label>
                        <ReusableCombobox
                            key="product-selector"
                            items={[]}
                            onSearch={GetProductsSearch}
                            value={salesOrder.subModelTblMain7[0]?.stockNumber}
                            onChange={(product) => {
                                if (!product) return;

                                const list =
                                    product.ib === 0 ? productUM2 : productUM1;
                                const defaultUM = list?.[0]?.um ?? "";

                                setSubModel(0, "stockNumber", product);
                                setSubModel(0, "um", defaultUM);
                            }}
                            getLabel={(product) => product?.stockDesc ?? ""}
                            getValue={(product) => product?.stockNumber ?? ""}
                            placeholder="Select Products"
                        />
                    </div>
                </div>
                {/* row 1: Qty, UM, Price */}
                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-x-6 gap-y-4 mt-3">
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Shipped Quantity :
                        </Label>
                        <Input
                            className="text-right font-mono font-bold bg-muted/30"
                            value={salesOrder.subModelTblMain7[0].pOut}
                            onChange={(e) =>
                                setSubModel(0, "pOut", e.target.value)
                            }
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            UM (Unit of Measure) :
                        </Label>
                        <ReusableCombobox
                            key="um-selector"
                            items={umOptions ?? []}
                            value={selectedUM}
                            onChange={(item) => {
                                setSubModel(0, "um", item?.um || "");
                            }}
                            getLabel={(item) => item?.um ?? ""}
                            getValue={(item) => item?.um ?? ""}
                            placeholder="Select UM"
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Selling Price :
                        </Label>
                        <Input
                            className="text-right font-mono"
                            placeholder="0.00"
                            value={salesOrder.subModelTblMain7[0].up}
                            onChange={(e) =>
                                setSubModel(0, "up", e.target.value)
                            }
                        />
                    </div>
                </div>
                {/* row 2: Discounts */}
                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-x-6 gap-y-4 mt-3">
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Peso Discount :
                        </Label>
                        <Input
                            className="text-right font-mono font-bold bg-muted/30"
                            value={salesOrder.subModelTblMain7[0].pDisct}
                            onChange={(e) =>
                                setSubModel(0, "pDisct", e.target.value)
                            }
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Less 1 (%) :
                        </Label>
                        <Input
                            type="type"
                            className="text-right font-mono"
                            placeholder="0"
                            value={salesOrder.subModelTblMain7[0].d1}
                            onChange={(e) =>
                                setSubModel(0, "d1", e.target.value)
                            }
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Less 2 (%) :
                        </Label>
                        <Input
                            type="type"
                            className="text-right font-mono"
                            placeholder="0"
                            value={salesOrder.subModelTblMain7[0].d2}
                            onChange={(e) =>
                                setSubModel(0, "d2", e.target.value)
                            }
                        />
                    </div>
                </div>
                {/* row 3: Balance & Misc */}
                <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-x-6 gap-y-4 mt-3">
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            Less 3 (%) :
                        </Label>
                        <Input
                            type="type"
                            className="text-right font-mono"
                            placeholder="0"
                            value={salesOrder.subModelTblMain7[0].d3}
                            onChange={(e) =>
                                setSubModel(0, "d3", e.target.value)
                            }
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            CS Balance :
                        </Label>
                        <Input
                            type="type"
                            placeholder="0"
                            className="bg-muted/10"
                            value={csBalance}
                            readOnly
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            IB Balance :
                        </Label>
                        <Input
                            type="number"
                            placeholder="0"
                            className="bg-muted/10"
                            value={ibBalance}
                            readOnly
                        />
                    </div>
                </div>
                {/* row 4: PC & Order Qty */}
                <div className="grid grid-cols-1 sm:grid-cols-2 gap-x-6 gap-y-4 mt-3">
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">
                            PC Balance :
                        </Label>
                        <Input
                            type="number"
                            placeholder="0"
                            className="bg-muted/10"
                            readOnly
                            value={pcBalance}
                        />
                    </div>
                    <div className="space-y-2">
                        <Label className="text-xs  font-bold text-primary">
                            Order Quantity :
                        </Label>
                        <Input
                            placeholder="Enter quantity"
                            className="border-primary/50 focus-visible:ring-primary"
                            value={salesOrder.subModelTblMain7[0].orderQty}
                            onChange={(e) =>
                                setSubModel(0, "orderQty", e.target.value)
                            }
                        />
                    </div>
                </div>
                {/* Remarks */}
                <div className="grid grid-cols-1 gap-x-6 gap-y-4 mt-3">
                    <div className="space-y-2">
                        <Label className="text-xs font-semibold">Remarks</Label>
                        <Input
                            placeholder="Enter any additional internal notes..."
                            onChange={(e) =>
                                setSubModel(0, "remarks", e.target.value)
                            }
                        />
                    </div>
                </div>
                {/* Action Button Section */}
                <div className="flex justify-end pt-4 border-t">
                    <Button
                        onClick={addItem}
                        className="gap-2 shadow-md hover:shadow-lg transition-all"
                    >
                        <PlusCircle className="h-4 w-4" />
                        Add Product
                    </Button>
                </div>
            </CardContent>
        </Card>
    );
};

export default Main2Input;
