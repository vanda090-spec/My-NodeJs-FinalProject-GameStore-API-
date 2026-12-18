import { workerDal } from "../../dal/workers/workers.dal.js";
import { createLogger } from "../../utils/logger.js";
import { comparePassword } from "../../utils/comparePassword.js";
import { createToken } from "../../utils/token.js";
import { hashPassword } from "../../utils/hashPassword.js";
import { validateWorker } from "../../utils/validateWorker.js";

const logger = createLogger('Workers')

export const getAllWorkersService = async () => {
    const workers = await workerDal.getAllworkers();

    if (!workers || workers.length === 0) {
        const msg = "No workers found";
        logger.error(msg);
        throw { status: 404, message: msg }
    }
    const msg = `Found ${workers.length} workers`;
    logger.info(msg);
    const cleanWorkers = workers.map((worker) => {
        const { WorkerPassword, ...cleanWorker } = worker.toJSON();
        return cleanWorker;
    });
    return { status: 200, workers: cleanWorkers };
}
export const getWorkerByIdService = async (workerID) => {

    const worker = await workerDal.getWorkerByID(workerID)
    if (!worker) {
        const msg = `Worker ${workerID} not found`
        logger.error(msg)
        throw { status: 404, message: msg }
    }
    const msg = `Worker ${workerID} found`
    logger.info(msg)
    const { WorkerPassword, ...cleanWorker } = worker.toJSON();
    return { status: 200, worker: cleanWorker };
}
export const postNewWorkerService = async (workerData) => {

    validateWorker(workerData);

    const existingWorker = await workerDal.getWorkerByEmail(
        workerData.WorkerEmail
    );

    if (existingWorker) {
        throw { status: 409, message: "Email already exists" };
    }

    workerData.WorkerPassword = await hashPassword(
        workerData.WorkerPassword
    );

    const newWorker = await workerDal.postNewWorker(workerData);

    if (!newWorker) {
        const msg = "Failed to add new worker";
        logger.error(msg);
        throw { status: 400, message: msg };
    }

    const { WorkerPassword, ...cleanWorker } = newWorker.toJSON();

    const msg = `Added new worker ${newWorker.WorkerID}`;
    logger.info(msg);

    return { status: 201, message: msg, worker: cleanWorker };
};

export const updateWorkerService = async (workerID, workerData) => {

    const worker = await workerDal.getWorkerByID(workerID);

    if (!worker) {
        throw { status: 404, message: "Worker not found" };
    }

    const allowedFields = ["WorkerName", "WorkerSalary", "WorkerRole"];

    if (Object.keys(workerData).some(
        (field) => !allowedFields.includes(field)
    )) {
        throw { status: 400, message: "Invalid update fields" };
    }

    if (Object.hasOwn(workerData, "WorkerName")) {
        if (typeof workerData.WorkerName !== "string" ||
            !workerData.WorkerName.trim() ||
            workerData.WorkerName.length > 100) {
            throw { status: 400, message: "Invalid worker name" };
        }
    }

    if (Object.hasOwn(workerData, "WorkerSalary")) {
        if (!Number.isFinite(workerData.WorkerSalary) ||
            workerData.WorkerSalary < 0) {
            throw { status: 400, message: "Invalid salary" };
        }
    }

    if (Object.hasOwn(workerData, "WorkerRole")) {
        if (!["Store manager", "Employee"].includes(workerData.WorkerRole)) {
            throw { status: 400, message: "Invalid worker role" };
        }
    }

    const updatedWorkerData = await workerDal.updateWorker(
        workerID,
        workerData
    );

    const { WorkerPassword, ...cleanWorker } = updatedWorkerData.toJSON();

    const msg = `Worker ${workerID} data has been updated`;
    logger.info(msg);

    return { status: 200, message: msg, worker: cleanWorker };
};

export const deleteWorkerByIdService = async (workerID) => {

    const worker = await workerDal.getWorkerByID(workerID);

    if (!worker) {
        const msg = `Worker ${workerID} not found`;
        logger.error(msg)
        throw { status: 404, message: msg }
    }
    try {
        await workerDal.deleteWorkerByID(workerID);
    } catch (err) {

        if (err.name === "SequelizeForeignKeyConstraintError") {
            throw {
                status: 409,
                message: "Cannot delete a worker associated with existing orders"
            };
        }

        throw err;
    }
    const msg = `Worker ${workerID} has been deleted`;
    logger.info(msg);
    return { status: 200, message: msg }
}

export const loginWorkerService = async (workerEmail, workerPassword) => {

    if (!workerEmail || !workerPassword) {
        throw { status: 400, message: "Email and password are required" };
    }

    const worker = await workerDal.getWorkerByEmail(workerEmail);

    if (!worker || !worker.WorkerPassword) {
        throw { status: 401, message: "Invalid email or password" };
    }

    const isValid = await comparePassword(
        workerPassword,
        worker.WorkerPassword
    );

    if (!isValid) {
        throw { status: 401, message: "Invalid email or password" };
    }

    let role;

    if (worker.WorkerRole === "Store manager") {
        role = "admin";
    } else if (worker.WorkerRole === "Employee") {
        role = "employee";
    } else {
        throw { status: 403, message: "Invalid worker role" };
    }

    const token = createToken(
        {
            workerID: worker.WorkerID,
            workerName: worker.WorkerName,
            role: role
        },
        {
            expiresIn: "1h"
        }
    );

    const message = `Worker ${worker.WorkerName} logged in`;

    logger.info(message);

    return { status: 200, message, token };
};