import { ModeToggle } from "@/components/mode-toggle";
import { TopBrand, TopNavLinks, TopUser } from "@/components/top-nav";
import { GalleryVerticalEndIcon } from "lucide-react";
import { Outlet } from "react-router-dom";
import { Toaster } from "sonner";

const data = {
    user: {
        name: "shadcn",
        email: "m@example.com",
        avatar: "/avatars/shadcn.jpg",
    },
    teams: [
        {
            name: "TRI-ACE",
            logo: <GalleryVerticalEndIcon />,
            plan: "Marketing",
        },
    ],
    navLinks: [{ title: "Sales Order", url: "/sales-order" }],
};

export default function DefaultLayout() {
    return (
        <div className="flex min-h-svh flex-col">
            <header className="flex h-16 shrink-0 items-center gap-2 border-b px-4 print:hidden">
                <TopBrand teams={data.teams} />
                <TopNavLinks items={data.navLinks} />
                <div className="ml-auto flex items-center gap-2">
                    <TopUser user={data.user} />
                    <ModeToggle />
                </div>
            </header>
            <div className="flex flex-1 flex-col gap-4 p-4">
                <Outlet />
                <Toaster />
            </div>
        </div>
    );
}
