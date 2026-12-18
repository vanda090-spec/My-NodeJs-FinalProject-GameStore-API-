import { createLogger } from "../../utils/logger.js";
import { userDal } from "../../dal/users/users.dal.js";
import { validateProfile } from "../../utils/validateProfile.js";



const logger = createLogger("UsersInfoService");

export const getUsersService = async () => {

    const users = await userDal.getUsers();

    if (!users || users.length == 0) {
        const message = "Users not found";
        logger.warn(message);

        throw {
            status: 404,
            message: message
        };
    }

    const message = `Users found:${users.length}`;
    logger.info(message);

    const cleanUsers = users.map((user) => {
        const { userPassword, ...cleanUser } = user.toJSON();
        return cleanUser;
    });

    return {
        status: 200,
        message: message,
        users: cleanUsers
    };

}

export const getUserByIdService = async (userID) => {

    const user = await userDal.getUserById(userID);

    if (!user) {
        const message = `User ${userID} not found`;
        logger.warn(message);

        throw {
            status: 404,
            message: message
        };
    }

    const message = `User ${user.userName} found`;

    const { userPassword, ...cleanUser } = user.toJSON();

    logger.info(message);

    return {
        status: 200,
        message: message,
        user: cleanUser
    };
}

export const deleteUserService = async (userID) => {

    const user = await userDal.getUserById(userID);
    if (!user) {
        const message = `User ${userID} not found`;
        logger.warn(message);
        throw {
            status: 404,
            message
        }
    }
    try {
        await userDal.deleteUser(userID);
    } catch (err) {

        if (err.name === "SequelizeForeignKeyConstraintError") {
            throw {
                status: 409,
                message: "Cannot delete a user associated with existing orders"
            };
        }

        throw err;
    }
    const message = `User ${user.userName} deleted successfully`;
    logger.info(message);
    const { userPassword, ...cleanUser } = user.toJSON();
    return {
        status: 200,
        message: message,
        user: cleanUser
    };
};
export const updateProfileService = async (
    userID,
    userData,
    partial = false
) => {

    const user = await userDal.getUserById(userID);

    if (!user) {
        const message = `User ${userID} not found`;
        logger.warn(message);

        throw {
            status: 404,
            message
        };
    }

    if (!userData || typeof userData !== "object" ||
        Array.isArray(userData)) {
        throw {
            status: 400,
            message: "Invalid profile data"
        };
    }

    const allowedFields = [
        "userName",
        "userEmail",
        "userPhone",
        "userCountry"
    ];

    const profile = {};

    for (const field of allowedFields) {
        if (Object.hasOwn(userData, field)) {
            profile[field] = userData[field];
        }
    }

    if (Object.keys(profile).length === 0) {
        throw {
            status: 400,
            message: "No profile fields provided"
        };
    }

    const fullProfile = partial
        ? {
            userName: user.userName,
            userEmail: user.userEmail,
            userPhone: user.userPhone,
            userCountry: user.userCountry,
            ...profile
        }
        : profile;

    validateProfile(fullProfile);

    if (Object.hasOwn(profile, "userEmail")) {

        const existingEmail = await userDal.getUserByEmail(
            profile.userEmail
        );

        if (existingEmail &&
            existingEmail.userID !== user.userID) {
            throw {
                status: 409,
                message: "Email already exists"
            };
        }
    }

    if (Object.hasOwn(profile, "userName")) {

        const existingName = await userDal.getUserByName(
            profile.userName
        );

        if (existingName &&
            existingName.userID !== user.userID) {
            throw {
                status: 409,
                message: "Username already exists"
            };
        }
    }

    const updatedUser = await userDal.updateUser(
        userID,
        profile
    );

    if (!updatedUser) {
        throw {
            status: 404,
            message: "User not found"
        };
    }

    const { userPassword, ...cleanUser } = updatedUser.toJSON();

    const message = "Profile updated successfully";

    logger.info(message);

    return {
        status: 200,
        message,
        user: cleanUser
    };
};