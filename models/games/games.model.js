import { DataTypes } from 'sequelize';
import { sequelize } from '../../dal/database/db.js';

export const Games = sequelize.define('Games', {
    GameID: {
        type: DataTypes.INTEGER,
        primaryKey: true,
        autoIncrement: true
    },
    GameName: {
        type: DataTypes.STRING,
        allowNull: true
    },
    GamePrice: {
        type: DataTypes.FLOAT,
        allowNull: true,
        validate: {
            min: 0
        }
    },
    GameCategory: {
        type: DataTypes.STRING,
        allowNull: true
    },
    GameDateAdded: {
        type: DataTypes.DATE
    },
    GameStock: {
        type: DataTypes.INTEGER,
        allowNull: false,
        defaultValue: 0,
        validate: {
            isInt: true,
            min: 0
        }
    }
},
    {
        tableName: "Games",
        timestamps: false
    });