import { hashPassword } from "../../utils/hashPassword.js";
import { comparePassword } from "../../utils/comparePassword.js";
import { createToken } from "../../utils/token.js";
import { createLogger } from "../../utils/logger.js";
import { validateRegister } from "../../utils/validateRegister.js";
import { validatePassword } from "../../utils/validatePassword.js";

import { userDal } from "../../dal/users/users.dal.js";


const logger = createLogger("UsersAuthService");

export const logUserService = async (userName, userPassword) => {

    const user = await userDal.getUserByName(userName);

    if (!user) {
        const message = "Invalid username or password";
        logger.warn(message);
        throw { status: 401, message };
    }

    const isValid = await comparePassword(
        userPassword,
        user.userPassword
    );

    if (!isValid) {
        const message = "Invalid username or password";
        logger.warn(message);
        throw { status: 401, message };
    }
    const token = createToken(
        {
            userID: user.userID,
            userName: user.userName,
            role: "customer"
        },
        {
            expiresIn: "1h"
        }
    );
    const message = `User ${userName} logged in`;
    logger.info(message);
    return { status: 200, message, token };
};

export const registerUserService = async (userData) => {

    validateRegister(userData);
    const existingName = await userDal.getUserByName(
        userData.userName
    );

    if (existingName) {
        throw {
            status: 409,
            message: "Username already exists"
        };
    }

    const existingUser = await userDal.getUserByEmail(userData.userEmail);

    if (existingUser) {
        throw { status: 409, message: "Email already exists" };
    }
    userData.userPassword = await hashPassword(userData.userPassword);

    const user = await userDal.registerUser(userData);

    if (!user) {
        const message = "Invalid data";
        logger.error(message);
        throw { status: 400, message: message };
    }

    const { userPassword, ...cleanUser } = user.toJSON();
    const message = `New user ${user.userName} registered`;

    logger.info(message);

    return { status: 201, message, user: cleanUser };
};

export const updateUserService = async (userID, updatedPassword) => {

    const hashedPassword = await hashPassword(updatedPassword);

    const user = await userDal.updateUser(userID, { userPassword: hashedPassword })

    if (!user) {
        const message = `User ${userID} not found`;
        logger.warn(message);
        throw { status: 404, message: message };
    }

    const { userPassword, ...cleanUser } = user;
    const message = `Password updated for ${userID}`;
    logger.info(message);
    return { status: 200, message: message, user: cleanUser };
};

export const userResetService = async (userID, newPassword) => {
    if (!userID || !newPassword) {
        const message = "Invalid password";
        logger.error(message)
        throw { status: 400, message: message };
    }

    const hashedPassword = await hashPassword(newPassword);

    const user = await userDal.updateUser(userID, { userPassword: hashedPassword });

    if (!user) {
        const message = `User ${userID} not found`;
        logger.warn(message)
        throw { status: 404, message: message };
    }

    const { userPassword, ...cleanUser } = user;
    const message = "Password has been reset successfuly";
    logger.info(message);
    return { status: 200, message: message, user: cleanUser }
};

export const changePasswordService = async (userID, currentPassword, newPassword) => {

    if (typeof currentPassword !== "string" || currentPassword.length === 0
    ) {
        throw {
            status: 400,
            message: "Current password is required"
        };
    }

    validatePassword(newPassword);

    const user = await userDal.getUserById(userID);

    if (!user) {
        throw {
            status: 404,
            message: "User not found"
        };
    }

    const isValid = await comparePassword(
        currentPassword,
        user.userPassword
    );

    if (!isValid) {
        throw {
            status: 400,
            message: "Current password is incorrect"
        };
    }

    const isSamePassword = await comparePassword(
        newPassword,
        user.userPassword
    );

    if (isSamePassword) {
        throw {
            status: 400,
            message: "New password must be different from current password"
        };
    }

    const hashedPassword = await hashPassword(newPassword);

    const updatedUser = await userDal.updateUser(userID, {
        userPassword: hashedPassword
    });

    if (!updatedUser) {
        throw {
            status: 404,
            message: "User not found"
        };
    }

    const message = "Password updated successfully";

    logger.info(`Password updated for user ${userID}`);

    return { status: 200, message };
};


