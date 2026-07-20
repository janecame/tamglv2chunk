import { create } from "zustand";
import {
    CustomerInterface,
    ProductsInterface,
    WarehouseInterface,
} from "./SalesOrderInterface";
import { today } from "@/contexts/DateToday";
import { CustomizeError } from "@/contexts/Sileos";

export interface SalesOrderSubModel {
    ic: string;
    stockNumber: ProductsInterface | null;
    pOut: number;
    up: number;
    cost: number;
    vat: number;
    actDisct: number;
    pDisct: number;
    um: string;
    rowNum: number;
    orderQty: number;
    d1: number;
    d2: number;
    d3: number;
    soAmt: number;
    percentDisc: number;
}

export interface SalesOrder {
    ic: string;
    voucher: string;
    docNum: string;
    userCode: string;
    reference: string;
    tDate: string;
    controlNo: CustomerInterface | null;
    term: number;
    whCode: WarehouseInterface | null;
    asmCode: string;
    serve: boolean;
    actDays: number;
    receiveAmt: number;
    cancelledTran: boolean;
    de: string;
    soAmt: number;
    poNum: string;
    plNum: string;
    post: boolean;
    destCode: string;
    spLevel: string;
    cnCode: string;
    remarks: string;
    void: boolean;
    subModelTblMain7: SalesOrderSubModel[];
}

interface SalesOrderState {
    salesOrder: SalesOrder;
    errors: Record<string, string>;
    items: SalesOrderSubModel[];
    setField: (field: string, value: any) => void;
    setSubModel: (index: number, field: string, value: any) => void;
    addRow: () => void;
    removeRow: (index: number) => void;
    addItem: () => void;
    setError: (field: string, message: string) => void;
    clearErrors: () => void;
    reset: () => void;
}

const initialSubModel: SalesOrderSubModel = {
    ic: "",
    stockNumber: null,
    pOut: 0,
    up: 0,
    cost: 0,
    vat: 0,
    actDisct: 0,
    pDisct: 0,
    um: "",
    rowNum: 1,
    orderQty: 0,
    d1: 0,
    d2: 0,
    d3: 0,
    soAmt: 0,
    percentDisc: 0,
};

const initialState: SalesOrder = {
    ic: "",
    voucher: "SO",
    docNum: "",
    userCode: "",
    reference: "NA",
    tDate: today,
    controlNo: null,
    term: 0,
    whCode: null,
    asmCode: "",
    serve: false,
    actDays: 0,
    receiveAmt: 0,
    cancelledTran: false,
    de: today,
    soAmt: 0,
    poNum: "NA",
    plNum: "",
    post: false,
    destCode: "",
    spLevel: "",
    cnCode: "",
    remarks: "NA",
    void: false,
    subModelTblMain7: [initialSubModel],
};

export const useSalesOrderStore = create<SalesOrderState>((set) => ({
    salesOrder: initialState,
    errors: {},
    items: [],

    addItem: () =>
        set((state) => {
            const current = state.salesOrder.subModelTblMain7[0];

            if (
                !current.stockNumber ||
                !current.um ||
                !current.pOut ||
                Number(current.pOut) <= 0
            ) {
                if (
                    !current.stockNumber ||
                    !current.um ||
                    !current.pOut ||
                    Number(current.pOut) <= 0
                ) {
                    CustomizeError(
                        "Please complete Product, UM, and Shipped Quantity before adding.",
                    );
                    return state;
                }
            }

            const base =
                (Number(current.up) || 0) * (Number(current.pOut) || 0);

            let running = base;

            const pesoDiscount = Number(current.pDisct) || 0;
            running -= pesoDiscount;
            if (running < 0) running = 0;

            const d1Amt = running * ((Number(current.d1) || 0) / 100);
            running -= d1Amt;

            const d2Amt = running * ((Number(current.d2) || 0) / 100);
            running -= d2Amt;

            const d3Amt = running * ((Number(current.d3) || 0) / 100);
            running -= d3Amt;

            const percentDiscountAmt = d1Amt + d2Amt + d3Amt;

            const finalItem = {
                ...current,
                soAmt: running,
                orderQty:
                    Number(current.orderQty) > 0
                        ? current.orderQty
                        : current.pOut,
                percentDisc: percentDiscountAmt,
            };

            return {
                items: [...state.items, finalItem],
                salesOrder: {
                    ...state.salesOrder,
                    subModelTblMain7: [initialSubModel],
                },
            };
        }),

    setField: (field, value) =>
        set((state) => ({
            salesOrder: {
                ...state.salesOrder,
                [field]: value,
            },
            errors: {
                ...state.errors,
                [field]: "",
            },
        })),

    setSubModel: (index, field, value) =>
        set((state) => {
            const updated = [...state.salesOrder.subModelTblMain7];
            updated[index] = {
                ...updated[index],
                [field]: value,
            };

            return {
                salesOrder: {
                    ...state.salesOrder,
                    subModelTblMain7: updated,
                },
            };
        }),

    addRow: () =>
        set((state) => ({
            salesOrder: {
                ...state.salesOrder,
                subModelTblMain7: [
                    ...state.salesOrder.subModelTblMain7,
                    {
                        ...initialSubModel,
                        rowNum: state.salesOrder.subModelTblMain7.length + 1,
                    },
                ],
            },
        })),

    removeRow: (index) =>
        set((state) => ({
            items: state.items.filter((_, i) => i !== index),
        })),

    setError: (field, message) =>
        set((state) => ({
            errors: {
                ...state.errors,
                [field]: message,
            },
        })),

    clearErrors: () => set({ errors: {} }),

    reset: () => set({ salesOrder: initialState, errors: {}, items: [] }),
}));
