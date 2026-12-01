# Products & Categories RESTful Web API

A clean, well-structured **ASP.NET Core Web API** implementing Layered Architecture, the **Result Pattern**, **JWT Authentication** with startup configuration validation, **Global Exception Handling**, and comprehensive **Unit Testing** across Controllers, Services, and Repositories.

## Key Features
* **Layered Architecture:** Clear separation of concerns across Controllers, Services, Repositories, DTOs, and Domain Models.
* **Result Pattern (`OperationResult` & `GeneralResponse`):** Standardized API responses with dedicated validation (`OperationResultValidator`) and typed error handling (`ErrorType`) instead of relying on raw exceptions for control flow.
* **JWT Authentication & Options Validation:** Secured endpoints using ASP.NET Core Identity and JWT Bearer tokens, featuring custom startup validation (`JwtSettings` implementing `IValidatableObject` to enforce HS256 minimum 32-byte key length).
* **Global Exception Handling:** Centralized `ExceptionHandlingMiddleware` to catch and format unhandled exceptions consistently.
* **EF Core Best Practices:** Entity configurations separated in `Data/Config`, optimized read queries using `AsNoTracking()` and projections (`Select`), and `CancellationToken` support.
* **Unit Testing:** Comprehensive test suite covering Controllers, Services, and Repositories, supported by reusable assertion helpers (`ControllerResultValidation`).
* **Secrets Management:** Sensitive configuration values (such as the JWT `SecretKey`) are securely stored using **ASP.NET Core User Secrets** to prevent credential exposure in source control.

## Tech Stack
* **Framework:** ASP.NET Core Web API (.NET)
* **ORM & Database:** Entity Framework Core, SQL Server
* **Security:** ASP.NET Core Identity, JWT Bearer Authentication
* **Testing:** xUnit, FakeItEasy, FluentAssertions, EF Core In-Memory Database
* **Documentation:** Swagger / OpenAPI

## Project Structure
```text
WebAPI_Project (Solution)
├── WebAPI_Project
│   ├── Configurations      # Strongly-typed settings & validation (JwtSettings)
│   ├── Controllers         # API Endpoints
│   ├── Data                # ITIContext, Entity Configurations (Config/), & Migrations
│   ├── DTOs                # Data Transfer Objects
│   ├── Enums               # ErrorType & shared enums
│   ├── Middlewares         # ExceptionHandlingMiddleware
│   ├── Models              # Domain Entities
│   ├── Repositories        # EF Core Data Access Layer
│   ├── ResultPatterns      # OperationResult, OperationResultBase, OperationResultValidator, GeneralResponse
│   ├── Services            # Business Logic & DTO Mapping
│   ├── GlobalUsings.cs     # Centralized global using directives
│   └── Program.cs          # App entry point & DI configuration
└── WebAPI_Project.Tests
    ├── Controllers         # Controller Unit Tests (Status Codes, ModelState, ActionResults)
    ├── Repositories        # Repository Tests (EF Core In-Memory DB)
    ├── Services            # Service Unit Tests (Business Logic & Mocking)
    └── Validation          # Reusable assertion helpers (ControllerResultValidation)
