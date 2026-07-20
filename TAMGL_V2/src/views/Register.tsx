import { Button } from "@/components/ui/button";
import {
    Dialog,
    DialogClose,
    DialogContent,
    DialogDescription,
    DialogFooter,
    DialogHeader,
    DialogTitle,
    DialogTrigger,
} from "@/components/ui/dialog";
import { Field, FieldGroup } from "@/components/ui/field";
import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";
import PlsConnect from "@/contexts/Connection";
import { generateRandomText } from "@/contexts/GlobalClass";
import { ErrorToast, SuccessToast } from "@/contexts/Sileos";
import axios from "axios";
import { useState } from "react";

export function Register() {
    const generatedAppKey = generateRandomText();
    const [open, setOpen] = useState(false);

    const handlePost = async () => {
        localStorage.setItem("UserSessionAppKey", generatedAppKey);

        try {
            const payload = {
                AppKey: generatedAppKey,
            };
            const response = await axios.post(
                `${PlsConnect()}/API/WEBAPI/RegisterAppkey`,
                payload,
            );
            if (response.status === 200) {
                SuccessToast();
            }
            setOpen(false);
        } catch (error) {
            console.error("ERROR POSTING", error);
            ErrorToast();
        }
    };

    return (
        <Dialog open={open} onOpenChange={setOpen}>
            <DialogTrigger asChild>
                <Button variant="outline" className="w-full">
                    Register
                </Button>
            </DialogTrigger>

            <DialogContent className="sm:max-w-sm">
                <DialogHeader>
                    <DialogTitle>Register App Key</DialogTitle>
                    <DialogDescription>
                        Generate a unique security key to authorize your
                        connection to the Tri-Ace Marketing platform. Click
                        "Post" to save it.
                    </DialogDescription>

                    <FieldGroup>
                        <Field>
                            <Label htmlFor="name-1">App Key: </Label>
                            <Input
                                id="name-1"
                                value={generatedAppKey}
                                disabled
                            />
                        </Field>
                    </FieldGroup>
                </DialogHeader>

                <DialogFooter>
                    <DialogClose asChild>
                        <Button variant="outline">Cancel</Button>
                    </DialogClose>

                    <Button type="button" onClick={handlePost}>
                        Post
                    </Button>
                </DialogFooter>
            </DialogContent>
        </Dialog>
    );
}
