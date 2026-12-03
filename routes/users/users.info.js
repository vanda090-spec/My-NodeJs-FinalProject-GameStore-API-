import { Router } from "express";

import { getAllUsers, getUserById, deleteUserByID, getMe } from "../../controller/users/users.info.controller.js";

import { validateRole } from "../../middleware/validateRole.js";

const router = Router();

router.get('/', validateRole("admin"), getAllUsers);

router.get('/me', validateRole("customer"), getMe);

router.get('/:userID', validateRole("admin"), getUserById);

router.delete('/:userID', validateRole("admin"), deleteUserByID);

export default router;