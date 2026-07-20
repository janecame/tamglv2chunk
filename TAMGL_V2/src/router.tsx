import { createBrowserRouter, Navigate } from "react-router-dom";

//AUTHENTICATION
import Login from "./views/Login";

//NOTFOUND
import NotFound from "./NotFound";

//LAYOUT
import DefaultLayout from "./contexts/DefaultLayout";
import { AuthProvider } from "./Authentication/AuthProvider";
import { RequireAuth } from "./Authentication/RequireAuth";
import { SessionExpired } from "./SessionExpire";
import SalesOrder from "./views/Voucher/SalesOrder/SalesOrder";

const router = createBrowserRouter([
    {
        path: "/",
        element: (
            <AuthProvider>
                <DefaultLayout />
            </AuthProvider>
        ),
        children: [
            {
                element: <RequireAuth />,
                children: [
                    //Entries
                    {
                        path: "/",
                        element: <Navigate to="/login" />,
                    },
                    {
                        path: "/sales-order",
                        element: <SalesOrder />,
                    },
                ],
            },
        ],
    },
    {
        path: "*",
        element: <NotFound />,
    },
    {
        path: "/login",
        element: (
            <AuthProvider>
                <Login />
            </AuthProvider>
        ),
    },
    {
        path: "/SessionExpire",
        element: <SessionExpired />,
    },
]);

export default router;
