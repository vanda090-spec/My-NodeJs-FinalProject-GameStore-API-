import { Router } from "express";
import { getAllOrders, getOrderByID, postNewOrder, updateOrder, deleteOrderByID, checkout, getMyOrders } from "../../controller/orders/orders.controller.js";


export const router = Router();

router.get('/', getAllOrders);
router.get('/me', getMyOrders);
router.get('/:orderID', getOrderByID);

router.post('/', postNewOrder);
router.post('/checkout', checkout);

router.put('/:orderID', updateOrder);

router.delete('/:orderID', deleteOrderByID);



export default router;
