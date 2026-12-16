import { gameDal } from "../../dal/games/games.dal.js";
import { createLogger } from "../../utils/logger.js";

const logger = createLogger('Games')

const validateGameStock = (gameData) => {

    if (gameData.GameStock !== undefined) {
        if (
            !Number.isInteger(gameData.GameStock) ||
            gameData.GameStock < 0
        ) {
            throw {
                status: 400,
                message: "Game stock must be a non-negative integer"
            };
        }
    }
};
const validateGamePrice = (gameData) => {
    console.log(gameData.GamePrice, typeof gameData.GamePrice);
    if (gameData.GamePrice !== undefined) {
        if (
            !Number.isFinite(gameData.GamePrice) ||
            gameData.GamePrice < 0
        ) {
            throw {
                status: 400,
                message: "Game price must be a non-negative number"
            };
        }
    }
};

export const getAllGamesService = async () => {
    const gameList = await gameDal.getAllGames();
    if (!gameList || gameList.length == 0) {
        const msg = "No games found";
        logger.warn(msg);
        throw { status: 404, message: msg };
    }
    const msg = `Found ${gameList.length} games`;
    logger.info(msg);
    return { status: 200, games: gameList };
}

export const getGamesByIDService = async (gameID) => {
    const gameId = await gameDal.getGamesByID(gameID);
    if (!gameId) {
        const msg = `Game ${gameID} not found`
        logger.warn(msg)
        throw { status: 404, message: msg };
    }
    const msg = `Game ${gameID} found`
    logger.info(msg)
    return { status: 200, message: msg, gameId };
}

export const postNewGameService = async (gamesData) => {
    validateGameStock(gamesData)
    validateGamePrice(gamesData)
    const gameData = await gameDal.postNewGame(gamesData);
    if (!gameData) {
        const msg = `Failed to add new game`;
        logger.error(msg)
        throw { status: 400, message: "Failed to add new game" };
    }
    const msg = `Added new game ${gameData.GameID}`
    logger.info(msg)
    return { status: 201, message: msg, gameData };
}

export const updateGameService = async (gameID, gameData) => {
    validateGameStock(gameData)
    validateGamePrice(gameData)
    const gameId = await gameDal.getGamesByID(gameID);
    if (!gameId) {
        const msg = `Game not found`;
        logger.warn(msg)
        throw { status: 404, message: msg };
    }
    const updatedGame = await gameDal.updateGame(gameID, gameData);
    const msg = `Game ${gameID} data has been updated`;
    logger.info(msg);
    return { status: 200, message: msg, updatedGame };
}
export const deleteGameByIDService = async (gameID) => {
    const gameId = await gameDal.getGamesByID(gameID);

    if (!gameId) {
        const msg = `Game ${gameID} not found`;
        logger.warn(msg);
        throw { status: 404, message: msg };
    }

    try {
        await gameDal.deleteGameByID(gameID);
    } catch (error) {
        if (error.name === "SequelizeForeignKeyConstraintError") {
            const msg = "Cannot delete a game associated with existing orders";
            logger.warn(msg);
            throw { status: 409, message: msg };
        }
        throw error;
    }

    const msg = `Game ${gameID} has been deleted`;
    logger.info(msg);
    return { status: 200, message: msg };
}