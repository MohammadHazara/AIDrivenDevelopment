# Meeting Room Booking System API

A modern, secure RESTful API for managing meeting room bookings, built with .NET 9 following Clean Architecture and Domain-Driven Design principles.

## Features

### 🔐 Authentication & Security
- **JWT-based Authentication**: Secure token-based authentication with access and refresh tokens
- **Token Rotation**: Automatic refresh token rotation for enhanced security
- **Password Security**: BCrypt hashing with cost factor 12
- **Account Protection**: Automatic lockout after 5 failed login attempts (30-minute duration)
- **Role-Based Authorization**: User, Admin, and Manager roles
- **Secure Token Storage**: Best practices for token management

### � User Management ✅
- **Self-Service Profile Management**: Users can update their own profile information
- **Password Management**: Secure password changes with validation
- **Admin User Management**: Full CRUD operations for administrators
- **Role Management**: Change user roles (User, Manager, Admin)
- **Account Status Control**: Activate/deactivate user accounts
- **User Search**: Advanced filtering by name, email, role, and status
- **Business Rules**: Prevents deactivation of last active admin

### �📅 Meeting Room Management
- Browse available meeting rooms
- View room details and amenities
- Check real-time room availability
- Search and filter rooms

### 📝 Booking Management
- Create new bookings
- View user's booking history
- Update existing bookings
- Cancel bookings
- Check availability for specific time slots

### 🎯 Core Capabilities
- Clean Architecture with Domain-Driven Design
- CQRS pattern with MediatR
- Repository pattern with Unit of Work
- Result pattern for explicit error handling
- Global exception handling
- Comprehensive validation
- EF Core with SQL Server
- Swagger/OpenAPI documentation

### 🧪 Testing & Quality
- **Comprehensive Test Suite**: 83+ tests across all layers
- **Unit Tests**: Domain, Application, and Infrastructure layers
- **Integration Tests**: Full API endpoint testing
- **Test Coverage**: >75% overall coverage
- **CI/CD Ready**: Fast, reliable, deterministic tests
- **Best Practices**: AAA pattern, FluentAssertions, Moq
- **Test Documentation**: Complete testing guides and examples

---

## Technology Stack

- **.NET 9**: Latest LTS version with C# 13
- **ASP.NET Core**: Web API framework
- **Entity Framework Core**: ORM with Code-First approach
- **SQL Server**: Primary database
- **MediatR**: CQRS implementation
- **BCrypt.Net**: Password hashing
- **JWT**: JSON Web Token authentication
- **FluentValidation**: Request validation
- **Swagger/OpenAPI**: API documentation
- **xUnit**: Testing framework
- **FluentAssertions**: Test assertions
- **Moq**: Mocking framework
- **Bogus**: Test data generation

---

## Architecture

This project follows **Clean Architecture** principles with clear separation of concerns:

```
┌─────────────────────────────────────────────────────────────┐
│                        API Layer                            │
│  Controllers, Middleware, Authentication Configuration      │
└─────────────────────────────────────────────────────────────┘
                            ↓ ↑
┌─────────────────────────────────────────────────────────────┐
│                    Application Layer                        │
│  Use Cases (Commands & Queries), DTOs, Validators          │
└─────────────────────────────────────────────────────────────┘
                            ↓ ↑
┌─────────────────────────────────────────────────────────────┐
│                     Domain Layer                            │
│  Entities, Value Objects, Business Rules, Domain Events    │
└─────────────────────────────────────────────────────────────┘
                            ↓ ↑
┌─────────────────────────────────────────────────────────────┐
│                  Infrastructure Layer                       │
│  Database, Repositories, External Services                 │
└─────────────────────────────────────────────────────────────┘
```

### Module Structure

- **Domain** (`Collectia.AIDD.Domain`): Core business logic, entities, and value objects
- **Application** (`Collectia.AIDD.Application`): Use cases, commands, queries, and DTOs
- **Infrastructure** (`Collectia.AIDD.Infrastructure`): Database access, external services
- **API** (`Collectia.AIDD.Api`): HTTP endpoints, controllers, middleware
- **Contracts** (`Collectia.AIDD.Contracts`): Request/response models
- **Shared** (`Collectia.AIDD.Shared`): Cross-cutting concerns and utilities

For detailed architecture information, see [Architecture Documentation](.github/copilot-instructions.md).

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or SQL Server Express)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)

### Installation

1. **Clone the repository**:
   ```bash
   git clone https://github.com/yourusername/AIDrivenDevelopment.git
   cd AIDrivenDevelopment
   ```

2. **Configure database connection**:
   
   Update `appsettings.json` in the API project:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=MeetingRoomBooking;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. **Configure JWT settings**:
   
   Update JWT settings in `appsettings.json`:
   ```json
   {
     "JwtSettings": {
       "Secret": "your-256-bit-or-larger-secret-key-change-this-in-production",
       "Issuer": "Collectia.AIDD.Api",
       "Audience": "Collectia.AIDD.Clients",
       "ExpirationMinutes": 15,
       "RefreshTokenExpirationDays": 7
     }
   }
   ```
   
   ⚠️ **Important**: Change the secret key in production and store it securely (environment variables or Azure Key Vault).

