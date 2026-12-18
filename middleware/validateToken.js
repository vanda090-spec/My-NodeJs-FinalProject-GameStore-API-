import { verifyToken } from "../utils/token.js";
import { userDal } from "../dal/users/users.dal.js";
import { workerDal } from "../dal/workers/workers.dal.js";

export const validateToken = async (req, res, next) => {
    try {

        const authHeader = req.headers.authorization;

        if (!authHeader || !/^Bearer\s+\S+$/i.test(authHeader)) {
            throw {
                status: 401,
                message: "Invalid authorization header"
            };
        }

        const token = authHeader.split(/\s+/)[1];

        let decodedPayload;

        try {
            decodedPayload = verifyToken(token);
        } catch (err) {
            throw {
                status: 401,
                message: "Invalid or expired token"
            };
        }

        if (decodedPayload.role === "customer") {

            const user = await userDal.getUserById(
                decodedPayload.userID
            );

            if (!user) {
                throw {
                    status: 401,
                    message: "User no longer exists"
                };
            }

            decodedPayload.userName = user.userName;

        } else if (
            decodedPayload.role === "admin" ||
            decodedPayload.role === "employee"
        ) {

            const worker = await workerDal.getWorkerByID(
                decodedPayload.workerID
            );

            if (!worker) {
                throw {
                    status: 401,
                    message: "Worker no longer exists"
                };
            }

            const currentRole =
                worker.WorkerRole === "Store manager"
                    ? "admin"
                    : worker.WorkerRole === "Employee"
                        ? "employee"
                        : null;

            if (currentRole !== decodedPayload.role) {
                throw {
                    status: 401,
                    message: "Role changed. Please login again"
                };
            }

            decodedPayload.workerName = worker.WorkerName;

        } else {
            throw {
                status: 401,
                message: "Invalid user role"
            };
        }

        req.user = decodedPayload;
        next();

    } catch (err) {

        res.status(err.status || 500).json({
            message: err.status
                ? err.message
                : "Internal server error"
        });
    }
};

export default validateToken;