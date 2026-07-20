export const fetchData = async <T>(
    apiCall: () => Promise<T[] | null>,
    setter: React.Dispatch<React.SetStateAction<T[]>>,
) => {
    try {
        const res = await apiCall();
        setter(res ?? []);
    } catch (error) {
        console.error("Error fetching data:", error);
    }
};
