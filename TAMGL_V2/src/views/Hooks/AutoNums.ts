import { UserSession } from "@/Authentication/SessionComponent";
import PlsConnect from "@/contexts/Connection";
import axios from "axios";

export async function GetAutoNum6() {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetAutoNum6`,
            {
                params: {
                    strVoucher: "SO",
                    strCnCode: UserSession().cnCode,
                },
            },
        );
        // Return the actual data field (e.g., response.data)
        return response.data;
    } catch (error) {
        console.error("ERROR FETCHING WEB API", error);
        return "ERROR";
    }
}