4. **Apply database migrations**:
   ```bash
   cd src/Collectia.AIDD.Api
   dotnet ef database update
   ```

5. **Run the application**:
   ```bash
   dotnet run
   ```

6. **Access the API**:
   - API: `https://localhost:7000` (or check console output)
   - Swagger UI: `https://localhost:7000/swagger`

### Running Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"

# Run specific test project
dotnet test tests/Collectia.AIDD.UnitTests
dotnet test tests/Collectia.AIDD.IntegrationTests
```

For detailed testing documentation, see [Testing Guide](tests/README.md) and [Test Implementation Summary](docs/TEST_IMPLEMENTATION_SUMMARY.md).

---

## API Documentation

### Authentication Endpoints

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/v1/auth/register` | Register a new user | No |
| POST | `/api/v1/auth/login` | Login with credentials | No |
| POST | `/api/v1/auth/refresh` | Refresh access token | No |
| POST | `/api/v1/auth/logout` | Revoke refresh token | No |
| GET | `/api/v1/auth/me` | Get current user profile | Yes |

### User Management Endpoints

| Method | Endpoint | Description | Auth Required | Role |
|--------|----------|-------------|---------------|------|
| GET | `/api/v1/users/me` | Get current user profile | Yes | Any |
| PUT | `/api/v1/users/me` | Update own profile | Yes | Any |
| PUT | `/api/v1/users/me/password` | Change own password | Yes | Any |
| GET | `/api/v1/users` | List all users (paginated) | Yes | Manager/Admin |
| GET | `/api/v1/users/search` | Search users with filters | Yes | Manager/Admin |
| GET | `/api/v1/users/{id}` | Get user by ID | Yes | Admin |
| PUT | `/api/v1/users/{id}` | Update user details | Yes | Admin |
| PUT | `/api/v1/users/{id}/role` | Change user role | Yes | Admin |
| POST | `/api/v1/users/{id}/deactivate` | Deactivate user | Yes | Admin |
| POST | `/api/v1/users/{id}/activate` | Activate user | Yes | Admin |

### Authentication Flow

1. **Register** or **Login** to receive:
   - Access Token (15 minutes expiration)
   - Refresh Token (7 days expiration)

2. **Use Access Token** in API requests:
   ```http
   Authorization: Bearer <access-token>
   ```

3. **Refresh Token** before expiration:
   ```bash
   POST /api/v1/auth/refresh
   {
     "refreshToken": "<refresh-token>"
   }
   ```

For detailed API documentation, see:
- **Authentication**:
  - [Authentication API Documentation](docs/api/authentication-api.md)
  - [Authentication Architecture](docs/architecture/authentication-architecture.md)
  - [Authentication User Guide](docs/guides/authentication-guide.md)
- **User Management**:
  - [User Management API Quick Reference](docs/api/user-management-api.md)
  - [User Management Architecture](docs/architecture/user-management-architecture.md)
  - [User Management User Guide](docs/guides/user-management-guide.md)
  - [Database Migration Guide](docs/guides/user-management-database-migration.md)

---

## Quick Start Examples

### Register a New User

```bash
curl -X POST https://localhost:7000/api/v1/auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecureP@ssw0rd!",
    "firstName": "John",
    "lastName": "Doe"
  }'
```

