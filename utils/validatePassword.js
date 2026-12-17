export const validatePassword = (userPassword) => {

    if (
        typeof userPassword !== "string" ||
        userPassword.length < 8 ||
        Buffer.byteLength(userPassword, "utf8") > 72
    ) {
        throw {
            status: 400,
            message: "Password must contain at least 8 characters and not exceed 72 bytes"
        };
    }
};