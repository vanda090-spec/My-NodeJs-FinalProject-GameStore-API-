import { logUserService, registerUserService, changePasswordService } from "../../services/users/users.auth.service.js";

export const logUser = async (req, res) => {
    try {
        const { userName, userPassword } = req.body;

        const response = await logUserService(userName, userPassword);

        const { status, ...data } = response;

        res.status(status).json(data);

    } catch (err) {
        res.status(err.status || 500).json({
            message: err.status
                ? err.message
                : "Internal server error"
        });
    }
};

export const regUser = async (req, res) => {
    try {

        const userData = req.body;

        const response = await registerUserService(userData);

        const { status, ...data } = response

        res.status(status).json(data)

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
}


export const changePassword = async (req, res) => {
    try {

        const { userID } = req.user;

        const { currentPassword, newPassword } = req.body;

        const response = await changePasswordService(
            userID,
            currentPassword,
            newPassword
        );

        const { status, ...data } = response;

        res.status(status).json(data);

    } catch (err) {

        res.status(err.status || 500).json({
            message: err.status
                ? err.message
                : "Internal server error"
        });
    }
};
