import { validateProfile } from "./validateProfile.js";
import { validatePassword } from "./validatePassword.js"

export const validateRegister = (userData) => {

    validateProfile(userData);
    validatePassword(userData.userPassword);

};