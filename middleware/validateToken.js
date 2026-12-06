import { verifyToken } from "../utils/token.js";

export const validateToken = (req, res, next) => {
    try {

        const authHeader = req.headers.authorization;

        if (!authHeader || !/^Bearer\s+\S+$/i.test(authHeader)) {
            throw {
                status: 401,
                message: "Invalid authorization header"
            };
        }

        const token = authHeader.split(/\s+/)[1];

        const decodedPayload = verifyToken(token);
        req.user = decodedPayload;
        next();

    } catch (err) {
        res.status(err.status || 401).json({
            message: err.message
        });
    }
}

export default validateToken;