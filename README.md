# Login & Registration System

A secure Login and Registration application built using **ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core, and SQL Server**, following **Clean Architecture** principles.

## Project Overview

This project demonstrates a structured approach to building a Login and Registration system using Clean Architecture, Repository Pattern, Dependency Injection, and Service Layer.

The application separates business logic, database operations, API endpoints, and user interface to improve maintainability, scalability, and testability.

## Technologies Used

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Frontend:** ASP.NET Core MVC
- **Language:** C#
- **Database:** SQL Server
- **ORM:** Entity Framework Core
- **Authentication Security:** Password Hashing using ASP.NET Core Identity PasswordHasher
- **Architecture:** Clean Architecture
- **Design Patterns:** Repository Pattern, Dependency Injection

## Project Architecture

The solution is divided into five projects:

```text
LoginProject
│
├── Login.API
│   ├── Controllers
│   ├── Extensions
│   └── Program.cs
│
├── Login.Application
│   ├── DTOs
│   ├── Interfaces
│   │   ├── Services
│   │   └── Repositories
│   └── Services
│
├── Login.Domain
│   └── Entities
│
├── Login.Infrastructure
│   ├── Data
│   │   ├── Configurations
│   │   └── Migrations
│   └── Repositories
│
└── Login.MVC
    ├── Controllers
    ├── Models
    ├── Views
    └── wwwroot
```

### Layer Responsibilities

| Project | Responsibility |
|---|---|
| Login.Domain | Core entities and domain models |
| Login.Application | Business logic, DTOs, and interfaces |
| Login.Infrastructure | Database access, EF Core, and repository implementations |
| Login.API | API controllers, dependency injection, and middleware |
| Login.MVC | User interface using ASP.NET Core MVC |

## Features

- User Registration
- User Login
- Password Hashing
- Email Validation
- Duplicate Email Validation
- Secure Password Verification
- Repository Pattern
- Service Layer
- Dependency Injection
- Entity Framework Core Database Integration
- Clean Architecture

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/Auth/register` | Register a new user |
| POST | `/api/Auth/login` | Authenticate an existing user |

## Database

**Database:** SQL Server

**Table:** Users

Main fields:
- Id
- FullName
- Email
- PasswordHash
- IsActive
- CreatedAt

Passwords are stored as hashes rather than plain text.

## Architecture Principles

- Separation of Concerns
- Dependency Inversion Principle
- Loose Coupling
- Repository Pattern
- Interface-Based Programming
- Dependency Injection

## Getting Started

### Prerequisites

- Visual Studio
- .NET 10 SDK
- SQL Server
- SQL Server Management Studio (SSMS)

### Setup Instructions

1. Clone the repository.
2. Open `LoginProject.slnx` in Visual Studio.
3. Configure the SQL Server connection string using User Secrets or appropriate local configuration.
4. Set `Login.API` as the startup project.
5. Apply Entity Framework Core migrations.
6. Run the API and MVC projects.

### Run Database Migrations

```powershell
dotnet ef database update --project Login.Infrastructure --startup-project Login.API
```

## Learning Objectives

This project is developed to understand and implement:

- Clean Architecture in ASP.NET Core
- Repository Pattern and Service Layer
- Interface-Based Dependency Injection
- Entity Framework Core
- Secure Password Hashing
- Separation of Business Logic and Data Access

---

**Project Status:** Login and Registration implementation completed. Further security enhancements and automated testing can be added as the project evolves.
