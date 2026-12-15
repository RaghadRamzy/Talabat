#  Talabat API

##  About The Project

Talabat API is a food ordering RESTful API built using **ASP.NET Core (.NET 10)**. The project simulates a simplified food delivery platform where users can browse products, explore restaurants and categories, manage their shopping cart, and place orders.

The main goal of this project is to practice modern backend development concepts, Clean Architecture, API development, monitoring, logging, security, and software testing.

##  Technologies & Tools

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- SQL Server
- MediatR
- CQRS Pattern
- Clean Architecture
- Generic Repository Pattern
- Dependency Injection
- Swagger / OpenAPI
- Scalar
- xUnit
- Moq
- Serilog

##  Project Architecture

The project follows Clean Architecture principles to separate responsibilities and improve maintainability.

```text
Talabat
│
├── Talabat.Api
├── Talabat.Application
├── Talabat.Core
├── Talabat.Infrastructure
└── Talabat.Application.Tests
```

##  Features

### 1. Products Management
- Retrieve all available products.
- Retrieve product details.
- Create and delete products.

### 2. Categories Management
- Retrieve categories.
- Retrieve category details.
- Manage product categories.

### 3. Restaurants Management
- Manage restaurant information.
- Retrieve restaurant details.

### 4. Shopping Cart
- Add products to the cart.
- Retrieve cart items.
- Manage cart contents.

### 5. Orders Management
- Create orders.
- Manage order information.
- Handle order items.

## 📊 Logging, Monitoring & Auditing

Implemented backend logging and monitoring capabilities to improve application observability and troubleshooting.

- **Serilog:** Structured logging for tracking application events and errors.
- **Logging:** Capturing application activities and important events.
- **Audit Logging:** Tracking important data changes and operations for auditing purposes.
- **Health Checks:** Monitoring application and dependency health.

##  API Security & Configuration

Applied important API configuration and protection techniques:

- **CORS (Cross-Origin Resource Sharing):** Configured to allow future frontend applications to communicate with the API.
- **Rate Limiting:** Protecting API endpoints by controlling the number of requests within a specified time window.

## 🧪 Unit Testing

Unit testing is implemented using xUnit and Moq.

Current test coverage includes:

- GetAllProductsQueryHandler.
- CreateProductCommandHandler.

Testing concepts practiced:

- Arrange, Act, Assert (AAA).
- Mocking dependencies.
- Moq Setup and Verify.
- Testing returned results.
- Testing object property mapping.

##  Key Concepts Applied

- Clean Architecture.
- CQRS Pattern.
- MediatR.
- Generic Repository Pattern.
- Entity Framework Core.
- Dependency Injection.
- Asynchronous Programming.
- RESTful API Design.
- Structured Logging with Serilog.
- Audit Logging.
- Health Checks.
- Rate Limiting.
- CORS Configuration.
- Unit Testing with xUnit and Moq.


##  Project Purpose

This project was developed as a practical learning experience to strengthen backend development skills using ASP.NET Core.

It provided hands-on experience with:

- Building a RESTful API using Clean Architecture.
- Implementing CQRS with MediatR.
- Managing database operations using EF Core.
- Applying logging, auditing, and health monitoring.
- Configuring API protection using Rate Limiting and CORS.
- Practicing unit testing using xUnit and Moq.

---

**Developed as a Backend Development Practice Project using ASP.NET Core and C#.**
