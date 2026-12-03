import { Router } from "express";

import { getAllOrders, getOrderByID,  updateOrder, deleteOrderByID, checkout, getMyOrders } from "../../controller/orders/orders.controller.js";

import { validateRole } from "../../middleware/validateRole.js";

export const router = Router();

router.get('/', validateRole("employee", "admin"), getAllOrders);

router.get('/me', validateRole("customer"), getMyOrders);

router.get('/:orderID', validateRole("employee", "admin"), getOrderByID);

router.post('/checkout', validateRole("customer"), checkout);

router.put('/:orderID', validateRole("admin"), updateOrder);

router.delete('/:orderID', validateRole("admin"), deleteOrderByID);

export default router;