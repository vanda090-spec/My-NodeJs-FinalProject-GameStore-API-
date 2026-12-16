import { orderDal } from "../../dal/orders/orders.dal.js";
import { createLogger } from "../../utils/logger.js";

const logger = createLogger('Orders')



export const getAllOrdersService = async () => {
    const orders = await orderDal.getAllOrder();

    const msg = `Found ${orders.length} orders`;
    logger.info(msg);

    return { status: 200, message: msg, orders }
}

export const getOrderByIDService = async (orderID) => {

    const order = await orderDal.getOrderByID(orderID);

    if (!order) {
        const msg = `Order ${orderID} not found`;
        logger.warn(msg);
        throw { status: 404, message: msg };
    }

    const msg = `Order ${orderID} found`;
    logger.info(msg);

    return { status: 200, message: msg, order };
}

export const postNewOrderService = async (orderData) => {

    const order = await orderDal.postNewOrder(orderData);
    if (!order) {
        const msg = `Failed to create new order`;
        logger.error(msg);
        throw { status: 400, message: msg };
    }
    const msg = `New order : ${order.OrderID} created`;
    logger.info(msg);
    return { status: 201, message: msg, order }
}
export const updateOrderService = async (orderID, orderData) => {


    const fields = Object.keys(orderData);


    if (fields.length !== 1 || fields[0] !== "WorkerID") {
        throw {
            status: 400,
            message: "Only WorkerID can be updated"
        };
    }

    const order = await orderDal.getOrderByID(orderID);
    if (!order) {
        const msg = `Order ${orderID} not found`;
        logger.warn(msg);
        throw { status: 404, message: msg };
    }

    const updatedOrder = await orderDal.updateOrder(orderID, orderData);
    const msg = `Updated order: ${orderID}`;
    logger.info(msg);

    return { status: 200, message: msg, updatedOrder }
}

export const deleteOrderByIDService = async (orderID) => {

    const order = await orderDal.getOrderByID(orderID);
    if (!order) {
        const msg = `Order ${orderID} not found`;
        logger.warn(msg);
        throw { status: 404, message: msg };
    }
    await orderDal.deleteOrderByID(orderID);
    const msg = `Deleted order id ${orderID} successfully`;
    logger.info(msg);
    return { status: 200, message: msg };
}

export const checkoutService = async (userID, items) => {
    if (!Array.isArray(items) || items.length === 0) {
        throw { status: 400, message: "Cart is empty or invalid" };
    }

    const orders = items.map((item) => {
        if (
            !Number.isInteger(item?.GameID) ||
            item.GameID <= 0 ||
            !Number.isInteger(item.OrderCount) ||
            item.OrderCount <= 0
        ) {
            throw { status: 400, message: "Invalid order data" };
        }

        return {
            userID: userID,
            GameID: item.GameID,
            OrderCount: item.OrderCount,
            WorkerID: null
        };
    });

    let createdOrders;

    try {
        createdOrders = await orderDal.checkout(orders);
    } catch (err) {
        if (err.name === "SequelizeForeignKeyConstraintError") {
            throw {
                status: 400,
                message: "Invalid game or user reference"
            };
        }

        throw err;
    }
    const msg = "Checkout completed successfully";
    logger.info(msg);

    return {
        status: 201,
        message: msg,
        orders: createdOrders
    };
};
export const getOrdersByUserIDService = async (userID) => {
    const orders = await orderDal.getOrdersByUserID(userID);

    const msg = `Found ${orders.length} orders`;
    logger.info(msg);

    return {
        status: 200,
        message: msg,
        orders
    };
};