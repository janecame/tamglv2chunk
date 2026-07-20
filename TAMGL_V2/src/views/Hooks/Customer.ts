import axios from "axios";
import PlsConnect from "@/contexts/Connection";

export type CustomerInfo = {
    controlNo: string;
    name: string;
    term: string;
    creditLimit: number | null;
};

/** Full customer record — the dropdown feed only carries ControlNo/CustName/Term/SPCode,
 *  so the credit limit has to be pulled per customer once one is selected. */
export async function GetCustomerInfo(controlNo: string) {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WEBAPI/GetCustomerInfo/${controlNo}`,
        );
        return response.data as CustomerInfo;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}
