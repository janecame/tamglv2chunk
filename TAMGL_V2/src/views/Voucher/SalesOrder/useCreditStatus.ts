import { useShallow } from "zustand/react/shallow";
import { useSalesOrderStore } from "./useSalesOrder";

/**
 * Cart total measured against the selected customer's credit limit.
 *
 * This is advisory only — it never blocks checkout. Note it compares the cart
 * against the raw limit and ignores what the customer already owes, so it can
 * read "within limit" for an order the backend still files as Status "S"
 * (InsertMain6 checks `creditLimit < receivables + unservedSOs + SOAmt`).
 *
 * A limit of 0 means "not configured" here and never warns — a quarter of
 * customers have 0, and warning on all of them would make the alert noise.
 */
export function useCreditStatus() {
    const { items, creditLimit } = useSalesOrderStore(
        useShallow((s) => ({
            items: s.items,
            creditLimit: s.creditLimit,
        })),
    );

    const total = items.reduce((sum, item) => sum + (Number(item.soAmt) || 0), 0);
    const limit = creditLimit ?? 0;
    const hasLimit = limit > 0;

    return {
        total,
        limit,
        hasLimit,
        /** Headroom left on the limit; negative once the cart exceeds it. */
        remaining: limit - total,
        isOver: hasLimit && total > limit,
    };
}
