import { DataTypes } from 'sequelize';
import { sequelize } from "../../dal/database/db.js";


export const Worker = sequelize.define('Worker', {
    WorkerID: {
        type: DataTypes.INTEGER,
        primaryKey: true,
        autoIncrement: true
    },
    WorkerName: {
        type: DataTypes.STRING,
        allowNull: false,

    },
    WorkerRole: {
        type: DataTypes.STRING,
        allowNull: true,
    },
    WorkerSalary: {
        type: DataTypes.FLOAT,
        allowNull: true
    },
    WorkerEmail: {
        type: DataTypes.STRING(100),
        allowNull: true,
        validate: {
            isEmail: true
        }
    },
    WorkerPassword: {
        type: DataTypes.STRING(100),
        allowNull: true
    }
},
    {
        tableName: "Workers",
        timestamps: false
    }
);
