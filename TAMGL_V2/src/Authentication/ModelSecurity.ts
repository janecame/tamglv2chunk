export type ModelUserSession = {
    userCode: string;
    userName: string;
    completeName: string | null;
    groupCode: number;
    token: string;
    expiresIn: number;
    expiryTimeStamp: string;
    cnCode: string | null;
    active: boolean;
    smCode: string;
};

export interface AuthContextType {
    login: (userData: {
        strUserName: string;
        strPassword: string;
    }) => Promise<ModelUserSession | null>;
    logout: () => Promise<void>;
}
