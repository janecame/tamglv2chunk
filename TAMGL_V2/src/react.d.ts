import { ClientData } from "./ClientProps";

declare module "@tanstack/react-table" {
    interface TableMeta<TData> {
        openEditDialog: (client: ClientData) => void;
    }
}
