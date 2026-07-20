import type { Config } from "tailwindcss";

export default {
    content: [
        "./index.html",
        "./src/**/*.{ts,tsx}", // ✅ must include all TSX files
    ],
    theme: {
        extend: {},
    },
    plugins: [],
} satisfies Config;
