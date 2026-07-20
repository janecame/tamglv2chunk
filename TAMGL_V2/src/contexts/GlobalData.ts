import axios from "axios";
import PlsConnect from "./Connection";
import { UserSession } from "@/Authentication/SessionComponent";

export async function GetListtblWarehouse() {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/GetListtblWarehouse`,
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
