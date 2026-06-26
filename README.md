# Product API

A RESTful API for Product CRUD operations built with .NET 8, Clean Architecture, JWT Auth, EF Core, and Docker.

## Tech Stack
- **Framework**: .NET 8 / ASP.NET Core Web API
- **Database**: SQL Server + Entity Framework Core
- **Auth**: JWT with Refresh Token strategy
- **Testing**: xUnit, Moq, WebApplicationFactory
- **Docs**: Swagger / OpenAPI
- **Logging**: Serilog
- **Containerization**: Docker + Docker Compose

## Project Structure
```
Solution/
├── src/
│   ├── API/             # Controllers, Middleware, Extensions
│   ├── Application/     # DTOs, Interfaces, Services, Validators, Mapping
│   ├── Domain/          # Entities, Exceptions
│   └── Infrastructure/  # EF Core, Repositories, UnitOfWork, Auth
└── tests/
    ├── API.Tests/        # Integration tests
    └── Application.Tests # Unit tests
```

## Getting Started

### With Docker (Recommended)
```bash
docker-compose up --build
```
API will be available at `http://localhost:8080`  
Swagger UI: `http://localhost:8080/swagger`

### Without Docker
1. Update `appsettings.json` with your SQL Server connection string
2. Run migrations:
```bash
cd src/API
dotnet ef database update --project ../Infrastructure
```
3. Run the API:
```bash
dotnet run
```

## API Endpoints

### Auth
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register new user |
| POST | `/api/auth/login` | Login, get JWT + refresh token |
| POST | `/api/auth/refresh` | Refresh JWT |
| POST | `/api/auth/revoke` | Revoke refresh token |

### Products
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |

### Items (nested under Products)
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products/{productId}/items` | Get all items for product |
| GET | `/api/products/{productId}/items/{itemId}` | Get specific item |
| POST | `/api/products/{productId}/items` | Create item |
| PUT | `/api/products/{productId}/items/{itemId}` | Update item |
| DELETE | `/api/products/{productId}/items/{itemId}` | Delete item |

## Running Tests
```bash
dotnet test
```

## Authentication
All product/item endpoints require a Bearer JWT token.
1. Register → Login → Copy `accessToken`
2. In Swagger, click **Authorize** and enter: `Bearer <your_token>`
