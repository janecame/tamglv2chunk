import { Input } from "@/components/ui/input";
import { Label } from "@/components/ui/label";

const MainHeader = ({ docNum }: { docNum: string }) => {
    return (
        <div className="flex flex-col sm:flex-row justify-between items-start sm:items-center border-b pb-4 gap-4">
            <div>
                <h1 className="text-2xl md:text-3xl font-bold tracking-tight text-primary">
                    Sales Order
                </h1>
                <p className="text-sm text-muted-foreground">
                    Create and manage customer sales orders with real-time
                    tracking.
                </p>
            </div>
            <div className="flex items-center gap-3 bg-muted/50 p-2 rounded-lg border w-full sm:w-auto justify-between sm:justify-start">
                <Label
                    htmlFor="docNum"
                    className="text-xs font-bold uppercase tracking-wider text-muted-foreground ml-2"
                >
                    Document #
                </Label>
                <Input
                    id="docNum"
                    className="w-32 bg-background font-mono text-right font-bold border-none shadow-none focus-visible:ring-0"
                    value={docNum}
                    readOnly
                />
            </div>
        </div>
    );
};

export default MainHeader;
