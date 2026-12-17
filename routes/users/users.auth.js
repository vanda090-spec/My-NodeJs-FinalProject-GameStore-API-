import { Router } from "express";

import { logUser,regUser,changePassword} from "../../controller/users/users.auth.controller.js";
import { validateToken } from "../../middleware/validateToken.js";
import { validateRole } from "../../middleware/validateRole.js";

const router = Router();

router.post("/login", logUser);
router.post("/register", regUser);

router.patch(
    "/password",
    validateToken,
    validateRole("customer"),
    changePassword
);

export default router;