import { create } from "zustand";
import {
    CustomerInterface,
    ProductsInterface,
    WarehouseInterface,
} from "./SalesOrderInterface";
import { today } from "@/contexts/DateToday";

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

export type SalesOrderStep = "setup" | "shopping";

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
    subModelTblMain7: [],
};

/** Applies the peso-then-cascading-percentage discount chain to a line and returns the derived totals. */
export function computeLineTotals(item: {
    up: number;
    pOut: number;
    pDisct: number;
    d1: number;
    d2: number;
    d3: number;
}) {
    const base = (Number(item.up) || 0) * (Number(item.pOut) || 0);

    let running = base;
    let totalDiscount = 0;

    const pesoDiscount = Number(item.pDisct) || 0;
    running -= pesoDiscount;
    totalDiscount += pesoDiscount;
    if (running < 0) running = 0;

    const d1Amt = running * ((Number(item.d1) || 0) / 100);
    running -= d1Amt;
    totalDiscount += d1Amt;

    const d2Amt = running * ((Number(item.d2) || 0) / 100);
    running -= d2Amt;
    totalDiscount += d2Amt;

    const d3Amt = running * ((Number(item.d3) || 0) / 100);
    running -= d3Amt;
    totalDiscount += d3Amt;

    return {
        soAmt: running,
        actDisct: totalDiscount,
        percentDisc: d1Amt + d2Amt + d3Amt,
    };
}

interface SalesOrderState {
    step: SalesOrderStep;
    salesOrder: SalesOrder;
    errors: Record<string, string>;
    items: SalesOrderSubModel[];
    /** The selected customer's credit limit. Kept outside `salesOrder` on purpose —
     *  it is display-only and must not be sent in the InsertMain6 payload.
     *  null = not loaded yet; 0 = no limit configured (treated as "don't warn"). */
    creditLimit: number | null;
    setStep: (step: SalesOrderStep) => void;
    setCreditLimit: (limit: number | null) => void;
    setField: (field: string, value: SalesOrder[keyof SalesOrder]) => void;
    addItemDirect: (
        product: ProductsInterface,
        um: string,
        unitPrice: number,
    ) => void;
    upsertItemDetailed: (
        product: ProductsInterface,
        um: string,
        details: Pick<
            SalesOrderSubModel,
            "pOut" | "up" | "pDisct" | "d1" | "d2" | "d3"
        >,
    ) => void;
    updateItem: (
        index: number,
        field: string,
        value: SalesOrderSubModel[keyof SalesOrderSubModel],
    ) => void;
    removeRow: (index: number) => void;
    clearItems: () => void;
    setError: (field: string, message: string) => void;
    clearErrors: () => void;
    reset: () => void;
}

export const useSalesOrderStore = create<SalesOrderState>((set) => ({
    step: "setup",
    salesOrder: initialState,
    errors: {},
    items: [],
    creditLimit: null,

    setStep: (step) => set({ step }),

    setCreditLimit: (creditLimit) => set({ creditLimit }),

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

    addItemDirect: (product, um, unitPrice) =>
        set((state) => {
            const existingIndex = state.items.findIndex(
                (item) =>
                    item.stockNumber?.stockNumber === product.stockNumber &&
                    item.um === um,
            );

            if (existingIndex !== -1) {
                const updated = [...state.items];
                const current = {
                    ...updated[existingIndex],
                    pOut: updated[existingIndex].pOut + 1,
                    orderQty: updated[existingIndex].orderQty + 1,
                };
                updated[existingIndex] = {
                    ...current,
                    ...computeLineTotals(current),
                };
                return { items: updated };
            }

            const base: SalesOrderSubModel = {
                ic: "",
                stockNumber: product,
                pOut: 1,
                up: unitPrice,
                cost: 0,
                vat: 0,
                actDisct: 0,
                pDisct: 0,
                um,
                rowNum: state.items.length + 1,
                orderQty: 1,
                d1: 0,
                d2: 0,
                d3: 0,
                soAmt: 0,
                percentDisc: 0,
            };

            const totals = computeLineTotals(base);

            return {
                items: [...state.items, { ...base, ...totals }],
            };
        }),

    // Commits hand-entered qty/price/discounts (the long-press flow). Targets
    // the same product+um line addItemDirect merges into, so tapping a product
    // and then editing it by hold updates that one line instead of adding a
    // duplicate. The entered values replace the line's — they are not added to
    // it, since the form is seeded with what is already in the cart.
    upsertItemDetailed: (product, um, details) =>
        set((state) => {
            const existingIndex = state.items.findIndex(
                (item) =>
                    item.stockNumber?.stockNumber === product.stockNumber &&
                    item.um === um,
            );

            if (existingIndex !== -1) {
                const updated = [...state.items];
                const current = {
                    ...updated[existingIndex],
                    ...details,
                    orderQty: details.pOut,
                };
                updated[existingIndex] = {
                    ...current,
                    ...computeLineTotals(current),
                };
                return { items: updated };
            }

            const base: SalesOrderSubModel = {
                ic: "",
                stockNumber: product,
                pOut: details.pOut,
                up: details.up,
                cost: 0,
                vat: 0,
                actDisct: 0,
                pDisct: details.pDisct,
                um,
                rowNum: state.items.length + 1,
                orderQty: details.pOut,
                d1: details.d1,
                d2: details.d2,
                d3: details.d3,
                soAmt: 0,
                percentDisc: 0,
            };

            return {
                items: [...state.items, { ...base, ...computeLineTotals(base) }],
            };
        }),

    updateItem: (index, field, value) =>
        set((state) => {
            const updated = [...state.items];
            const current = { ...updated[index], [field]: value };

            if (field === "pOut") {
                current.orderQty = value as SalesOrderSubModel["orderQty"];
            }

            const totals = computeLineTotals(current);
            updated[index] = { ...current, ...totals };

            return { items: updated };
        }),

    removeRow: (index) =>
        set((state) => ({
            items: state.items.filter((_, i) => i !== index),
        })),

    clearItems: () => set({ items: [] }),

    setError: (field, message) =>
        set((state) => ({
            errors: {
                ...state.errors,
                [field]: message,
            },
        })),

    clearErrors: () => set({ errors: {} }),

    reset: () =>
        set({
            step: "setup",
            salesOrder: initialState,
            errors: {},
            items: [],
            creditLimit: null,
        }),
}));
