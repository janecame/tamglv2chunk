export const getPhilippineTime = (): string => {
    const philippinesTime = new Date();

    const formattedDate = philippinesTime.toLocaleDateString("en-PH", {
        weekday: "long",
        year: "numeric",
        month: "long",
        day: "2-digit",
    });

    const formattedTime = philippinesTime.toLocaleTimeString("en-PH", {
        hour: "2-digit",
        minute: "2-digit",
        hour12: true,
    });

    return `${formattedDate} at ${formattedTime}`;
};
