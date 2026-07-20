import axios from "axios";
import PlsConnect from "@/contexts/Connection";
import { UserSession } from "@/Authentication/SessionComponent";

export async function GetSalesmanCustomer() {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/SWMGLWebAPI/Import/SalesmanCustomer`,
            {
                params: {
                    strURICNCode: UserSession().cnCode,
                    strURISMCode: UserSession().smCode,
                },
            },
        );
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
    }
}
