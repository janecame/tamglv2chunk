import * as React from "react";

import { useAuth } from "@/Authentication/AuthProvider";
import { Avatar, AvatarFallback, AvatarImage } from "@/components/ui/avatar";
import { Button } from "@/components/ui/button";
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuLabel,
    DropdownMenuSeparator,
    DropdownMenuShortcut,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu";
import { cn } from "@/lib/utils";
import { ChevronsUpDownIcon, LogOutIcon, PlusIcon } from "lucide-react";
import { NavLink } from "react-router-dom";

type Team = {
    name: string;
    logo: React.ReactNode;
    plan: string;
};

export function TopBrand({ teams }: { teams: Team[] }) {
    const [activeTeam, setActiveTeam] = React.useState(teams[0]);

    if (!activeTeam) {
        return null;
    }

    return (
        <DropdownMenu>
            <DropdownMenuTrigger asChild>
                <Button
                    variant="ghost"
                    className="h-12 gap-2 px-2 data-[state=open]:bg-accent"
                >
                    <div className="flex aspect-square size-8 items-center justify-center rounded-lg bg-primary text-primary-foreground">
                        {activeTeam.logo}
                    </div>
                    <div className="grid flex-1 text-left text-sm leading-tight">
                        <span className="truncate font-medium">
                            {activeTeam.name}
                        </span>
                        <span className="truncate text-xs text-muted-foreground">
                            {activeTeam.plan}
                        </span>
                    </div>
                    <ChevronsUpDownIcon className="ml-1 size-4 opacity-60" />
                </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent className="min-w-56 rounded-lg" align="start">
                <DropdownMenuLabel className="text-xs text-muted-foreground">
                    Teams
                </DropdownMenuLabel>
                {teams.map((team, index) => (
                    <DropdownMenuItem
                        key={team.name}
                        onClick={() => setActiveTeam(team)}
                        className="gap-2 p-2"
                    >
                        <div className="flex size-6 items-center justify-center rounded-md border">
                            {team.logo}
                        </div>
                        {team.name}
                        <DropdownMenuShortcut>⌘{index + 1}</DropdownMenuShortcut>
                    </DropdownMenuItem>
                ))}
                <DropdownMenuSeparator />
                <DropdownMenuItem className="gap-2 p-2">
                    <div className="flex size-6 items-center justify-center rounded-md border bg-transparent">
                        <PlusIcon className="size-4" />
                    </div>
                    <div className="font-medium text-muted-foreground">
                        Add team
                    </div>
                </DropdownMenuItem>
            </DropdownMenuContent>
        </DropdownMenu>
    );
}

export function TopNavLinks({
    items,
}: {
    items: { title: string; url: string }[];
}) {
    return (
        <nav className="hidden items-center gap-1 md:flex">
            {items.map((item) => (
                <NavLink
                    key={item.url}
                    to={item.url}
                    className={({ isActive }) =>
                        cn(
                            "rounded-md px-3 py-2 text-sm font-medium transition-colors hover:bg-accent hover:text-accent-foreground",
                            isActive
                                ? "bg-accent text-accent-foreground"
                                : "text-muted-foreground"
                        )
                    }
                >
                    {item.title}
                </NavLink>
            ))}
        </nav>
    );
}

export function TopUser({
    user,
}: {
    user: {
        name: string;
        email: string;
        avatar: string;
    };
}) {
    const { logout } = useAuth();

    return (
        <DropdownMenu>
            <DropdownMenuTrigger asChild>
                <Button
                    variant="ghost"
                    className="h-12 gap-2 px-2 data-[state=open]:bg-accent"
                >
                    <Avatar className="h-8 w-8 rounded-lg">
                        <AvatarImage src={user.avatar} alt={user.name} />
                        <AvatarFallback className="rounded-lg">A</AvatarFallback>
                    </Avatar>
                    <span className="hidden text-sm font-medium sm:inline">
                        ADMIN
                    </span>
                    <ChevronsUpDownIcon className="ml-1 size-4 opacity-60" />
                </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent className="min-w-56 rounded-lg" align="end">
                <DropdownMenuLabel className="p-0 font-normal">
                    <div className="flex items-center gap-2 px-1 py-1.5 text-left text-sm">
                        <Avatar className="h-8 w-8 rounded-lg">
                            <AvatarImage src={user.avatar} alt={user.name} />
                            <AvatarFallback className="rounded-lg">
                                A
                            </AvatarFallback>
                        </Avatar>
                        <div className="grid flex-1 text-left text-sm leading-tight">
                            <span className="truncate text-xs">ADMIN</span>
                        </div>
                    </div>
                </DropdownMenuLabel>
                <DropdownMenuSeparator />
                <DropdownMenuItem onClick={() => logout()}>
                    <LogOutIcon />
                    Log out
                </DropdownMenuItem>
            </DropdownMenuContent>
        </DropdownMenu>
    );
}
