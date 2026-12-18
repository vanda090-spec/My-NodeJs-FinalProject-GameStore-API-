import { getUsersService, getUserByIdService, deleteUserService, updateProfileService } from "../../services/users/users.info.service.js";

export const getAllUsers = async (req, res) => {
    try {
        const userID = req.user.userID;

        const response = await getUsersService(userID);
        const { status, ...data } = response;

        res.status(status).json(data);
    } catch (err) {

        res.status(err.status || 500).json(err.message)
    }
}

export const getUserById = async (req, res) => {
    try {
        const { userID } = req.params;

        const response = await getUserByIdService(userID);
        const { status, ...data } = response;

        res.status(status).json(data)
    }
    catch (err) {
        res.status(err.status || 500).json(err.message);
    }
}

export const deleteUserByID = async (req, res) => {
    try {

        const { userID } = req.params;

        const response = await deleteUserService(userID);
        const { status, ...data } = response;

        res.status(status).json(data);
    }
    catch (err) {
        res.status(err.status || 500).json({
            message: err.status
                ? err.message
                : "Internal server error"
        });
    }
}

export const getMe = async (req, res) => {
    try {
        const { userID } = req.user
        const response = await getUserByIdService(userID)
        const { status, ...data } = response;

        res.status(status).json(data)
    }
    catch (err) {
        res.status(err.status || 500).json(err.message)
    }
}

export const updateMe = async (req, res) => {
    try {
        const { userID } = req.user;

        const response = await updateProfileService(
            userID,
            req.body,
            req.method === "PATCH"
        );

        const { status, ...data } = response;

        res.status(status).json(data);

    } catch (err) {

        if (err.name === "SequelizeUniqueConstraintError") {
            return res.status(409).json({
                message: "Username or email already exists"
            });
        }

        res.status(err.status || 500).json({
            message: err.status
                ? err.message
                : "Internal server error"
        });
    }
};