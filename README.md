# Talabat.Solution - E-Commerce API

A comprehensive E-Commerce RESTful API built using **.NET 6**, following Onion Architecture and clean coding principles. This project provides a robust backend for a shopping application, including product catalog management, basket handling, order processing, and user authentication.

## 🚀 Key Features

- **Product Catalog**: Browsing products with pagination, sorting, and filtering by brand or category.
- **Basket Management**: High-performance shopping basket implementation using **Redis**.
- **User Authentication**: Secure Identity management with **JWT (JSON Web Tokens)**.
- **Order Processing**: Complete checkout flow, from basket to order fulfillment.
- **Generic Repository & Unit of Work**: Clean and maintainable data access layer.
- **Specification Pattern**: Dynamic query building for advanced filtering and searching.
- **Error Handling**: Centralized global exception handling middleware.
- **AutoMapper**: Seamless mapping between entities and DTOs.
- **Swagger Documentation**: Interactive API documentation for easy testing.

## 🛠️ Technology Stack

- **Framework**: .NET 6.0 (Web API)
- **Database**: SQL Server
- **ORM**: Entity Framework Core
- **Caching**: Redis
- **Security**: ASP.NET Core Identity & JWT
- **Design Patterns**: 
  - Repository Pattern
  - Unit of Work
  - Specification Pattern
- **Tools**: AutoMapper, Swashbuckle (Swagger)

## 📁 Project Structure

The project follows an N-layered architecture:
- **Talabat.API**: The entry point, containing Controllers, DTOs, Middlewares, and API Extensions.
- **Talabat.Core**: The heart of the application, containing Entities, Interfaces, and Specifications.
- **Talabat.Repository**: Implementation of the data access layer, including DB Context, Migrations, and Repositories.
- **Talabat.Service**: Application business logic and services implementation.

## 🏁 Getting Started

### Prerequisites
- [.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [Redis](https://redis.io/download) (or Docker)

### Installation & Setup

1. **Clone the repository**:
   ```bash
   git clone <your-repository-url>
   cd Talabat.Solution
   ```

2. **Configure Database**:
   Update the connection strings in `Talabat.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=Talabat;User Id=sa;Password=YOUR_PASSWORD;",
     "AppIdentityConnection": "Server=YOUR_SERVER;Database=Talabat.Identity;User Id=sa;Password=YOUR_PASSWORD;",
     "Redis": "localhost"
   }
   ```

3. **Apply Migrations and Seed Data**:
   The application is configured to automatically apply migrations and seed data on startup. Just run the project.

4. **Run the Application**:
   ```bash
   dotnet run --project Talabat.API/Talabat.API.csproj
   ```

5. **Access API Documentation**:
   Once the application is running, navigate to `https://localhost:<port>/swagger` to explore the API.

## 📄 License
This project is for educational purposes as part of the Talabat backend solution implementation.
