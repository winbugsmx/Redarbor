# Inventory Management System API

RESTful API for product inventory management system, implementing best programming practices, design patterns, and SOLID principles.

## Table of Contents

- [Description](#description)
- [Architecture and Technologies](#architecture-and-technologies)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Configuration](#configuration)
- [Execution](#execution)
- [API Documentation](#api-documentation)
- [Endpoints](#endpoints)
- [Authentication](#authentication)
- [Unit Testing](#unit-testing)
- [Docker](#docker)
- [Database](#database)
- [Debugging](#debugging)
- [Important Notes](#important-notes)
- [Troubleshooting](#troubleshooting)
- [Support](#support)
- [License](#license)

## Description

RESTful API for managing an inventory system that provides:

- **Category Management**: Full CRUD operations for product categories
- **Product Management**: Full CRUD operations for products with unique SKU
- **Inventory Movements**: Registration of product entries and exits with automatic stock updates
- **Authentication**: JWT-based authentication system (OAuth2)

## Architecture and Technologies

### Architecture

The solution implements a **layered architecture** with separation of concerns:

- **Domain Layer**: Pure domain entities with no external dependencies
- **Application Layer**: Use cases, commands and queries (CQRS)
- **Infrastructure Layer**: Persistence implementations (EF Core + Dapper)
- **WebAPI Layer**: Controllers, DTOs, validations and configuration

### Design Patterns

- **CQRS (Command Query Responsibility Segregation)**: Separation of read and write operations
- **Repository Pattern**: Data access abstraction
- **Dependency Injection**: Inversion of control for decoupling

### Technology Stack

- **.NET 8.0**: Main framework
- **Entity Framework Core 8.0.22**: For **read** operations (ORM)
- **Dapper 2.1.66**: For **write** operations (Micro-ORM)
- **SQL Server 2022**: Relational database
- **JWT Bearer**: OAuth2 authentication
- **FluentValidation**: Request validation
- **Swagger/OpenAPI**: Interactive API documentation
- **xUnit + Moq**: Unit testing framework
- **Docker & Docker Compose**: Containerization

## Project Structure

```
Inventory/
├── Inventory.Domain/              # Domain layer
│   ├── Categories/
│   ├── Products/
│   ├── Inventory/
│   └── Stocks/
│
├── Inventory.Application/         # Application layer (CQRS)
│   ├── Categories/
│   │   ├── Commands/              # Create, Update, Delete
│   │   └── Queries/               # GetById, GetAll
│   ├── Products/
│   │   ├── Commands/
│   │   └── Queries/
│   ├── InventoryMovements/
│   │   ├── Commands/
│   │   └── Queries/
│   └── Common/
│       ├── Abstractions/          # CQRS interfaces
│       └── Services/              # Executors, DateTimeProvider
│
├── Inventory.Infrastructure/      # Infrastructure layer
│   ├── Persistence/
│   │   ├── InventoryDbContext.cs  # EF Core DbContext
│   │   ├── Configurations/        # Fluent API configurations
│   │   └── Migrations/           # EF Core migrations
│   ├── Repositories/
│   │   ├── Read/                  # Repositories with EF Core
│   │   └── Write/                 # Repositories with Dapper
│   └── Services/
│
├── Inventory.WebAPI/              # Presentation layer
│   ├── Controllers/               # API Controllers
│   ├── Dtos/                      # Data Transfer Objects
│   ├── Validators/                # FluentValidation validators
│   └── Auth/                      # JWT Service
│
├── Inventory.UnitTesting/          # Unit tests
│   ├── Handlers/
│   └── Repositories/
│
├── docker-compose.yml              # Container orchestration
├── setup-database.ps1              # Setup script (PowerShell)
└── README.md                       # This file
```

## Prerequisites

### Required Software

- **.NET 8.0 SDK** or higher
- **Docker Desktop** (to run with containers)
- **SQL Server** (optional, if not using Docker)
- **Git** (to clone the repository)
- **Visual Studio 2022** or **Visual Studio Code** (recommended)

### Optional Tools

- **Postman** or **Insomnia** (to test the API)
- **SQL Server Management Studio (SSMS)** (to manage the database)

## Configuration

### 1. Clone the Repository

```bash
git clone <repository-url>
cd Redarbor
```

### 2. Configure Environment Variables

The application uses exclusively environment variables for configuration (Clean Code rule 5). The following variables are required:

#### Required Variables

- `ConnectionStrings__DefaultConnection`: SQL Server connection string
- `JWT__SECRET_KEY`: Secret key for signing JWT tokens (minimum 32 characters)
- `JWT__ISSUER`: JWT token issuer
- `JWT__AUDIENCE`: JWT token audience
- `JWT__EXPIRATION_MINUTES`: Token expiration time in minutes

#### Configuration for Docker (Recommended)

Environment variables are configured in `docker-compose.yml`. You can modify them directly in the file:

```yaml
environment:
  - ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=InventoryDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true
  - JWT__SECRET_KEY=YourSecretKeyOfAtLeast32CharactersForJWT
  - JWT__ISSUER=InventoryAPI
  - JWT__AUDIENCE=InventoryAPI
  - JWT__EXPIRATION_MINUTES=60
```

#### Configuration for Local Execution

On Windows (PowerShell):
```powershell
$env:ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=InventoryDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
$env:JWT__SECRET_KEY="YourSecretKeyOfAtLeast32CharactersForJWT"
$env:JWT__ISSUER="InventoryAPI"
$env:JWT__AUDIENCE="InventoryAPI"
$env:JWT__EXPIRATION_MINUTES="60"
```

On Linux/Mac (Bash):
```bash
export ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=InventoryDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;MultipleActiveResultSets=true"
export JWT__SECRET_KEY="YourSecretKeyOfAtLeast32CharactersForJWT"
export JWT__ISSUER="InventoryAPI"
export JWT__AUDIENCE="InventoryAPI"
export JWT__EXPIRATION_MINUTES="60"
```

**Note:** The `appsettings.json` file is no longer used for critical configuration. The application will throw an exception if required environment variables are not defined.

## Execution

### Option 1: Docker Execution (Recommended)

This is the easiest way to run the complete application:

#### Step 1: Start Services
 
```bash
docker-compose up -d
```

This command:
- Downloads and starts SQL Server in a container
- Builds and starts the API in a container
- Automatically applies database migrations
- Configures the network between containers

#### Step 2: Verify Services are Running

```bash
docker-compose ps
```

You should see both containers (`inventory-sqlserver` and `inventory-api`) in `Up` state.

#### Step 3: Check Logs (Optional)

```bash
# API logs
docker-compose logs -f api

# SQL Server logs
docker-compose logs -f sqlserver
```

#### Step 4: Access the API

- **API Base URL**: `http://localhost:8080`
- **Swagger UI**: `http://localhost:8080/swagger`
- **Health Check**: `http://localhost:8080/health`

#### Stop Services

```bash
docker-compose down
```

To also remove volumes (including the database):

```bash
docker-compose down -v
```

### Option 2: Local Execution (Without Docker)

#### Step 1: Configure Database

Make sure SQL Server is running locally or in a container:

```bash
# If using Docker only for SQL Server
docker-compose up -d sqlserver
```

#### Step 2: Apply Migrations

```bash
cd Inventory.WebAPI
dotnet ef database update --project ..\Inventory.Infrastructure --startup-project .
```

#### Step 3: Run the API

```bash
cd Inventory.WebAPI
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger**: `https://localhost:5001/swagger`

### Option 3: Use Setup Script (Windows PowerShell)

Run the provided script:

```powershell
.\setup-database.ps1
```

This script:
- Cleans previous containers
- Starts all services with Docker Compose
- Waits for the API to be ready
- Shows connection information

## API Documentation

### Swagger UI

Once the API is running, access the interactive documentation:

**With Docker:**
```
http://localhost:8080/swagger
```

**Local execution:**
```
https://localhost:5001/swagger
```

Swagger provides:
- Complete documentation of all endpoints
- Request/response schemas
- Ability to test endpoints directly from the browser
- JWT authentication configuration

## Endpoints

### Authentication

#### `POST /api/auth/login`
Obtains a JWT token for authentication.

**Request:**
```json
{
  "username": "user",
  "password": "password"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-01T12:00:00Z"
}
```

### Categories

All category endpoints require JWT authentication.

- `GET /api/categories` - Get all categories
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create new category
- `PUT /api/categories/{id}` - Update category
- `DELETE /api/categories/{id}` - Delete category

### Products

All product endpoints require JWT authentication.

- `GET /api/products` - Get all products
- `GET /api/products/{id}` - Get product by ID
- `POST /api/products` - Create new product
- `PUT /api/products/{id}` - Update product
- `DELETE /api/products/{id}` - Delete product

### Inventory Movements

All movement endpoints require JWT authentication.

- `POST /api/inventorymovements` - Register inventory movement
- `GET /api/inventorymovements/product/{productId}` - Get movements by product

### Health Check

- `GET /health` - Verify API status

## Authentication

The API uses **JWT (JSON Web Tokens)** for OAuth2 authentication.

### How to Authenticate

1. **Get Token:**
   ```bash
   POST /api/auth/login
   Content-Type: application/json
   
   {
     "username": "user",
     "password": "password"
   }
   ```

2. **Use the Token:**
   Include the token in the `Authorization` header of all requests:
   ```
   Authorization: Bearer <your-jwt-token>
   ```

### In Swagger

1. Execute the `/api/auth/login` endpoint from Swagger
2. Copy the `token` from the response
3. Click the **"Authorize"** button at the top of Swagger
4. Enter: `Bearer <your-token>`
5. Click **"Authorize"** and then **"Close"**
6. Now all protected endpoints will be available

## Unit Testing

### Run Tests

```bash
# From project root
dotnet test

# Run tests for a specific project
dotnet test Inventory.UnitTesting/Inventory.UnitTesting.csproj

# With code coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Test Structure

Unit tests are organized in:

- **Handlers/**: Command/query handler tests
- **Repositories/**: Repository tests

### Testing Technologies

- **xUnit**: Testing framework
- **Moq**: Mocking framework
- **Coverlet**: Code coverage analysis

## Docker

### Container Structure

The `docker-compose.yml` defines two services:

1. **sqlserver**: SQL Server 2022 container
   - Port: `1433`
   - User: `sa`
   - Password: Configured in `docker-compose.yml`

2. **api**: .NET API container
   - HTTP Port: `8080`
   - HTTPS Port: `8081`

### Useful Docker Commands

```bash
# View logs in real time
docker-compose logs -f api

# Restart a specific service
docker-compose restart api

# Rebuild the API image
docker-compose build api

# View container status
docker-compose ps

# Execute commands inside the container
docker exec -it inventory-api bash
```

### Volumes

- `sqlserver_data`: Persists SQL Server data
- Configuration files mounted as read-only volumes

## Database

### Database Schema

The `InventoryDB` database contains the following tables:

- **Categories**: Product categories
- **Products**: Inventory products
- **InventoryMovements**: Entry/exit movements
- **ProductStocks**: Current stock per product (read model)

### Migrations

Entity Framework Core migrations are automatically applied when the API starts.

To create a new migration manually:

```bash
cd Inventory.WebAPI
dotnet ef migrations add MigrationName --project ..\Inventory.Infrastructure --startup-project .
```

To apply migrations manually:

```bash
cd Inventory.WebAPI
dotnet ef database update --project ..\Inventory.Infrastructure --startup-project .
```

## Debugging

### Debug in Visual Studio

1. Open the `Inventory.sln` solution
2. Set `Inventory.WebAPI` as the startup project
3. Make sure SQL Server is running (local or Docker)
4. Press `F5` to start debugging

### Debug with Docker

1. Run `docker-compose up -d sqlserver` to have only the database
2. Configure the connection string in `appsettings.json` to point to `localhost,1433`
3. Run the API locally from Visual Studio
4. Breakpoints will work normally

## Important Notes

### Read/Write Separation

- **Entity Framework Core**: Used exclusively for **read** operations
- **Dapper**: Used exclusively for **write** operations

This separation allows optimizing performance based on the type of operation.

### No Physical Foreign Keys

As specified in the requirements, relationships between tables are **logical** (there are no physical FOREIGN KEY constraints in the database). Integrity validations are performed at the application level.

### Clean Code

The code follows the 8 Clean Code rules:
- 100% English code
- No unnecessary blank lines
- Self-descriptive methods
- Functions with single responsibility
- Configuration variables from environment variables (implemented)
- One class per file
- No commented code
- Pass objects as parameters

## Troubleshooting

### Error: Cannot connect to SQL Server

1. Verify that the SQL Server container is running:
   ```bash
   docker ps | grep sqlserver
   ```

2. Verify the `ConnectionStrings__DefaultConnection` environment variable:
   ```bash
   # In Docker
   docker-compose config | grep ConnectionStrings
   
   # Locally
   echo $ConnectionStrings__DefaultConnection
   ```

3. Check SQL Server logs:
   ```bash
   docker-compose logs sqlserver
   ```

### Error: Migrations are not applied

1. Verify that the `InventoryDB` database exists
2. Verify the `sa` user permissions
3. Check the API logs for specific errors

### Error: Port already in use

If ports 8080, 8081 or 1433 are occupied:

1. Modify the ports in `docker-compose.yml`
2. Or stop the service using the port

## Support

For problems or questions about the project, consult:
- Swagger documentation at `/swagger`
- Application logs
- Source code and comments

## License

This project was developed as a technical test.

---

**Developed following SOLID principles and Clean Code**
