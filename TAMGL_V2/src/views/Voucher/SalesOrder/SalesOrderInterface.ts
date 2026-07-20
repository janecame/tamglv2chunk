export type WarehouseInterface = {
    whCode: string;
    whDesc: string;
};

export type CustomerInterface = {
    controlNo: string;
    custName: string;
    term: number;
};

export type ProductsInterface = {
    stockNumber: string;
    stockDesc: string;
    ib: number;
    piece: number;
};

export type ProductDetailsInterface = {
    appliedSellingPrice: number;
};

export type ProductUM1 = {
    um: string;
};

export type ProductUM2 = {
    um: string;
};
