import { Order } from "../../models/orders/orders.model.js";
import { User } from "../../models/users/users.models.js";
import { Games } from "../../models/games/games.model.js";
import { Worker } from "../../models/workers/workers.model.js";
import { sequelize } from "../../dal/database/db.js";
import { Op } from "sequelize";

export const orderDal = {
    getAllOrder: () => Order.findAll({
        include: [
            {
                model: User,
                attributes: { exclude: ["userPassword"] }
            }, Games,
            {
                model: Worker,
                attributes: ["WorkerID", "WorkerName"]
            },
        ]
    }),
    getOrdersByUserID: (userID) => Order.findAll({
        where: { userID: userID },
        include: [Games],
        order: [["OrderDate", "DESC"]]
    }),
    getOrderByID: (orderID) => Order.findByPk(orderID, {
        include: [
            {
                model: User,
                attributes: { exclude: ["userPassword"] }
            }, Games,
            {
                model: Worker,
                attributes: ["WorkerID", "WorkerName"]
            },
        ]
    }),

    postNewOrder: (orderData) => Order.create(orderData),

  checkout: (orders) => {
    return sequelize.transaction(async (transaction) => {

        for (const order of orders) {

            const game = await Games.findByPk(order.GameID, {
                transaction
            });

            if (!game) {
                throw {
                    status: 404,
                    message: "Game not found"
                };
            }
            if (game.GameStock < order.OrderCount) {
                throw {
                    status: 409,
                    message: `Not enough stock for ${game.GameName}`
                };
            }

            const [affectedRows] = await Games.update(
                {
                    GameStock: sequelize.literal(
                        `GameStock - ${order.OrderCount}`
                    )
                },
                {
                    where: {
                        GameID: order.GameID,
                        GameStock: {
                            [Op.gte]: order.OrderCount
                        }
                    },
                    transaction
                }
            );

            if (affectedRows === 0) {
                throw {
                    status: 409,
                    message: `Not enough stock for ${game.GameName}`
                };
            }
        }

        return Order.bulkCreate(orders, {
            transaction,
            validate: true
        });
    });
},
    updateOrder: async (orderID, orderData) => {
        await Order.update(orderData, {
            where:
            {
                OrderID: orderID
            }
        });
        return Order.findByPk(orderID, {
            include: [
                {
                    model: User,
                    attributes: { exclude: ["userPassword"] }
                }, Games,
                {
                    model: Worker,
                    attributes: ["WorkerID", "WorkerName"]
                }
            ]
        });
    },

    deleteOrderByID: (orderID) => {
        return Order.destroy({
            where:
            {
                OrderID: orderID
            }
        });
    }
};