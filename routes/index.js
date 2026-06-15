import { Router } from "express";
import usersInfoRoutes from "./users/users.info.js";
import usersAuthRoutes from "./users/users.auth.js";
import workersRoutes from ".././routes/workers/workers.js";
import gamesRoutes from "../routes/games/games.js";
import ordersRoutes from "../routes/orders/orders.js";
import {validateToken} from "../middleware/validateToken.js";

export const router=Router();


router.use('/users/info',validateToken,usersInfoRoutes);
router.use('/users/auth',usersAuthRoutes);
router.use('/workers',validateToken,workersRoutes);
router.use('/games',validateToken,gamesRoutes);
router.use('/orders',validateToken,ordersRoutes);





export default router;