export const validateWorker = (workerData) => {

    const { WorkerName, WorkerEmail, WorkerPassword, WorkerRole, WorkerSalary} = workerData;

    if (typeof WorkerName !== "string" ||
        !WorkerName.trim() ||
        WorkerName.length > 100) {
        throw { status: 400, message: "Invalid worker name" };
    }

    if (typeof WorkerEmail !== "string" ||
        WorkerEmail.length > 100 ||
        !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(WorkerEmail)) {
        throw { status: 400, message: "Invalid email" };
    }

    if (typeof WorkerPassword !== "string" ||
        WorkerPassword.length < 6 ||
        Buffer.byteLength(WorkerPassword, "utf8") > 72) {
        throw { status: 400, message: "Invalid password" };
    }

    if (!["Store manager", "Employee"].includes(WorkerRole)) {
        throw { status: 400, message: "Invalid worker role" };
    }

    if (!Number.isFinite(WorkerSalary) || WorkerSalary < 0) {
        throw { status: 400, message: "Invalid salary" };
    }
};