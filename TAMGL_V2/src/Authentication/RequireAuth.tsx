import axios from "axios";
import { UserSession, ExpireComponentToken } from "./UserSession";
import { Navigate, Outlet } from "react-router-dom";

export const RequireAuth = () => {
    const session = UserSession();

    if (!session) {
        return <Navigate to="/login" replace />;
    }

    if (new Date(session.expiryTimeStamp) <= new Date()) {
        return <Navigate to="/SessionExpire" replace />;
    }

    const varToken = ExpireComponentToken(session);

    if (varToken) {
        axios.defaults.headers.common["Authorization"] = `Bearer ${varToken}`;
    }

    return <Outlet />;
};
