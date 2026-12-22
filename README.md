# 🎮 GameStore API

A RESTful backend API for a video game store management system, developed using Node.js, Express.js, Sequelize, and Microsoft SQL Server.

The API serves as the backend infrastructure for the GameStore React Full-Stack project.

## Project Features

- Customer registration and authentication
- Separate employee and administrator authentication
- JWT-based authentication
- Role-Based Access Control (RBAC)
- Password hashing using bcrypt
- Game catalog management
- Worker management
- Transactional checkout
- Personal customer profiles
- Customer order history
- Administrative order management
- Request validation and error handling
- Winston logging
- External MMOBomb API integration

## Technologies

| Technology | Purpose |
|---|---|
| Node.js | Backend runtime |
| Express.js | REST API framework |
| Microsoft SQL Server | Relational database |
| Sequelize | ORM |
| JWT | Authentication |
| bcrypt | Password hashing |
| Axios | External API requests |
| Winston | Application logging |
| dotenv | Environment configuration |
| CORS | Cross-origin requests |
| C# | Database initialization and administration |

## Project Architecture

The project follows a layered architecture with separation of responsibilities.

```text
Client Application
        |
      Routes
        |
    Middleware
        |
    Controllers
        |
     Services
        |
       DAL
        |
 Sequelize Models
        |
 SQL Server Database
```

### Architecture Responsibilities

- **Routes:** Define API endpoints and HTTP methods.
- **Middleware:** Handles authentication and authorization.
- **Controllers:** Processes HTTP requests and responses.
- **Services:** Implements business logic and validation.
- **DAL:** Handles database operations.
- **Models:** Defines database entities and relationships.
- **Utils:** Provides reusable validation, authentication, and logging utilities.

## Project Structure

```text
GameStore-API/
├── config/
├── controller/
├── dal/
├── databaseCreation/
├── logs/
├── middleware/
├── models/
├── routes/
├── services/
├── utils/
├── myApp.js
├── server.js
├── package.json
├── .gitignore
├── LICENSE
└── README.md
```

## Authentication and Authorization

The system supports three authenticated roles:

- **Customer:** Registered store customer.
- **Employee:** Store worker with access to order management.
- **Admin:** Store manager with administrative permissions.

Unauthenticated visitors can browse the public game catalog.

### Role Permissions

| Feature | Guest | Customer | Employee | Admin |
|---|---|---|---|---|
| Browse Games | Yes | Yes | Yes | Yes |
| View Game Details | Yes | Yes | Yes | Yes |
| Personal Profile | No | Yes | No | No |
| Checkout | No | Yes | No | No |
| Personal Orders | No | Yes | No | No |
| View All Orders | No | No | Yes | Yes |
| Manage Games | No | No | No | Yes |
| Manage Workers | No | No | No | Yes |
| Manage Users | No | No | No | Yes |

Protected endpoints require a valid JWT in the Authorization header:

```http
Authorization: Bearer YOUR_JWT_TOKEN
```

Authorization is enforced on the server using authentication and role validation middleware.

### Worker Role Mapping

Worker roles stored in the database are mapped to JWT authorization roles.

| Database Role | JWT Role |
|---|---|
| Employee | employee |
| Store manager | admin |

Customer authentication generates a JWT with the `customer` role.

## Database Relationships

The database contains four main entities:

- Users
- Workers
- Games
- Orders

### Sequelize Associations

```text
User   1 ───── N Orders
Game   1 ───── N Orders
Worker 1 ───── N Orders
```

Each order belongs to a customer and a game. The associated worker is optional.

Database foreign key constraints maintain referential integrity between the entities.

## API Endpoints

Base URL:

```text
http://localhost:2001/main
```

### Customer Authentication

| Method | Endpoint | Access |
|---|---|---|
| POST | /users/auth/register | Public |
| POST | /users/auth/login | Public |
| PATCH | /users/auth/password | Customer |

### Users

| PUT | /users/info/me | Customer |
| PATCH | /users/info/me | Customer |
| Method | Endpoint | Access |
|---|---|---|
| GET | /users/info/me | Customer |
| GET | /users/info | Admin |
| GET | /users/info/:userID | Admin |
| DELETE | /users/info/:userID | Admin |

### Workers

| Method | Endpoint | Access |
|---|---|---|
| POST | /workers/login | Public |
| GET | /workers | Admin |
| GET | /workers/:workerID | Admin |
| POST | /workers | Admin |
| PUT | /workers/:workerID | Admin |
| DELETE | /workers/:workerID | Admin |

### Games

| Method | Endpoint | Access |
|---|---|---|
| GET | /games | Public |
| GET | /games/:gameID | Public |
| POST | /games | Admin |
| PUT | /games/:gameID | Admin |
| DELETE | /games/:gameID | Admin |

