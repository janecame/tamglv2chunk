import { cn } from "@/lib/utils";
import { Button } from "@/components/ui/button";
import {
    Field,
    FieldGroup,
    FieldLabel,
    FieldSeparator,
} from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { useAuth } from "@/Authentication/AuthProvider";
import { UserExist } from "@/contexts/GlobalClass";
import { FailedLogin, SuccessLogin } from "@/contexts/Sileos";
import { UserSession } from "@/Authentication/SessionComponent";
import { Register } from "@/views/Register";

export function LoginForm({
    className,
    ...props
}: React.ComponentProps<"form">) {
    const [strUserName, setUserName] = useState("");
    const [strPassword, setPassword] = useState("");
    const [loading, setLoading] = useState(false);

    const navigate = useNavigate();
    const { login } = useAuth();

    async function onSubmit() {
        const payload = {
            strUserName,
            strPassword,
        };
        try {
            setLoading(true);
            if ((await UserExist(strUserName)) === false) {
                FailedLogin();
            } else {
                const response = await login(payload);

                if (response) {
                    navigate("/sales-order");
                    SuccessLogin();
                    setLoading(false);
                } else {
                    FailedLogin();
                }
            }
        } catch (error) {
            console.error(error);
            FailedLogin();
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        if (UserSession()) {
            navigate("/sales-order");
        }
    }, [navigate]);

    const getAppKey = localStorage.getItem("UserSessionAppKey");

    return (
        <form
            className={cn("flex flex-col gap-6", className)}
            onSubmit={(e) => {
                e.preventDefault();
                onSubmit();
            }}
            {...props}
        >
            <FieldGroup>
                <div className="flex flex-col items-center gap-1 text-center">
                    <h1 className="text-2xl font-bold">
                        Login to your account
                    </h1>
                    <p className="text-sm text-balance text-muted-foreground">
                        Enter your username below to login to your account
                    </p>
                </div>
                <Field>
                    <FieldLabel htmlFor="userName">Username</FieldLabel>
                    <Input
                        id="userName"
                        placeholder="e.g. abcdef"
                        required
                        className="bg-background"
                        value={strUserName}
                        onChange={(e) => setUserName(e.target.value)}
                    />
                </Field>
                <Field>
                    <div className="flex items-center">
                        <FieldLabel htmlFor="password">Password</FieldLabel>
                    </div>
                    <Input
                        id="password"
                        type="password"
                        placeholder="*********"
                        required
                        className="bg-background"
                        value={strPassword}
                        onChange={(e) => setPassword(e.target.value)}
                    />
                </Field>
                <Field>
                    <Button type="submit" disabled={loading}>
                        {loading ? "Logging in..." : "Login"}
                    </Button>
                </Field>
                {getAppKey ? (
                    ""
                ) : (
                    <>
                        <FieldSeparator>
                            Don&apos;t have an account?{" "}
                        </FieldSeparator>
                        <Field>
                            <Register />
                        </Field>
                    </>
                )}
            </FieldGroup>
        </form>
    );
}
