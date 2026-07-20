import { TimerOff, ArrowRight, RefreshCcw } from "lucide-react";
import { Button } from "@/components/ui/button"; // Assuming shadcn/ui
import {
    Card,
    CardContent,
    CardDescription,
    CardFooter,
    CardHeader,
    CardTitle,
} from "@/components/ui/card";

export function SessionExpired() {
    const handleLoginRedirect = () => {
        localStorage.clear();
        window.location.href = "/login";
    };

    return (
        <div className="fixed inset-0 z-50 flex items-center justify-center bg-background/80 backdrop-blur-sm">
            <Card className="w-full max-w-md animate-in fade-in zoom-in duration-300 shadow-xl border-primary/20">
                <CardHeader className="text-center">
                    <div className="mx-auto mb-4 flex size-16 items-center justify-center rounded-full bg-muted">
                        <TimerOff className="size-8 text-muted-foreground" />
                    </div>
                    <CardTitle className="text-2xl font-bold tracking-tight">
                        Session Expired
                    </CardTitle>
                    <CardDescription className="text-base">
                        For your security, you have been logged out due to
                        inactivity.
                    </CardDescription>
                </CardHeader>

                <CardContent className="text-center text-sm text-muted-foreground">
                    Don't worry, your progress is saved (if applicable). Please
                    sign back in to continue managing <strong>TRI-ACE</strong>.
                </CardContent>

                <CardFooter className="flex flex-col gap-2">
                    <Button
                        onClick={handleLoginRedirect}
                        className="w-full gap-2 transition-all hover:gap-3"
                    >
                        Go to Login <ArrowRight className="size-4" />
                    </Button>
                    <Button
                        variant="ghost"
                        onClick={() => window.location.reload()}
                        className="w-full text-xs text-muted-foreground"
                    >
                        <RefreshCcw className="mr-2 size-3" />
                        Try to refresh page
                    </Button>
                </CardFooter>
            </Card>
        </div>
    );
}
