import { sileo } from "sileo";

export const SuccessToast = () => {
    sileo.success({
        title: "Changes Saved",
        description: "Changes saved successfully to the database.",
    });
};
export const ErrorToast = () => {
    sileo.error({
        title: "Something Went Wrong",
        description: "Please try again.",
    });
};

export const SuccessLogin = () => {
    sileo.success({
        title: "Login Successfully",
    });
};

export const FailedLogin = () => {
    sileo.error({
        title: "Invalid Credentials!",
    });
};

export const CustomizeError = (description: string) => {
    sileo.error({
        title: description,
    });
};
