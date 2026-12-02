export const validateRegister = (userData) => {

    const { userName, userPassword, userEmail, userPhone, userCountry } = userData;

    if (typeof userName !== "string" || !/^[a-z]{1,20}$/i.test(userName)) {
        throw {
            status: 400,
            message: "Username must contain 1-20 English letters"
        };
    }

    if (typeof userPassword !== "string" || userPassword.length < 6 || userPassword.length > 100) {
        throw {
            status: 400,
            message: "Password must contain between 6 and 100 characters"
        };
    }

    if (typeof userEmail !== "string" || !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(userEmail)) {
        throw {
            status: 400,
            message: "Invalid email address"
        };
    }

    if (typeof userPhone !== "string" || !/^[0-9]{9,15}$/.test(userPhone)) {
        throw {
            status: 400,
            message: "Phone number must contain between 9 and 15 digits"
        };
    }

    if (typeof userCountry !== "string" || !/^[a-z]+$/i.test(userCountry)) {
        throw {
            status: 400,
            message: "Country must contain English letters only"
        };
    }
};