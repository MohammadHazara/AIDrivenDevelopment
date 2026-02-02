# Authentication System - Technical Architecture

## Table of Contents

1. [Overview](#overview)
2. [Architecture Diagram](#architecture-diagram)
3. [Technology Stack](#technology-stack)
4. [Layer Architecture](#layer-architecture)
5. [Component Details](#component-details)
6. [Data Flow](#data-flow)
7. [Database Schema](#database-schema)
8. [Design Patterns](#design-patterns)
9. [Security Implementation](#security-implementation)
10. [Performance Considerations](#performance-considerations)
11. [Testing Strategy](#testing-strategy)

---

## Overview

The authentication system implements a secure, scalable user authentication mechanism using JWT (JSON Web Tokens) with refresh token rotation. The system follows Clean Architecture principles with Domain-Driven Design (DDD) and implements the CQRS (Command Query Responsibility Segregation) pattern using MediatR.

### Key Features
- **JWT-based Authentication**: Short-lived access tokens (15 minutes) with long-lived refresh tokens (7 days)
- **Token Rotation**: Automatic refresh token rotation on each use for enhanced security
- **Account Protection**: Account lockout after 5 failed login attempts (30-minute duration)
- **Password Security**: BCrypt hashing with cost factor 12
- **Clean Architecture**: Separation of concerns with Domain, Application, Infrastructure, and API layers
- **CQRS Pattern**: Separate command and query handlers using MediatR
- **Repository Pattern**: Abstracted data access with Unit of Work
- **Result Pattern**: Explicit error handling without exceptions for business logic

---

## Architecture Diagram

### High-Level System Architecture

```
┌─────────────────────────────────────────────────────────────────┐
│                         API Layer (Presentation)                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │          AuthenticationController                         │  │
│  │  - POST /register   - POST /refresh   - GET /me         │  │
│  │  - POST /login      - POST /logout                       │  │
│  └──────────────────────────────────────────────────────────┘  │
│                              ↓ ↑                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │     Middleware (Global Exception Handler, JWT Auth)      │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓ ↑
┌─────────────────────────────────────────────────────────────────┐
│                     Application Layer (Use Cases)                │
│  ┌───────────────────────────┐  ┌───────────────────────────┐  │
│  │      Commands             │  │        Queries            │  │
│  │  - RegisterUserCommand    │  │  - GetCurrentUserQuery    │  │
│  │  - LoginCommand           │  │                           │  │
│  │  - RefreshTokenCommand    │  │                           │  │
│  │  - LogoutCommand          │  │                           │  │
│  └───────────────────────────┘  └───────────────────────────┘  │
│                              ↓ ↑                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              MediatR (CQRS Mediator)                     │  │
│  └──────────────────────────────────────────────────────────┘  │
│                              ↓ ↑                                 │
│  ┌───────────────────────────┐  ┌───────────────────────────┐  │
│  │    Command Handlers       │  │     Query Handlers        │  │
│  │  - RegisterUserHandler    │  │  - GetCurrentUserHandler  │  │
│  │  - LoginHandler           │  │                           │  │
│  │  - RefreshTokenHandler    │  │                           │  │
│  │  - LogoutHandler          │  │                           │  │
│  └───────────────────────────┘  └───────────────────────────┘  │
│                              ↓ ↑                                 │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │           Repository Interfaces                          │  │
│  │  - IUserRepository    - IRefreshTokenRepository          │  │
│  │           Service Interfaces                             │  │
│  │  - IJwtTokenService   - IPasswordHasher                  │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓ ↑
┌─────────────────────────────────────────────────────────────────┐
│                      Domain Layer (Business Logic)               │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                   Domain Entities                        │  │
│  │  - User (Aggregate Root)                                 │  │
│  │  - RefreshToken                                          │  │
│  └──────────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                  Value Objects                           │  │
│  │  - Email  - HashedPassword  - UserRole                   │  │
│  └──────────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                  Domain Events                           │  │
│  │  - UserRegisteredEvent  - UserLoggedInEvent              │  │
│  └──────────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                Business Rules & Invariants               │  │
│  │  - Password validation  - Account lockout logic          │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓ ↑
┌─────────────────────────────────────────────────────────────────┐
│                  Infrastructure Layer (External Concerns)        │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Repository Implementations                  │  │
│  │  - UserRepository    - RefreshTokenRepository            │  │
│  └──────────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │              Service Implementations                     │  │
│  │  - JwtTokenService   - BcryptPasswordHasher              │  │
│  └──────────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                Database (EF Core)                        │  │
│  │  - ApplicationDbContext  - Migrations                    │  │
│  └──────────────────────────────────────────────────────────┘  │
│  ┌──────────────────────────────────────────────────────────┐  │
│  │                  Unit of Work                            │  │
│  └──────────────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────────────┘
                              ↓ ↑
                    ┌─────────────────────┐
                    │   SQL Server DB     │
                    │  - Users Table      │
                    │  - RefreshTokens    │
                    └─────────────────────┘
```

### Request Flow (Registration Example)

```
1. Client Request
   │
   ├─→ POST /api/v1/auth/register
   │   Body: { email, password, firstName, lastName }
   │
2. API Layer
   │
   ├─→ AuthenticationController.Register()
   │   ├─ Validates request model
   │   ├─ Maps to RegisterUserCommand
   │   └─ Sends command via MediatR
   │
3. Application Layer
   │
   ├─→ RegisterUserCommandHandler.Handle()
   │   ├─ Validates business rules
   │   ├─ Checks email uniqueness via IUserRepository
   │   ├─ Creates User entity (Domain)
   │   ├─ Hashes password via IPasswordHasher
   │   ├─ Saves user via IUserRepository
   │   ├─ Generates JWT via IJwtTokenService
   │   ├─ Creates RefreshToken entity
   │   ├─ Saves refresh token via IRefreshTokenRepository
   │   ├─ Commits via IUnitOfWork
   │   └─ Returns Result<AuthenticationResultDto>
   │
4. Domain Layer
   │
   ├─→ User.Create()
   │   ├─ Validates email format
   │   ├─ Validates password requirements
   │   ├─ Creates User aggregate
   │   └─ Raises UserRegisteredEvent
   │
5. Infrastructure Layer
   │
   ├─→ UserRepository.AddAsync()
   │   └─ EF Core saves to database
   │
   ├─→ RefreshTokenRepository.AddAsync()
   │   └─ EF Core saves to database
   │
   ├─→ UnitOfWork.SaveChangesAsync()
   │   └─ Commits transaction
   │
6. API Layer Response
   │
   └─→ 201 Created
       Body: { accessToken, refreshToken, expiresIn, user }
```

---

## Technology Stack

### Backend Framework
- **.NET 9**: Latest LTS version with C# 13
- **ASP.NET Core**: Web API framework

### Libraries & Packages
| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.EntityFrameworkCore | 9.x | ORM for database access |
| Microsoft.EntityFrameworkCore.SqlServer | 9.x | SQL Server provider |
| MediatR | 12.x | CQRS pattern implementation |
| BCrypt.Net-Next | 4.x | Password hashing |
| System.IdentityModel.Tokens.Jwt | 7.x | JWT token generation/validation |
| Microsoft.AspNetCore.Authentication.JwtBearer | 9.x | JWT authentication middleware |
| FluentValidation | 11.x | Request validation |

### Database
- **SQL Server**: Primary data store
- **Entity Framework Core**: Code-First approach with migrations

### Authentication & Security
- **JWT (HS256)**: Access token generation
- **BCrypt (Cost Factor 12)**: Password hashing
- **Refresh Tokens**: Long-lived tokens for token renewal

---

## Layer Architecture

### 1. Domain Layer (`Collectia.AIDD.Domain`)

**Purpose**: Core business logic and domain entities with zero dependencies

**Key Components**:
```
Domain/
├── Entities/
│   ├── User.cs                    # User aggregate root
│   └── RefreshToken.cs            # Refresh token entity
├── ValueObjects/
│   ├── Email.cs                   # Email value object with validation
│   ├── HashedPassword.cs          # Password hash value object
│   └── UserRole.cs                # User role enumeration
├── Events/
│   ├── UserRegisteredEvent.cs     # Domain event: user registered
│   └── UserLoggedInEvent.cs       # Domain event: user logged in
├── Exceptions/
│   ├── InvalidEmailException.cs   # Domain exception
│   └── WeakPasswordException.cs   # Domain exception
└── Interfaces/
    └── IDomainEvent.cs            # Base domain event interface
```

**Responsibilities**:
- Define business entities and their invariants
- Enforce business rules (password requirements, account lockout logic)
- Emit domain events for important business actions
- Value object validation (email format, password strength)
- Zero dependencies on other layers

**Example Entity - User**:
```csharp
public class User
{
    private const int MaxFailedLoginAttempts = 5;
    private static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(30);

    public Guid Id { get; private set; }
    public Email Email { get; private set; }
    public HashedPassword PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public UserRole Role { get; private set; }
    public bool IsLocked { get; private set; }
    public DateTime? LockedUntil { get; private set; }
    public int FailedLoginAttempts { get; private set; }

    public bool IsCurrentlyLocked => 
        IsLocked && LockedUntil.HasValue && DateTime.UtcNow < LockedUntil.Value;

    public static Result<User> Create(Email email, HashedPassword passwordHash, 
        string firstName, string lastName)
    {
        // Validation and creation logic
    }

    public Result RecordFailedLogin()
    {
        FailedLoginAttempts++;
        if (FailedLoginAttempts >= MaxFailedLoginAttempts)
        {
            IsLocked = true;
            LockedUntil = DateTime.UtcNow.Add(LockoutDuration);
        }
        return Result.Success();
    }

    public void ResetFailedLoginAttempts()
    {
        FailedLoginAttempts = 0;
        IsLocked = false;
        LockedUntil = null;
    }
}
```

---

### 2. Application Layer (`Collectia.AIDD.Application`)

**Purpose**: Orchestrate business workflows and use cases

**Key Components**:
```
Application/
├── UseCases/
│   └── Authentication/
│       ├── Commands/
│       │   ├── RegisterUserCommand.cs
│       │   ├── RegisterUserCommandHandler.cs
│       │   ├── LoginCommand.cs
│       │   ├── LoginCommandHandler.cs
│       │   ├── RefreshTokenCommand.cs
│       │   ├── RefreshTokenCommandHandler.cs
│       │   ├── LogoutCommand.cs
│       │   └── LogoutCommandHandler.cs
│       └── Queries/
│           ├── GetCurrentUserQuery.cs
│           └── GetCurrentUserQueryHandler.cs
├── DTOs/
│   ├── AuthenticationResultDto.cs
│   └── UserDto.cs
├── Interfaces/
│   ├── Repositories/
│   │   ├── IUserRepository.cs
│   │   └── IRefreshTokenRepository.cs
│   └── Services/
│       ├── IJwtTokenService.cs
│       └── IPasswordHasher.cs
└── Common/
    ├── IUnitOfWork.cs
    └── Result.cs                  # Result pattern for error handling
```

**Responsibilities**:
- Define application use cases (commands and queries)
- Coordinate between domain entities and infrastructure
- Interface definitions for infrastructure services
- DTOs for data transfer
- Transaction management (Unit of Work)

**Example Command Handler - Login**:
```csharp
public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthenticationResultDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IUnitOfWork _unitOfWork;

    public async Task<Result<AuthenticationResultDto>> Handle(
        LoginCommand request, 
        CancellationToken cancellationToken)
    {
        // 1. Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
            return Result<AuthenticationResultDto>.Failure("Invalid email or password");

        // 2. Check account lock status
        if (user.IsCurrentlyLocked)
            return Result<AuthenticationResultDto>.Failure(
                "Account is locked due to too many failed login attempts. Try again after 30 minutes");

        // 3. Verify password
        if (!_passwordHasher.Verify(request.Password, user.PasswordHash.Value))
        {
            user.RecordFailedLogin();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<AuthenticationResultDto>.Failure("Invalid email or password");
        }

        // 4. Reset failed attempts on successful login
        user.ResetFailedLoginAttempts();

        // 5. Generate JWT access token
        var accessToken = _jwtTokenService.GenerateAccessToken(user);

        // 6. Generate refresh token
        var refreshTokenValue = _jwtTokenService.GenerateRefreshToken();
        var refreshTokenResult = RefreshToken.Create(
            user.Id, 
            refreshTokenValue, 
            DateTime.UtcNow.AddDays(7));

        if (refreshTokenResult.IsFailure)
            return Result<AuthenticationResultDto>.Failure(refreshTokenResult.Error);

        await _refreshTokenRepository.AddAsync(refreshTokenResult.Value);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // 7. Return authentication result
        return Result<AuthenticationResultDto>.Success(new AuthenticationResultDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
            ExpiresIn = 900, // 15 minutes
            User = new UserDto { /* map user properties */ }
        });
    }
}
```

---

### 3. Infrastructure Layer (`Collectia.AIDD.Infrastructure`)

**Purpose**: Implement infrastructure concerns and external dependencies

**Key Components**:
```
Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs
│   ├── Configuration/
│   │   ├── UserConfiguration.cs       # EF Core entity configuration
│   │   └── RefreshTokenConfiguration.cs
│   ├── Repositories/
│   │   ├── UserRepository.cs
│   │   └── RefreshTokenRepository.cs
│   ├── UnitOfWork.cs
│   └── Migrations/
├── Services/
│   ├── JwtTokenService.cs             # JWT generation/validation
│   └── BcryptPasswordHasher.cs        # BCrypt password hashing
└── DependencyInjection.cs             # Service registration
```

**Responsibilities**:
- Database access via Entity Framework Core
- Repository implementations
- JWT token generation and validation
- Password hashing with BCrypt
- Unit of Work for transaction management
- Dependency injection configuration

**Example Repository Implementation**:
```csharp
public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email.Value == email);
    }

    public async Task<User?> GetByIdAsync(Guid userId)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
}
```

**JWT Token Service**:
```csharp
public class JwtTokenService : IJwtTokenService
{
    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email.Value),
            new Claim(ClaimTypes.Role, user.Role.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
    }
}
```

---

### 4. API Layer (`Collectia.AIDD.Api`)

**Purpose**: HTTP endpoints and presentation concerns

**Key Components**:
```
Api/
├── Controllers/
│   └── V1/
│       └── AuthenticationController.cs
├── Middleware/
│   └── GlobalExceptionHandlerMiddleware.cs
├── Extensions/
│   └── ClaimsPrincipalExtensions.cs
└── Program.cs                         # Application entry point
```

**Responsibilities**:
- HTTP request/response handling
- Request validation
- Authentication/authorization
- Exception handling middleware
- API documentation (Swagger)
- Dependency injection configuration

---

## Component Details

### User Entity (Domain)

**Properties**:
- `Id`: Unique identifier (GUID)
- `Email`: Email value object with validation
- `PasswordHash`: BCrypt hashed password
- `FirstName`: User's first name
- `LastName`: User's last name
- `Role`: User role (User, Admin, Manager)
- `IsLocked`: Account lock status
- `LockedUntil`: Lock expiration timestamp
- `FailedLoginAttempts`: Counter for failed logins
- `CreatedAt`: Registration timestamp
- `UpdatedAt`: Last modification timestamp

**Business Rules**:
- Email must be unique and valid format
- Password must meet strength requirements
- Account locks after 5 failed login attempts
- Account auto-unlocks after 30 minutes
- Failed attempts reset on successful login

---

### RefreshToken Entity (Domain)

**Properties**:
- `Id`: Unique identifier (GUID)
- `UserId`: Foreign key to User
- `Token`: Secure random token string
- `ExpiresAt`: Expiration timestamp (7 days from creation)
- `CreatedAt`: Creation timestamp
- `RevokedAt`: Revocation timestamp (null if active)

**Business Rules**:
- Token is single-use (revoked after use)
- Token expires after 7 days
- Revoked tokens cannot be used
- Each user can have multiple active refresh tokens (multi-device support)

---

## Data Flow

### 1. Registration Flow

```
1. Client submits registration form
   └─→ POST /api/v1/auth/register
       Body: { email, password, firstName, lastName }

2. AuthenticationController receives request
   ├─ Validates request model (data annotations)
   └─ Creates RegisterUserCommand

3. MediatR routes to RegisterUserCommandHandler
   ├─ Validates email uniqueness
   ├─ Creates User entity (Domain)
   │  ├─ Validates email format
   │  ├─ Validates password strength
   │  └─ Hashes password with BCrypt (cost factor 12)
   ├─ Saves User to database
   ├─ Generates JWT access token (15-min expiration)
   ├─ Generates refresh token (7-day expiration)
   ├─ Saves RefreshToken to database
   ├─ Commits transaction (Unit of Work)
   └─ Returns AuthenticationResultDto

4. AuthenticationController maps to response
   └─ Returns 201 Created with tokens and user info
```

### 2. Login Flow

```
1. Client submits login credentials
   └─→ POST /api/v1/auth/login
       Body: { email, password }

2. AuthenticationController receives request
   ├─ Validates request model
   └─ Creates LoginCommand

3. MediatR routes to LoginCommandHandler
   ├─ Finds user by email
   ├─ Checks if account is locked
   │  └─ If locked: Returns error with lockout message
   ├─ Verifies password with BCrypt
   │  ├─ If invalid: Increments failed attempts counter
   │  │  ├─ If attempts >= 5: Locks account for 30 minutes
   │  │  └─ Returns "Invalid email or password"
   │  └─ If valid: Resets failed attempts to 0
   ├─ Generates JWT access token
   ├─ Generates refresh token
   ├─ Saves RefreshToken to database
   ├─ Commits transaction
   └─ Returns AuthenticationResultDto

4. AuthenticationController maps to response
   └─ Returns 200 OK with tokens and user info
```

### 3. Token Refresh Flow

```
1. Client submits refresh token
   └─→ POST /api/v1/auth/refresh
       Body: { refreshToken }

2. AuthenticationController receives request
   └─ Creates RefreshTokenCommand

3. MediatR routes to RefreshTokenCommandHandler
   ├─ Finds refresh token in database
   │  └─ If not found: Returns "Invalid refresh token"
   ├─ Validates token expiration
   │  └─ If expired: Returns "Refresh token has expired"
   ├─ Validates token revocation status
   │  └─ If revoked: Returns "Refresh token has been revoked"
   ├─ Finds user associated with token
   │  └─ If not found: Returns "User not found"
   ├─ Generates new JWT access token
   ├─ Generates new refresh token
   ├─ Revokes old refresh token (marks RevokedAt)
   ├─ Saves new RefreshToken to database
   ├─ Commits transaction
   └─ Returns AuthenticationResultDto with new tokens

4. AuthenticationController maps to response
   └─ Returns 200 OK with new tokens and user info
```

### 4. Logout Flow

```
1. Client submits refresh token to revoke
   └─→ POST /api/v1/auth/logout
       Body: { refreshToken }

2. AuthenticationController receives request
   └─ Creates LogoutCommand

3. MediatR routes to LogoutCommandHandler
   ├─ Finds refresh token in database
   │  └─ If not found: Returns "Invalid refresh token"
   ├─ Checks if already revoked
   │  └─ If revoked: Returns "Already revoked"
   ├─ Revokes token (sets RevokedAt to current time)
   ├─ Commits transaction
   └─ Returns success Result

4. AuthenticationController
   └─ Returns 204 No Content
```

---

## Database Schema

### Users Table

```sql
CREATE TABLE Users (
    Id                   UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    Email                NVARCHAR(255)    NOT NULL UNIQUE,
    PasswordHash         NVARCHAR(255)    NOT NULL,
    FirstName            NVARCHAR(100)    NOT NULL,
    LastName             NVARCHAR(100)    NOT NULL,
    Role                 INT              NOT NULL DEFAULT 0,  -- 0=User, 1=Admin, 2=Manager
    IsLocked             BIT              NOT NULL DEFAULT 0,
    LockedUntil          DATETIME2        NULL,
    FailedLoginAttempts  INT              NOT NULL DEFAULT 0,
    CreatedAt            DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt            DATETIME2        NULL,
    
    INDEX IX_Users_Email (Email)
);
```

**Indexes**:
- Primary Key: `Id`
- Unique Index: `Email`
- Non-Clustered Index: `Email` (for login queries)

---

### RefreshTokens Table

```sql
CREATE TABLE RefreshTokens (
    Id           UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    UserId       UNIQUEIDENTIFIER NOT NULL,
    Token        NVARCHAR(255)    NOT NULL UNIQUE,
    ExpiresAt    DATETIME2        NOT NULL,
    CreatedAt    DATETIME2        NOT NULL DEFAULT GETUTCDATE(),
    RevokedAt    DATETIME2        NULL,
    
    CONSTRAINT FK_RefreshTokens_Users 
        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    
    INDEX IX_RefreshTokens_Token (Token),
    INDEX IX_RefreshTokens_UserId (UserId),
    INDEX IX_RefreshTokens_ExpiresAt (ExpiresAt)
);
```

**Indexes**:
- Primary Key: `Id`
- Unique Index: `Token`
- Foreign Key Index: `UserId` → `Users.Id` (CASCADE DELETE)
- Non-Clustered Index: `Token` (for refresh queries)
- Non-Clustered Index: `UserId` (for user token lookups)
- Non-Clustered Index: `ExpiresAt` (for cleanup queries)

---

### Entity Relationships

```
Users (1) ────────< (Many) RefreshTokens
  │
  │ One user can have multiple refresh tokens
  │ (supports multiple devices/sessions)
  │
  └─ Cascade Delete: When user is deleted, all their refresh tokens are deleted
```

---

## Design Patterns

### 1. CQRS (Command Query Responsibility Segregation)

**Implementation**: MediatR library

**Commands** (Write Operations):
- `RegisterUserCommand`
- `LoginCommand`
- `RefreshTokenCommand`
- `LogoutCommand`

**Queries** (Read Operations):
- `GetCurrentUserQuery`

**Benefits**:
- Clear separation between read and write operations
- Optimized queries without modification concerns
- Scalable architecture (can separate read/write databases in future)
- Easy to add new operations without affecting existing code

---

### 2. Repository Pattern

**Interfaces** (Application Layer):
```csharp
public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid userId);
    Task<User?> GetByEmailAsync(string email);
    Task AddAsync(User user);
    void Update(User user);
}

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetActiveByUserIdAsync(Guid userId);
    Task AddAsync(RefreshToken refreshToken);
    void Revoke(RefreshToken refreshToken);
}
```

**Implementations** (Infrastructure Layer):
- `UserRepository`
- `RefreshTokenRepository`

**Benefits**:
- Abstraction over data access
- Easy to test (mock repositories)
- Easy to swap persistence mechanism
- Centralized data access logic

---

### 3. Unit of Work Pattern

**Interface**:
```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
```

**Benefits**:
- Transaction management
- Ensures atomic operations (all-or-nothing)
- Reduces database round trips
- Maintains data consistency

---

### 4. Result Pattern

**Implementation**:
```csharp
public class Result
{
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public string Error { get; }

    public static Result Success() => new Result(true, string.Empty);
    public static Result Failure(string error) => new Result(false, error);
}

public class Result<T> : Result
{
    public T Value { get; }
    
    public static Result<T> Success(T value) => new Result<T>(true, value, string.Empty);
    public static Result<T> Failure(string error) => new Result<T>(false, default, error);
}
```

**Benefits**:
- Explicit error handling without exceptions
- Forces callers to handle both success and failure cases
- Better performance (no exception overhead)
- Clear intent in code

**Usage Example**:
```csharp
var result = await _mediator.Send(command);
if (result.IsFailure)
    return BadRequest(new ErrorResponse { Message = result.Error });

return Ok(result.Value);
```

---

### 5. Dependency Injection Pattern

**Registration** (Infrastructure Layer):
```csharp
public static IServiceCollection AddInfrastructure(
    this IServiceCollection services, 
    IConfiguration configuration)
{
    // Database
    services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

    // Repositories
    services.AddScoped<IUserRepository, UserRepository>();
    services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

    // Services
    services.AddScoped<IJwtTokenService, JwtTokenService>();
    services.AddScoped<IPasswordHasher, BcryptPasswordHasher>();
    services.AddScoped<IUnitOfWork, UnitOfWork>();

    return services;
}
```

**Benefits**:
- Loose coupling
- Easy testing (inject mocks)
- Centralized configuration
- Lifetime management (Scoped, Singleton, Transient)

---

## Security Implementation

### 1. Password Security

**Hashing Algorithm**: BCrypt with cost factor 12

**Implementation**:
```csharp
public class BcryptPasswordHasher : IPasswordHasher
{
    private const int WorkFactor = 12;  // 2^12 = 4096 iterations

    public string Hash(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
    }

    public bool Verify(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }
}
```

**Security Features**:
- **Salt**: Automatically generated per password (128-bit random salt)
- **Work Factor**: 12 (4096 rounds) - balance between security and performance
- **One-Way Function**: Cannot reverse the hash to get the password
- **Constant-Time Comparison**: Prevents timing attacks

**Password Requirements** (enforced in Domain):
- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one digit
- At least one special character

---

### 2. JWT Token Security

**Algorithm**: HMAC SHA-256 (HS256)

**Access Token Configuration**:
```json
{
  "JwtSettings": {
    "Secret": "[256-bit or larger random secret]",
    "Issuer": "Collectia.AIDD.Api",
    "Audience": "Collectia.AIDD.Clients",
    "ExpirationMinutes": 15
  }
}
```

**Token Structure**:
```json
{
  "sub": "749832db-1c46-4fb7-8a73-fe54c6d987b1",  // User ID
  "email": "john.doe@example.com",
  "role": "User",
  "nbf": 1738528000,   // Not Before
  "exp": 1738528900,   // Expiration (15 minutes)
  "iat": 1738528000    // Issued At
}
```

**Security Features**:
- **Short Lifetime**: 15 minutes reduces exposure window
- **Signature Verification**: HMAC ensures token integrity
- **Claims-Based**: Contains user identity and role for authorization
- **Stateless**: No server-side session storage required

---

### 3. Refresh Token Security

**Generation**:
```csharp
public string GenerateRefreshToken()
{
    var randomBytes = RandomNumberGenerator.GetBytes(64);  // 512 bits
    return Convert.ToBase64String(randomBytes);
}
```

**Security Features**:
- **Cryptographically Random**: Uses `RandomNumberGenerator` (not `Random`)
- **Long Token**: 64 bytes (512 bits) encoded as Base64
- **Database Storage**: Tokens stored in database for validation
- **Single Use**: Revoked immediately after use (token rotation)
- **Expiration**: 7 days lifetime
- **Revocation**: Can be manually revoked (logout)

**Token Rotation**:
```
Old Refresh Token  ────────>  Refresh Endpoint
                               │
                               ├─> Validate old token
                               ├─> Generate new access token
                               ├─> Generate new refresh token
                               ├─> Revoke old refresh token
                               └─> Return new tokens
```

**Benefits**:
- Prevents token replay attacks
- Limits damage if token is stolen
- Enables detection of token theft (reuse of revoked token)

---

### 4. Account Lockout Protection

**Business Rules**:
- **Threshold**: 5 failed login attempts
- **Lockout Duration**: 30 minutes
- **Auto-Unlock**: Time-based (no manual intervention needed)
- **Counter Reset**: On successful login

**Implementation**:
```csharp
public Result RecordFailedLogin()
{
    FailedLoginAttempts++;
    UpdatedAt = DateTime.UtcNow;

    if (FailedLoginAttempts >= MaxFailedLoginAttempts)
    {
        IsLocked = true;
        LockedUntil = DateTime.UtcNow.Add(LockoutDuration);
        return Result.Failure(
            "Account locked due to too many failed login attempts. " +
            "Try again after 30 minutes");
    }

    return Result.Success();
}

public bool IsCurrentlyLocked => 
    IsLocked && LockedUntil.HasValue && DateTime.UtcNow < LockedUntil.Value;
```

**Benefits**:
- Prevents brute force attacks
- Time-based unlock (no support ticket needed)
- User-specific lockout (doesn't affect other users)
- Clear error messages for user experience

---

## Performance Considerations

### 1. Database Indexing

**Critical Indexes**:
- `Users.Email` (Unique): Fast email lookups for login
- `RefreshTokens.Token` (Unique): Fast token validation
- `RefreshTokens.UserId`: Fast user token lookups
- `RefreshTokens.ExpiresAt`: Efficient cleanup queries

**Query Optimization**:
```csharp
// Use AsNoTracking for read-only queries
public async Task<User?> GetByEmailAsync(string email)
{
    return await _context.Users
        .AsNoTracking()  // No change tracking needed
        .FirstOrDefaultAsync(u => u.Email.Value == email);
}
```

---

### 2. BCrypt Performance

**Trade-off**: Security vs. Performance
- **Work Factor 12**: ~200-300ms per hash on modern hardware
- **Acceptable for Authentication**: Login is infrequent, security is paramount
- **Scaling**: Can handle thousands of logins per minute with proper infrastructure

**Optimization**:
```csharp
// Hash passwords asynchronously in background
public async Task<string> HashAsync(string password)
{
    return await Task.Run(() => BCrypt.Net.BCrypt.HashPassword(password, WorkFactor));
}
```

---

### 3. Token Generation

**JWT Generation**: ~1-2ms (in-memory operation)
**Refresh Token Generation**: <1ms (random byte generation)

**Optimization**: 
- Token generation is synchronous and fast
- No need for caching or async operations

---

### 4. Database Connection Pooling

**Configuration** (appsettings.json):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=...;Min Pool Size=10;Max Pool Size=100;"
  }
}
```

**Benefits**:
- Reuses database connections
- Reduces connection overhead
- Handles concurrent requests efficiently

---

## Testing Strategy

### 1. Unit Tests (`Collectia.AIDD.UnitTests`)

**Domain Tests**:
```csharp
[Fact]
public void User_RecordFailedLogin_ShouldLockAfter5Attempts()
{
    // Arrange
    var user = User.Create(...);
    
    // Act
    for (int i = 0; i < 5; i++)
        user.RecordFailedLogin();
    
    // Assert
    Assert.True(user.IsLocked);
    Assert.NotNull(user.LockedUntil);
    Assert.Equal(5, user.FailedLoginAttempts);
}
```

**Application Tests** (Command Handlers):
```csharp
[Fact]
public async Task LoginCommandHandler_WithValidCredentials_ShouldReturnSuccess()
{
    // Arrange
    var mockUserRepo = new Mock<IUserRepository>();
    var mockPasswordHasher = new Mock<IPasswordHasher>();
    // ... setup mocks
    
    var handler = new LoginCommandHandler(mockUserRepo.Object, ...);
    var command = new LoginCommand { Email = "test@example.com", Password = "password" };
    
    // Act
    var result = await handler.Handle(command, CancellationToken.None);
    
    // Assert
    Assert.True(result.IsSuccess);
    Assert.NotNull(result.Value.AccessToken);
}
```

---

### 2. Integration Tests (`Collectia.AIDD.IntegrationTests`)

**API Tests**:
```csharp
[Fact]
public async Task Register_WithValidData_ShouldReturn201Created()
{
    // Arrange
    var client = _factory.CreateClient();
    var request = new RegisterRequest
    {
        Email = "test@example.com",
        Password = "SecureP@ss123",
        FirstName = "Test",
        LastName = "User"
    };
    
    // Act
    var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);
    
    // Assert
    Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    var result = await response.Content.ReadFromJsonAsync<AuthenticationResponse>();
    Assert.NotNull(result.AccessToken);
}
```

**Database Tests**:
```csharp
[Fact]
public async Task UserRepository_GetByEmail_ShouldReturnUser()
{
    // Arrange
    using var context = CreateDbContext();
    var repository = new UserRepository(context);
    
    // Act
    var user = await repository.GetByEmailAsync("john@example.com");
    
    // Assert
    Assert.NotNull(user);
    Assert.Equal("john@example.com", user.Email.Value);
}
```

---

## Configuration

### JWT Settings (appsettings.json)

```json
{
  "JwtSettings": {
    "Secret": "your-256-bit-or-larger-secret-key-here-use-environment-variables-in-production",
    "Issuer": "Collectia.AIDD.Api",
    "Audience": "Collectia.AIDD.Clients",
    "ExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  }
}
```

**Production Best Practices**:
- Store `Secret` in environment variables or Azure Key Vault
- Use different secrets per environment (dev, staging, prod)
- Rotate secrets periodically
- Minimum 256-bit (32 characters) secret key

---

### Database Connection

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=MeetingRoomBooking;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

## Future Enhancements

### Potential Improvements

1. **Access Token Blacklist**
   - Immediate token revocation on logout
   - Redis cache for blacklisted tokens
   - Check blacklist in JWT middleware

2. **Multi-Factor Authentication (2FA)**
   - TOTP (Time-based One-Time Password)
   - SMS/Email verification codes
   - Backup codes

3. **OAuth2/OpenID Connect**
   - Social login (Google, Microsoft, etc.)
   - Standard OAuth2 flows
   - Identity provider integration

4. **Rate Limiting**
   - Per-endpoint rate limits
   - IP-based throttling
   - Distributed rate limiting (Redis)

5. **Session Management**
   - View all active sessions
   - Revoke specific sessions
   - Device fingerprinting

6. **Audit Logging**
   - Track all authentication events
   - Store in separate audit database
   - Compliance reporting

7. **Password Policy**
   - Configurable password requirements
   - Password history (prevent reuse)
   - Password expiration

---

## Deployment Considerations

### Environment Variables

```bash
# Production environment variables
ASPNETCORE_ENVIRONMENT=Production
JWT_SECRET=<strong-random-secret>
CONNECTION_STRING=<encrypted-connection-string>
```

### Docker Support

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Collectia.AIDD.Api.dll"]
```

---

## Documentation Links

- **API Reference**: [Authentication API Documentation](../api/authentication-api.md)
- **User Guide**: [Authentication User Guide](../guides/authentication-guide.md)
- **Clean Architecture**: [.github/copilot-instructions.md](../../.github/copilot-instructions.md)

---

**Document Version**: 1.0  
**Last Updated**: February 2, 2026  
**Authors**: Technical Architecture Team
