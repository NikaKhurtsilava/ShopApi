# ShopApi

## Overview

ShopApi is a layered ASP.NET Core Web API project built as a practical backend development exercise.  
It demonstrates modern backend concepts including clean architecture principles, JWT authentication, Dapper-based data access, transaction handling, and structured API responses.

---

## Tech Stack

- ASP.NET Core Web API (.NET 8)
- C#
- MSSQL Server
- Dapper
- JWT Authentication
- Swagger / OpenAPI

---

## Architecture

The project follows a simplified Clean Architecture structure:


ShopApi
│
├── Domain
│ ├── Entities (Product, Order, OrderItem)
│
├── Application
│ ├── Services (Business logic)
│ ├── DTOs (Request/Response models)
│ └── Common (Result wrapper)
│
├── Infrastructure
│ ├── Repositories (Dapper data access)
│
├── Presentation
│ ├── Controllers (API endpoints)
│ ├── Contracts (Requests and Responses)
│ ├── Middleware (Exception handling)
│ └── Common (API response helpers)
│
└── Program.cs


---

## Features

### Order Management
- Create orders with multiple items
- Calculate total price based on product data
- Persist orders and order items separately
- Transaction handling ensures data consistency

---

### Data Access
- Dapper used as lightweight ORM
- Repository pattern for database abstraction
- MSSQL database integration

---

### Authentication
- JWT-based authentication system
- Token generation on login
- Secure endpoints using authorization attributes
- Swagger support for authenticated requests

---

### Exception Handling
- Global middleware-based exception handling
- Centralized error logging
- Consistent error response structure

---

### API Response Structure
All endpoints return a standardized result wrapper:

```json
{
  "isSuccess": true,
  "data": {},
  "error": null
}

Implemented using a Result<T> pattern.

Example Endpoints
Authentication
POST /api/auth/login
Products
GET /api/products/{id}
Orders
POST /api/orders
Design Decisions
DTOs are used to separate API contracts from domain models
Services contain business logic only and are independent of HTTP concerns
Controllers are kept thin and focused on request/response handling
Manual mapping is used instead of AutoMapper for clarity and learning purposes
Exception handling is centralized using middleware instead of scattered try/catch blocks
Transactions are used to ensure data consistency during order creation
Purpose of the Project

The goal of this project is to demonstrate practical backend development skills, including:

Clean architecture principles
Database interaction using Dapper
Secure API design with JWT authentication
Proper separation of concerns
Production-style error handling and structure

It serves as a portfolio-level project for entry to mid-level backend developer roles.