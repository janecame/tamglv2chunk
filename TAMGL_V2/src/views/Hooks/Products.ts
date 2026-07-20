import axios from "axios";
import PlsConnect from "@/contexts/Connection";
import { UserSession } from "@/Authentication/SessionComponent";

export async function GetProducts() {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetProducts`,
            {
                params: {
                    cncode: UserSession().cnCode,
                },
            },
        );
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}

export async function GetProductsSearch(searchTerm: string) {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetProductsSearch`,
            {
                params: {
                    cncode: UserSession().cnCode,
                    searchTerm,
                },
            },
        );
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}

export type ProductsPagedResponse = {
    items: Awaited<ReturnType<typeof GetProductsSearch>>;
    totalCount: number;
};

export async function GetProductsPaged(
    searchTerm: string,
    page: number,
    pageSize: number,
): Promise<ProductsPagedResponse | undefined> {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetProductsPaged`,
            {
                params: {
                    cncode: UserSession().cnCode,
                    searchTerm,
                    page,
                    pageSize,
                },
            },
        );
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}

export const GetProductsSellingPrice = async (
    stocknumber: string,
    spo: string,
    um: string,
    whcode: string,
) => {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetIndProductsEncodeCostUP`,
            {
                params: {
                    strURIStockNumber: stocknumber,
                    strURISPO: spo,
                    strURIUM: um,
                    strURICostMethod: 1,
                    strURIWHCode: whcode,
                    strURICNCode: UserSession().cnCode,
                },
            },
        );
        return response.data;
    } catch (error) {
        console.error("Error fetching product details:", error);
    }
};

export const GetProductsSellingPriceEncode = async (
    stocknumber: string,
    spo: string,
    um: string,
    whcode: string,
) => {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetIndProductsEncode`,
            {
                params: {
                    strURIStockNumber: stocknumber,
                    strURISPO: spo,
                    strURIUM: um,
                    strURICostMethod: 1,
                    strURIWHCode: whcode,
                    strURICNCode: UserSession().cnCode,
                },
            },
        );
        return response.data;
    } catch (error) {
        console.error("Error fetching product details:", error);
    }
};

export async function GetProductsUM1() {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetListtblUM`,
        );
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}

export async function GetProductsUM2() {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetListtblUM1`,
        );
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}