### Orders

| Method | Endpoint | Access |
|---|---|---|
| GET | /orders | Employee, Admin |
| GET | /orders/me | Customer |
| GET | /orders/:orderID | Employee, Admin |
| POST | /orders/checkout | Customer |
| PUT | /orders/:orderID | Admin |
| DELETE | /orders/:orderID | Admin |

## API Request Examples

All credentials and account details in the following examples are illustrative.

### Register Customer

```http
POST /main/users/auth/register
```

```json
{
    "userName": "David",
    "userPassword": "ExamplePassword123",
    "userEmail": "david@example.com",
    "userPhone": "0501234567",
    "userCountry": "Israel"
}
```

### Customer Login

```http
POST /main/users/auth/login
```

```json
{
    "userName": "David",
    "userPassword": "ExamplePassword123"
}
```

Successful authentication returns a JWT containing the customer identity and authorization role.

### Staff Login

```http
POST /main/workers/login
```

```json
{
    "WorkerEmail": "worker@example.com",
    "WorkerPassword": "ExamplePassword123"
}
```

The server determines the authorization role based on the worker's role stored in the database.

### Add Worker

```http
POST /main/workers
```

```json
{
    "WorkerName": "David",
    "WorkerEmail": "worker@example.com",
    "WorkerPassword": "ExamplePassword123",
    "WorkerSalary": 7500,
    "WorkerRole": "Employee"
}
```

Requires administrator authorization.

Worker passwords are hashed before being stored in the database.

Supported worker roles:

- Employee
- Store manager

### Add Game

```http
POST /main/games
```

```json
{
    "GameName": "Example Game",
    "GamePrice": 99.99,
    "GameCategory": "Action",
    "GameStock": 20
}
```

Requires administrator authorization.

### Checkout

```http
POST /main/orders/checkout
```

```json
{
    "items": [
        {
            "GameID": 1,
            "OrderCount": 2
        },
        {
            "GameID": 3,
            "OrderCount": 1
        }
    ]
}
```

Requires customer authorization.

The checkout process:

1. Identifies the customer from the authenticated JWT.
2. Validates the submitted items.
3. Checks game availability and stock.
4. Updates inventory and creates orders within a database transaction.
5. Rolls back all changes if any operation fails.
6. Returns the result to the client.

The customer ID is obtained from the authenticated request rather than the request body.

Checkout creates database orders and does not process real payments.

### Personal Profile

```http
GET /main/users/info/me
```

Returns the authenticated customer's profile without exposing the password.

### Personal Order History

```http
GET /main/orders/me
```

Returns the authenticated customer's orders, including associated game information.

## External API Integration

The project includes integration with the MMOBomb API.

| Method | Endpoint |
|---|---|
| GET | /games/gamesInfo/live |
| GET | /games/gamesInfo/category |
| GET | /games/gamesInfo/news |

## Installation and Setup

### Prerequisites

- Node.js
- npm
- Microsoft SQL Server Express
- SQL Server Management Studio (SSMS)
- .NET environment for the C# database setup utility

### 1. Clone the Repository

```bash
git clone https://github.com/vanda090-spec/My-NodeJs-FinalProject-GameStore-API-.git

cd My-NodeJs-FinalProject-GameStore-API-
```

### 2. Install Dependencies

```bash
npm install
```

### 3. Configure SQL Server

1. Open SQL Server Configuration Manager.
2. Ensure SQL Server (SQLEXPRESS) is running.
3. Enable TCP/IP under SQL Server Network Configuration.
4. Restart the SQL Server service.
5. Enable SQL Server and Windows Authentication mode.
6. Configure a SQL login with access to the application database.

### 4. Initialize the Database

The repository includes a C# database creation and administration utility located in the `databaseCreation` directory.

The utility supports:

- Database creation and deletion.
- Table creation and deletion.
- Foreign key relationships.
- Sample game data insertion.
- Database administration operations.
- Initial administrator account creation.
- Administrator account recovery.
- Viewing database records.
- Updating and deleting database records.

The application database is named:

```text
ChenGameStore
```

Install the required bcrypt dependency in the C# project if necessary:

```bash
dotnet add package BCrypt.Net-Next
```

Run the C# utility and execute the database creation, table creation, and sample data insertion operations.

### 5. Create the Initial Administrator — Ella

The C# database utility includes a `CreateAdmin` operation that creates the initial administrator account required to manage the application.

Select option **9 — CreateAdmin** from the C# utility menu.

The initial administrator is created with the following details:

| Field | Value |
|---|---|
| WorkerName | Ella |
| WorkerRole | Store manager |
| WorkerSalary | 18000 |
| WorkerEmail | Entered during account creation |
| WorkerPassword | Entered during account creation |
| JWT Authorization Role | admin |

