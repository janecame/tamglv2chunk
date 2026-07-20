import { ModelUserSession } from "./ModelSecurity";

export function UserSessionCredentials(data: ModelUserSession) {
    localStorage.setItem("UserSession", JSON.stringify(data));
}
export function UserSession() {
    const userSession = localStorage.getItem("UserSession");
    return userSession ? JSON.parse(userSession) : null;
}
export function ClearLocalStorageItem(key: string) {
    localStorage.removeItem(key);
}

export const ExpireComponentToken = (
    varuserSession: ModelUserSession | null,
) => {
    if (varuserSession !== null) {
        varuserSession.expiryTimeStamp = new Date(
            new Date().getTime() + varuserSession.expiresIn * 1000,
        ).toISOString();

        if (new Date() < new Date(varuserSession.expiryTimeStamp)) {
            return varuserSession.token;
        } else {
            ClearLocalStorageItem("UserSession");
        }
    } else {
        ClearLocalStorageItem("UserSession");
        return null;
    }
};
