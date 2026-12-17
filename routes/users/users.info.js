import { Router } from "express";

import {getAllUsers,getUserById,deleteUserByID,getMe,updateMe} from "../../controller/users/users.info.controller.js";

import { validateRole } from "../../middleware/validateRole.js";

const router = Router();

router.get('/', validateRole("admin"), getAllUsers);

router.get('/me', validateRole("customer"), getMe);

router.put('/me', validateRole("customer"), updateMe);

router.patch('/me', validateRole("customer"), updateMe);

router.get('/:userID', validateRole("admin"), getUserById);

router.delete('/:userID', validateRole("admin"), deleteUserByID);

export default router;