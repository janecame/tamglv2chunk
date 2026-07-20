import { useState, useEffect, useMemo } from "react";
import {
    Combobox,
    ComboboxContent,
    ComboboxInput,
    ComboboxItem,
    ComboboxList,
} from "@/components/ui/combobox";

interface ReusableComboboxProps<T> {
    items: T[];
    value?: T | null;
    onChange: (item: T | null) => void;
    getLabel: (item: T) => string;
    getValue: (item: T) => string;
    placeholder?: string;
    /** Extra classes for the combobox input (e.g. to size it up). */
    className?: string;
    /** When provided, filtering is delegated to this async server call instead of filtering `items` client-side. Use for large datasets. */
    onSearch?: (term: string) => Promise<T[] | undefined>;
}

export function ReusableCombobox<T>({
    items,
    value,
    onChange,
    getLabel,
    getValue,
    placeholder = "Select...",
    className,
    onSearch,
}: ReusableComboboxProps<T>) {
    const [inputValue, setInputValue] = useState("");
    const [searchTerm, setSearchTerm] = useState("");
    const [serverItems, setServerItems] = useState<T[]>([]);

    useEffect(() => {
        if (value) {
            setInputValue(getLabel(value));
        } else {
            setInputValue("");
        }
    }, [value]);

    useEffect(() => {
        const timeout = setTimeout(() => setSearchTerm(inputValue), 150);
        return () => clearTimeout(timeout);
    }, [inputValue]);

    useEffect(() => {
        if (!onSearch) return;
        let cancelled = false;
        onSearch(searchTerm).then((results) => {
            if (!cancelled) setServerItems(results ?? []);
        });
        return () => {
            cancelled = true;
        };
    }, [onSearch, searchTerm]);

    const filteredItems = useMemo(() => {
        if (onSearch) return serverItems;
        const term = searchTerm.toLowerCase();
        if (!term) return items;
        return items.filter((item) =>
            getLabel(item).toLowerCase().includes(term),
        );
    }, [items, searchTerm, onSearch, serverItems]);

    return (
        <Combobox
            value={value ? getValue(value) : ""}
            onValueChange={(val) => {
                const selected = filteredItems.find((item) => getValue(item) === val);
                if (selected) {
                    onChange(selected);
                }
            }}
        >
            <ComboboxInput
                className={className}
                placeholder={placeholder}
                value={inputValue}
                onChange={(e) => {
                    const val = e.target.value;
                    setInputValue(val);

                    if (!val) {
                        onChange(null);
                    }
                }}
            />

            <ComboboxContent>
                <ComboboxList>
                    {filteredItems.map((item) => (
                        <ComboboxItem
                            key={getValue(item)}
                            value={getValue(item)}
                        >
                            {getLabel(item)}
                        </ComboboxItem>
                    ))}
                </ComboboxList>
            </ComboboxContent>
        </Combobox>
    );
}
