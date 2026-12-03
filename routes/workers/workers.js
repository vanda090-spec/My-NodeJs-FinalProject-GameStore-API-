import { Router } from "express";

import { getAllworkers, getWorkerByID, postNewWorker, updateWorker, deleteWorkerByID, loginWorker } from "../../controller/workers/workers.cotroller.js";

import { validateToken } from "../../middleware/validateToken.js";
import { validateRole } from "../../middleware/validateRole.js";

const router = Router();

router.post('/login', loginWorker);

router.use(validateToken, validateRole("admin"));

router.get('/', getAllworkers);
router.get('/:workerID', getWorkerByID);

router.post('/', postNewWorker);

router.put('/:workerID', updateWorker);

router.delete('/:workerID', deleteWorkerByID);

export default router;