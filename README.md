# 🎯 Task Management REST API

> A production-ready REST API for task and project management, showcasing enterprise-level .NET development skills.

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12-239120?logo=csharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-2022-CC2927?logo=microsoft-sql-server)](https://www.microsoft.com/sql-server)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker)](https://www.docker.com/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## 📖 Overview

A comprehensive RESTful API built with **ASP.NET Core 8.0** that demonstrates professional software engineering practices including Clean Architecture, Domain-Driven Design, JWT authentication, and comprehensive testing.

**Live Demo:** [Coming Soon]  
**Documentation:** [API Docs](./docs/API.md)

---

## ✨ Key Features

### Core Functionality
- ✅ **Complete CRUD Operations** - Users, Projects, and Tasks
- ✅ **JWT Authentication** - Secure token-based auth with refresh tokens
- ✅ **Role-Based Authorization** - Admin, Manager, Developer, Viewer roles
- ✅ **Advanced Filtering & Pagination** - Scalable data retrieval
- ✅ **Task Workflow Management** - Todo → InProgress → InReview → Done
- ✅ **Soft Deletes** - Data retention with query filters

### Technical Highlights
- 🏗️ **Clean Architecture** - Clear separation of concerns (Core, Infrastructure, API)
- 🔒 **Security Best Practices** - BCrypt password hashing, JWT tokens, input validation
- 📊 **Structured Logging** - Serilog with file and console sinks
- ✅ **Unit Tested** - Comprehensive test coverage with xUnit
- 🐳 **Docker Ready** - Full containerization with Docker Compose
- 📚 **API Documentation** - Interactive Swagger/OpenAPI docs

---

## 🛠️ Technology Stack

| Category | Technologies |
|----------|-------------|
| **Framework** | ASP.NET Core 8.0, C# 12 |
| **Database** | SQL Server 2022, Entity Framework Core 8.0 |
| **Authentication** | JWT Bearer Tokens, BCrypt |
| **Validation** | FluentValidation |
| **Mapping** | AutoMapper |
| **Logging** | Serilog |
| **Testing** | xUnit, Moq, FluentAssertions |
| **API Docs** | Swagger/OpenAPI 3.0 |
| **Containerization** | Docker, Docker Compose |

---

## 🏛️ Architecture

This project follows **Clean Architecture** principles:
```
┌─────────────────────────────────────────┐
│           API Layer (Presentation)       │
│  Controllers, DTOs, Middleware, Filters │
├─────────────────────────────────────────┤
│      Infrastructure Layer (Technical)    │
│   Repositories, Services, EF Context    │
├─────────────────────────────────────────┤
│         Core Layer (Business)            │
│   Entities, Interfaces, Business Logic  │
└─────────────────────────────────────────┘
```

### Design Patterns Implemented
- Repository Pattern
- Service Layer Pattern
- Factory Pattern
- Dependency Injection
- Middleware Pattern
- DTO Pattern

---

## 🚀 Quick Start

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (recommended)

### Option 1: Run with Docker (Recommended)
```bash
# Clone the repository
git clone https://github.com/yourusername/TaskManagementAPI.git
cd TaskManagementAPI

# Start the application
docker-compose up -d

# Access Swagger UI
# Open browser: http://localhost:5000/swagger
```

### Option 2: Run Locally
```bash
# Update connection string in appsettings.json
# Then run:
dotnet restore
dotnet ef database update --project TaskManagement.Infrastructure --startup-project TaskManagement.API
cd TaskManagement.API
dotnet run

# Access: https://localhost:7059/swagger
```

---

## 📚 API Endpoints

### Authentication
```http
POST   /api/auth/login           # Login with credentials
POST   /api/auth/refresh-token   # Refresh access token
POST   /api/auth/logout          # Logout (revoke token)
```

### Users
```http
GET    /api/users                # Get all users
GET    /api/users/{id}           # Get user by ID
POST   /api/users                # Register new user (public)
DELETE /api/users/{id}           # Delete user
```

### Projects
```http
GET    /api/projects             # Get all projects
GET    /api/projects/paged       # Get paginated projects (with filters)
GET    /api/projects/{id}        # Get project by ID
POST   /api/projects             # Create project
PUT    /api/projects/{id}        # Update project
PUT    /api/projects/{id}/archive # Archive project
DELETE /api/projects/{id}        # Delete project
```

### Tasks
```http
GET    /api/tasks                # Get all tasks
GET    /api/tasks/paged          # Get paginated tasks (with filters)
GET    /api/tasks/{id}           # Get task by ID
POST   /api/tasks                # Create task
PUT    /api/tasks/{id}           # Update task
PUT    /api/tasks/{id}/assign/{userId} # Assign task
PUT    /api/tasks/{id}/start     # Start task (move to InProgress)
PUT    /api/tasks/{id}/complete  # Complete task
DELETE /api/tasks/{id}           # Delete task
```

**Full API documentation:** See [Swagger UI](http://localhost:5000/swagger) when running

---

## 🧪 Testing
```bash
# Run all tests
dotnet test

# Run with coverage
dotnet test /p:CollectCoverage=true

# Test results
# ✅ Entity Tests: User, Project, Task
# ✅ Service Tests: UserService (with mocking)
# ✅ 25+ test cases passing
```

---

## 🔐 Security Features

- **JWT Authentication** - Stateless token-based authentication
- **Refresh Tokens** - Long-lived sessions with rotation
- **Password Hashing** - BCrypt with automatic salting
- **Input Validation** - FluentValidation on all endpoints
- **Soft Deletes** - Data retention for audit trails
- **Global Exception Handling** - No sensitive data leakage

---

## 📊 Code Quality

- **Clean Code Principles** - Following Robert Martin's guidelines
- **SOLID Principles** - Applied throughout the codebase
- **Proper Encapsulation** - Private setters, factory methods
- **Domain-Driven Design** - Rich domain models with behavior
- **Dependency Injection** - Loose coupling, testable code
- **Structured Logging** - Production-ready monitoring

---

## 🐳 Docker Deployment
```bash
# Build and run
docker-compose up -d

# View logs
docker logs taskmanagement-api

# Stop containers
docker-compose down

# Clean restart (removes volumes)
docker-compose down -v && docker-compose up -d
```

**Includes:**
- Multi-stage Dockerfile (optimized image size)
- SQL Server 2022 in container
- Health checks for database
- Automatic migrations on startup
- Persistent data volumes

---

## 📂 Project Structure
```
TaskManagement/
├── TaskManagement.API/              # Presentation Layer
│   ├── Controllers/                 # REST API endpoints
│   ├── DTOs/                        # Data transfer objects
│   ├── Middleware/                  # Exception handling
│   └── Mappings/                    # AutoMapper profiles
├── TaskManagement.Core/             # Domain Layer
│   ├── Entities/                    # Domain models
│   ├── Interfaces/                  # Abstractions
│   ├── Enums/                       # Enumerations
│   └── Exceptions/                  # Custom exceptions
├── TaskManagement.Infrastructure/   # Infrastructure Layer
│   ├── Data/                        # EF Core context
│   ├── Repositories/                # Data access
│   └── Services/                    # Business logic
└── TaskManagement.Tests/            # Test Layer
    └── Unit/                        # Unit tests
```

---

## 🎓 What I Learned

Building this project taught me:

- Clean Architecture implementation in .NET
- JWT authentication with refresh token patterns
- Entity Framework Core advanced features (query filters, configurations)
- Repository and Service layer patterns
- Comprehensive unit testing with mocking
- Docker containerization for .NET applications
- Structured logging for production systems
- FluentValidation for input validation
- Global exception handling strategies

---

## 🚧 Future Enhancements

- [ ] Role-based authorization attributes
- [ ] Integration tests with TestContainers
- [ ] CI/CD pipeline (GitHub Actions)
- [ ] Rate limiting middleware
- [ ] Response caching
- [ ] SignalR for real-time notifications
- [ ] Email service for password reset
- [ ] API versioning
- [ ] Health check endpoints
- [ ] Kubernetes deployment manifests

---

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👤 Author

**Your Name**

- LinkedIn: [Your LinkedIn](https://linkedin.com/in/yourprofile)
- Email: your.email@example.com
- Portfolio: [yourwebsite.com](https://yourwebsite.com)

---

## 🙏 Acknowledgments

- [Clean Code](https://www.amazon.com/Clean-Code-Handbook-Software-Craftsmanship/dp/0132350882) by Robert C. Martin
- [Clean Architecture](https://www.amazon.com/Clean-Architecture-Craftsmans-Software-Structure/dp/0134494164) by Robert C. Martin
- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core)

---

⭐ **If you found this project helpful, please consider giving it a star!**