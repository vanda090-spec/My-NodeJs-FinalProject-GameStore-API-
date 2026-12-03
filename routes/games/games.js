import { Router } from 'express';
import { getAllGames, getGamesByID, postNewGame, updateGame, deleteGameByID } from "../../controller/games/games.controller.js";
import { getLiveGames, gamesByCategory, latestNews } from "../../controller/games/games.controller.js"
import validateToken from '../../middleware/validateToken.js';
import { validateRole } from "../../middleware/validateRole.js";

export const router = Router();

router.get('/', getAllGames);
router.get('/gamesInfo/live', getLiveGames);
router.get('/gamesInfo/category', gamesByCategory);
router.get('/gamesInfo/news', latestNews);
router.get('/:gameID', getGamesByID);

router.post('/', validateToken, validateRole("admin"), postNewGame);

router.put('/:gameID', validateToken, validateRole("admin"), updateGame);

router.delete('/:gameID', validateToken,validateRole("admin"), deleteGameByID);


export default router;