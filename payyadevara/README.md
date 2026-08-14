# Week 3 - Pranathi Ayyadevara Project

## Online Shopping Application

A complete ASP.NET Core Web API project for an online shopping application with authentication, cart management, and order processing.

## Features

- **User Authentication**: JWT-based authentication system
- **Product Management**: Browse and manage products
- **Shopping Cart**: Add, update, and remove items from cart
- **Order Processing**: Checkout and order management
- **Category Management**: Organize products by categories

## Technologies Used

- .NET 10.0
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- AutoMapper
- xUnit (Testing)
- Moq (Mocking)
- Swagger/OpenAPI

## Project Structure

```
payyadevara/
├── Controllers/          # API Controllers
├── Services/            # Business Logic
├── Repositories/        # Data Access Layer
├── Models/              # Domain Models
├── DTO/                 # Data Transfer Objects
├── Data/                # Database Context
├── Middleware/          # Custom Middleware
├── Migrations/          # EF Core Migrations
├── Extensions/          # Extension Methods
└── payyadevara_Test/    # Unit Tests
```

## Getting Started

### Prerequisites

- .NET 10.0 SDK
- SQL Server
- Visual Studio 2022 or VS Code

### Installation

1. Clone the repository:
```bash
git clone https://github.com/Deloitte-UK-Innersource/week3-pranathi_ayyadevara.git
cd week3-pranathi_ayyadevara
```

2. Update the connection string in `appsettings.json`:
```json
"ConnectionStrings": {
  "DBcon": "your-connection-string-here"
}
```

3. Update the JWT configuration in `appsettings.json`:
```json
"Jwt": {
  "Key": "your-secure-key-at-least-32-characters-long",
  "Issuer": "payyadevara",
  "Audience": "payyadevara-users",
  "ExpiryMinutes": 60
}
```

4. Run database migrations:
```bash
dotnet ef database update
```

5. Run the application:
```bash
dotnet run
```

6. Navigate to `https://localhost:PORT/swagger` to view the API documentation.

## Running Tests

```bash
dotnet test
```

## API Endpoints

### Authentication
- `POST /api/Authentication/Register` - Register a new user
- `POST /api/Authentication/Login` - Login user

### Products
- `GET /api/Product` - Get all products
- `GET /api/Product/{id}` - Get product by ID
- `POST /api/Product` - Create product
- `PUT /api/Product/{id}` - Update product
- `DELETE /api/Product/{id}` - Delete product

### Cart
- `GET /api/Cart/ViewCart` - View cart
- `POST /api/Cart/AddToCart` - Add item to cart
- `PUT /api/Cart/UpdateCart/{id}` - Update cart item
- `DELETE /api/Cart/DeleteFromCart/{id}` - Remove item from cart
- `DELETE /api/Cart/EmptyCart` - Empty cart

### Orders
- `GET /api/Order` - Get user orders
- `POST /api/Order/Checkout` - Checkout and create order

## Recent Fixes

1. ✅ Fixed JWT Key length issue (minimum 256 bits required for HS256)
2. ✅ Added error logging to `ValidateStock` method in `CartItemsService`
3. ✅ Fixed duplicate assembly attribute errors by excluding test project from main project build
4. ✅ Added proper dependency injection for `ILogger<CartItemsService>`

## License

This project is part of the Deloitte UK training program.

## Author

Pranathi Ayyadevara
