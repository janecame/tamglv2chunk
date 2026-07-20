import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
} from "@/components/ui/table";
import { useSalesOrderStore } from "../useSalesOrder";
import { useShallow } from "zustand/react/shallow";
import { ClsN2 } from "@/contexts/GlobalClass";
import { Button } from "@/components/ui/button";
const TableOrders = () => {
    const { items, removeRow } = useSalesOrderStore(
        useShallow((s) => ({ items: s.items, removeRow: s.removeRow })),
    );
    return (
        <div className="rounded-md border bg-card overflow-x-auto shadow-sm">
            <Table>
                <TableHeader className="bg-muted/50">
                    <TableRow>
                        <TableHead className="w-15">#</TableHead>
                        <TableHead className="min-w-50">Description</TableHead>
                        <TableHead className="text-right">Qty</TableHead>
                        <TableHead className="text-center">UM</TableHead>
                        <TableHead className="text-right min-w-25">
                            Unit Price
                        </TableHead>
                        <TableHead className="text-right">% Disc</TableHead>
                        <TableHead className="text-right">
                            Peso Discount
                        </TableHead>
                        <TableHead className="text-right">Vat</TableHead>
                        <TableHead className="text-right min-w-30">
                            Total
                        </TableHead>
                        <TableHead className="text-center">Action</TableHead>
                    </TableRow>
                </TableHeader>
                <TableBody>
                    {items.length === 0 ? (
                        <TableRow>
                            <TableCell
                                className="text-center py-10 text-muted-foreground italic"
                                colSpan={9}
                            >
                                No items added. Click "Add Product" above to
                                populate the order.
                            </TableCell>
                        </TableRow>
                    ) : (
                        items.map((item, index) => (
                            <TableRow key={index}>
                                <TableCell>{index + 1}</TableCell>
                                <TableCell>
                                    {item.stockNumber?.stockDesc}
                                </TableCell>
                                <TableCell className="text-right">
                                    {item.pOut}
                                </TableCell>
                                <TableCell className="text-center">
                                    {item.um}
                                </TableCell>
                                <TableCell className="text-right">
                                    {ClsN2(item.up)}
                                </TableCell>
                                <TableCell className="text-right">
                                    {ClsN2(item.percentDisc)}
                                </TableCell>
                                <TableCell className="text-right">
                                    {ClsN2(item.pDisct)}
                                </TableCell>
                                <TableCell className="text-right">
                                    {ClsN2(item.vat)}
                                </TableCell>
                                <TableCell className="text-right">
                                    {ClsN2(item.soAmt)}
                                </TableCell>
                                <TableCell className="text-center">
                                    <Button
                                        onClick={() => removeRow(index)}
                                        className="text-red-500 hover:text-red-700 text-sm font-medium"
                                    >
                                        Remove
                                    </Button>
                                </TableCell>
                            </TableRow>
                        ))
                    )}
                </TableBody>
            </Table>
        </div>
    );
};

export default TableOrders;