The administrator's email and password are provided interactively during account creation.

The password is hashed using BCrypt.Net before being inserted into the SQL Server database.

After creating Ella, the administrator can authenticate using the staff login endpoint:

```http
POST /main/workers/login
```

```json
{
    "WorkerEmail": "YOUR_ADMIN_EMAIL",
    "WorkerPassword": "YOUR_ADMIN_PASSWORD"
}
```

The administrator can then:

- Create additional employee accounts.
- Create additional administrator accounts.
- View and manage workers.
- Manage the game catalog.
- View and manage customer orders.
- Access administrative user endpoints.

**Administrator Recovery**

If the last administrator account is deleted, the C# utility can be used to recreate the initial administrator account.

This provides a manual administrator recovery mechanism without requiring an existing authenticated administrator.

Real administrator credentials are intentionally excluded from this repository and documentation.

### 6. Configure Environment Variables

Create a `.env` file in the backend project root.

Example configuration:

```env
DB_SERVER=localhost
DB_INSTANCE=SQLEXPRESS
DB_NAME=ChenGameStore
DB_USER=YOUR_SQL_USER
DB_PASS=YOUR_SQL_PASSWORD
JWT_SECRET=YOUR_SECURE_JWT_SECRET
PORT=2001
```

Ensure the environment variable names match the project's database and server configuration files.

Never commit real database credentials, JWT secrets, administrator passwords, or environment files to a public repository.

### 7. Start the Server

```bash
npm start
```

The API will be available at:

```text
http://localhost:2001
```

To verify that the server and database connection are working, send a GET request to:

```http
GET http://localhost:2001/main/games
```

## Security

The application implements the following security mechanisms:

- JWT authentication.
- Server-side role authorization.
- bcrypt password hashing.
- Protected administrative endpoints.
- Input validation.
- Password exclusion from user and worker API responses.
- Customer-specific profile and order access.
- Transactional order creation.
- Database foreign key constraints.
- Restricted worker update fields.
- Environment-based configuration.

Authentication and authorization are enforced independently of the frontend interface.

Hiding administrative components in React does not replace server-side authorization.

## Error Handling

The API uses HTTP status codes and error messages to communicate request results.

| Status | Description |
|---|---|
| 200 | Successful request |
| 201 | Resource created |
| 400 | Invalid request data |
| 401 | Missing or invalid authentication |
| 403 | Insufficient permissions |
| 404 | Resource not found |
| 409 | Resource conflict |
| 500 | Internal server error |

Examples of handled errors include:

- Invalid login credentials.
- Duplicate email addresses.
- Invalid registration fields.
- Invalid worker roles.
- Invalid salaries.
- Invalid checkout quantities.
- Missing authentication tokens.
- Unauthorized administrative access.
- Missing database resources.
- Attempting to delete games associated with existing orders.

## Logging

The application uses Winston for server-side logging.

Logging is used to monitor:

- Successful operations.
- Application warnings.
- Database operations.
- Authentication events.
- Application errors.

## Testing

The API is tested manually using Postman and the React client.

Testing covers:

- Customer registration and login.
- Employee and administrator login.
- Role-based access restrictions.
- Game CRUD operations.
- Worker management.
- Customer profiles.
- Transactional checkout.
- Customer order history.
- Duplicate email validation.
- Invalid requests.
- Authentication failures.
- Database relationship constraints.
- Unauthorized access attempts.

## Frontend Integration

The API is connected to a React frontend developed as a separate Full-Stack project.

### Frontend Technologies

- React
- Vite
- React Router
- Axios
- Context API
- Custom Hooks
- Tailwind CSS
- Material UI

### Frontend Features

- Public game catalog.
- Game details.
- Search, filtering, and pagination.
- Customer registration and login.
- Separate staff login.
- Customer profile.
- Shopping cart.
- Checkout.
- Personal order history.
- Administrative game management.
- Administrative worker management.
- Employee and administrator order management.
- Role-based navigation.
- Protected routes.
- Loading and error handling.
- Customer profile editing.
- Customer password management.
- Inventory management.
- Registered customers overview.
- Administrative dashboard with sales statistics and charts.
- 
### Frontend Repository

[GameStore React Client](https://github.com/vanda090-spec/My-React-FinalProject-GameStore)

## Current Limitations

This project was developed for educational purposes.

- Checkout creates database orders without processing real payments.
- Password recovery is not currently exposed through the API.
- Existing JWT tokens remain valid until expiration.
- Deleting the last administrator may require administrator recovery using the C# database utility.
- The C# administration utility is intended for local database setup and maintenance.

## Author

**Chen Vanda**

Full-Stack Development Student

## License

This project is licensed under the MIT License.
