import { GalleryVerticalEnd } from "lucide-react";
import { LoginForm } from "@/components/login-form";
import { useCompanyName } from "@/contexts/GlobalClass";

export default function Login() {
    const tagline = "Elevating Brands Through Triple-Tier Innovation..";
    const companyName = useCompanyName();
    return (
        <div className="grid min-h-svh lg:grid-cols-2">
            <div className="flex flex-col gap-4 p-6 md:p-10">
                <div className="flex justify-center gap-2 md:justify-start">
                    <a href="#" className="flex items-center gap-2 font-medium">
                        <div className="flex size-6 items-center justify-center rounded-md bg-primary text-primary-foreground">
                            <GalleryVerticalEnd className="size-4" />
                        </div>
                        {companyName}
                    </a>
                </div>
                <div className="flex flex-1 items-center justify-center">
                    <div className="w-full max-w-xs">
                        <LoginForm />
                    </div>
                </div>
            </div>

            <div className="relative hidden bg-zinc-900 lg:flex items-center justify-center p-12 overflow-hidden">
                <div className="absolute inset-0 bg-linear-to-br from-primary/20 to-transparent" />
                <div className="absolute -top-[10%] -right-[10%] size-96 rounded-full bg-primary/10 blur-3xl" />

                <div className="relative z-10 w-full max-w-xl text-center">
                    <h1 className="text-5xl font-bold tracking-tight text-white mb-6">
                        {companyName}
                    </h1>
                    <p className="text-xl text-zinc-400 font-light leading-relaxed">
                        {tagline}
                    </p>
                    <div className="mt-10 flex justify-center">
                        <div className="h-1 w-20 bg-primary rounded-full" />
                    </div>
                </div>
            </div>
        </div>
    );
}
