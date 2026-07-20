import React from "react";
import ReactDOM from "react-dom/client";
import "./index.css";
import { TooltipProvider } from "@/components/ui/tooltip";
import { RouterProvider } from "react-router-dom";
import router from "./router";
import { ThemeProvider } from "./components/ui/theme-provider";
import { Toaster } from "sileo";

ReactDOM.createRoot(document.getElementById("root")!).render(
    <React.StrictMode>
        <ThemeProvider defaultTheme="dark" storageKey="vite-ui-theme">
            <TooltipProvider>
                <Toaster theme="system" position="top-center" />
                <RouterProvider router={router} />
            </TooltipProvider>
        </ThemeProvider>
    </React.StrictMode>,
);
