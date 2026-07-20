import axios from "axios";
import PlsConnect from "./Connection";
import { useEffect, useState } from "react";

export function ClsN2(varamount: any) {
    const amount = parseFloat(String(varamount).replace(/,/g, ""));
    const formattedAmount = new Intl.NumberFormat("en-US", {
        style: "decimal",
        minimumFractionDigits: 2,
        maximumFractionDigits: 2,
    }).format(amount);

    return formattedAmount;
}

export async function AutoNumEntry(
    strFldCode: string,
    strTableName: string,
    intLength: number,
) {
    const response = await axios.get(
        `${PlsConnect()}/API/WebAPI/GetEntryAutoNum`,
        {
            params: {
                strURIFldCode: strFldCode,
                strURITableName: strTableName,
                intURILength: intLength,
            },
        },
    );
    return response.data;
}

export async function UserExist(Username: string) {
    try {
        const response = await axios.get(
            `${PlsConnect()}/API/WebAPI/LoginUser/UserExist`,
            {
                params: {
                    Username: Username,
                },
            },
        );
        const data = await response.data;
        return data;
    } catch {
    }
}

export const generateRandomText = () => {
    const chars = "ABCDEFGHIJKLMNPQRSTUVWXYZ123456789";
    let result = "";
    for (let i = 0; i < 5; i++) {
        result += chars.charAt(Math.floor(Math.random() * chars.length));
    }
    return result;
};

export function useCompanyName() {
    const [companyName, setCompanyName] = useState("Loading...");

    useEffect(() => {
        const fetchCompany = async () => {
            try {
                const response = await axios.get(
                    `${PlsConnect()}/API/VMACV/ListEntry/ListCompanyName`,
                );

                const data = response.data;

                if (data && data.length > 0) {
                    setCompanyName(data[0].cName);
                } else {
                    setCompanyName("No Company Found");
                }
            } catch {
                setCompanyName("Error loading company");
            }
        };

        fetchCompany();
    }, []);

    return companyName;
}
