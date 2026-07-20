import PlsConnect from "@/contexts/Connection";
import axios from "axios";
import { createContext, ReactNode, useContext } from "react";
import { useNavigate } from "react-router-dom";
import {
    ExpireComponentToken,
    UserSessionCredentials,
} from "./SessionComponent";
import { AuthContextType } from "./ModelSecurity";
import { FailedLogin, SuccessLogin } from "@/contexts/Sileos";

interface UserSessionData {
    userCode: number;
    userName: string;
    completeName: string | null;
    groupCode: number;
    token: string;
    expiresIn: number;
    expiryTimeStamp: string;
    cnCode: string | null;
    active: boolean;
    smCode: string;
}
const AuthContext = createContext<AuthContextType | null>(null);

export const AuthProvider = ({ children }: { children: ReactNode }) => {
    const navigate = useNavigate();

    const login = async (userData: {
        strPassword: string;
        strUserName: string;
    }): Promise<UserSessionData | null> => {
        const response2 = await axios.get(
            `${PlsConnect()}/API/WebAPI/tblUserAll/GetLoginlALlUserInfo`,
            {
                params: userData,
            },
        );
        if (response2.status === 200) {
            const data = await response2.data;
            SuccessLogin();
            UserSessionCredentials(data);
            if (data) {
                ExpireComponentToken(data);
                return data;
            }
        } else {
            FailedLogin();
        }
        return null;
    };

    const logout = async () => {
        if (ExpireComponentToken(null) === null) {
            navigate("/login");
        }
    };
    return (
        <AuthContext.Provider
            value={{
                login,
                logout,
            }}
        >
            {children}
        </AuthContext.Provider>
    );
};

export const useAuth = () => {
    const context = useContext(AuthContext);
    if (!context) {
        throw new Error("useAuth must be used within an AuthProvider");
    }
    return context;
};