**Response**:
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "a5f8e3d9c2b1a4f6e8d7c9b2a1f3e5d8",
  "expiresIn": 900,
  "user": {
    "id": "749832db-1c46-4fb7-8a73-fe54c6d987b1",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

### Login

```bash
curl -X POST https://localhost:7000/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "john.doe@example.com",
    "password": "SecureP@ssw0rd!"
  }'
```

### Make Authenticated Request

```bash
curl -X GET https://localhost:7000/api/v1/auth/me \
  -H "Authorization: Bearer <access-token>"
```

---

## Security Features

### Password Security
- **BCrypt Hashing**: Industry-standard password hashing with cost factor 12
- **Strong Password Requirements**: Minimum 8 characters with uppercase, lowercase, digit, and special character
- **Secure Storage**: Only hashed passwords stored in database

### Token Security
- **JWT Access Tokens**: Short-lived (15 minutes) stateless tokens
- **Refresh Tokens**: Long-lived (7 days) tokens with rotation
- **Token Rotation**: Each refresh generates new tokens and revokes old ones
- **HMAC SHA-256**: Secure signing algorithm

### Account Protection
- **Failed Login Tracking**: Monitors failed login attempts per user
- **Automatic Lockout**: Account locked after 5 failed attempts
- **Time-Based Unlock**: Automatic unlock after 30 minutes
- **Generic Error Messages**: Prevents user enumeration

For detailed security information, see [Authentication Architecture](docs/architecture/authentication-architecture.md#security-implementation).

---

## Project Structure

```
AIDrivenDevelopment/
├── src/
│   ├── Collectia.AIDD.Api/              # Web API (Controllers, Middleware)
│   ├── Collectia.AIDD.Application/      # Use Cases (Commands, Queries, DTOs)
│   ├── Collectia.AIDD.Domain/           # Domain Entities & Business Logic
│   ├── Collectia.AIDD.Infrastructure/   # Database & External Services
│   ├── Collectia.AIDD.Contracts/        # Request/Response Models
│   └── Collectia.AIDD.Shared/           # Shared Utilities
├── tests/
│   ├── Collectia.AIDD.UnitTests/        # Unit Tests
│   └── Collectia.AIDD.IntegrationTests/ # Integration Tests
├── docs/
│   ├── api/                             # API Documentation
│   ├── architecture/                    # Architecture Documentation
│   └── guides/                          # User Guides
└── .github/
    └── copilot-instructions.md          # Architecture Guidelines
```

---

## Development

### Running Tests

```bash
# Run all tests
dotnet test

# Run unit tests only
dotnet test tests/Collectia.AIDD.UnitTests

# Run integration tests only
dotnet test tests/Collectia.AIDD.IntegrationTests
```

### Database Migrations

```bash
# Add new migration
dotnet ef migrations add MigrationName -p src/Collectia.AIDD.Infrastructure -s src/Collectia.AIDD.Api

# Update database
dotnet ef database update -p src/Collectia.AIDD.Infrastructure -s src/Collectia.AIDD.Api

# Remove last migration
dotnet ef migrations remove -p src/Collectia.AIDD.Infrastructure -s src/Collectia.AIDD.Api
```

### Code Style

This project follows:
- **Clean Architecture** principles
- **SOLID** principles
- **Domain-Driven Design** (DDD)
- **CQRS** pattern with MediatR
- **.NET Coding Conventions**

---

## Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature`
3. Commit changes: `git commit -am 'Add new feature'`
4. Push to branch: `git push origin feature/your-feature`
5. Create a Pull Request

---

## Documentation

### Authentication
- [Authentication API Reference](docs/api/authentication-api.md) - Complete API endpoint documentation
- [Authentication Architecture](docs/architecture/authentication-architecture.md) - Technical architecture details
- [Authentication User Guide](docs/guides/authentication-guide.md) - Integration guide for API consumers

### User Management
- [User Management API Reference](docs/api/user-management-api.md) - Complete endpoint documentation with examples
- [User Management Architecture](docs/architecture/user-management-architecture.md) - Technical design and patterns
- [User Management User Guide](docs/guides/user-management-guide.md) - Guide for users and administrators
- [Database Migration Guide](docs/guides/user-management-database-migration.md) - Migration instructions
- [Documentation Index](docs/user-management-documentation-index.md) - Complete documentation overview

### General
- [Architecture Guidelines](.github/copilot-instructions.md) - Clean Architecture principles and patterns
- [Test Implementation Summary](docs/TEST_IMPLEMENTATION_SUMMARY.md) - Comprehensive testing overview
- [Testing Guide](tests/README.md) - How to write and run tests

---

## Roadmap

### Phase 1: Authentication ✅
- [x] User registration
- [x] Login with JWT tokens
- [x] Refresh token rotation
- [x] Account lockout protection
- [x] Role-based authorization

### Phase 2: User Management ✅
- [x] Self-service profile management
- [x] Password change functionality
- [x] Admin user CRUD operations
- [x] User role management
- [x] Account activation/deactivation
- [x] User search and filtering
- [x] Comprehensive test suite (83+ tests)

### Phase 2.5: Testing & Quality Assurance ✅
- [x] Unit tests for Domain layer (60+ tests)
- [x] Unit tests for Application layer (80+ tests)
- [x] Unit tests for Infrastructure layer
- [x] Integration tests for API endpoints (10+ tests)
- [x] Test coverage >75% overall
- [x] CI/CD ready test suite
- [x] Testing documentation and guides
- [x] Pagination support
- [x] Business rule: Cannot deactivate last admin

### Phase 3: Meeting Rooms (In Progress)
- [ ] Room CRUD operations
- [ ] Room search and filtering
- [ ] Room amenities management
- [ ] Availability checking

### Phase 4: Bookings (Planned)
- [ ] Create bookings
- [ ] View bookings
- [ ] Update bookings
- [ ] Cancel bookings
- [ ] Booking conflicts resolution

### Phase 5: Advanced Features (Planned)
- [ ] Email notifications
- [ ] Calendar integration (Outlook, Google)
- [ ] Recurring bookings
- [ ] Booking approval workflow
- [ ] Analytics and reporting

---

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## Support

For questions or issues:
- 📧 Email: support@example.com
- 🐛 Issues: [GitHub Issues](https://github.com/yourusername/AIDrivenDevelopment/issues)
- 📚 Documentation: [docs/](docs/)

---

## Acknowledgments

- Built with [.NET 9](https://dotnet.microsoft.com/)
- Authentication based on JWT Bearer standard
- Password hashing with [BCrypt.Net](https://github.com/BcryptNet/bcrypt.net)
- CQRS implementation with [MediatR](https://github.com/jbogard/MediatR)
- ORM with [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)

---

**Version**: 1.0.0  
**Last Updated**: February 2, 2026  
**Status**: Active Development
