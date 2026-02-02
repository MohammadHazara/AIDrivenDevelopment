# Implementation Plan: User Authentication

**Date**: February 2, 2026
**Status**: Draft
**Architect**: GitHub Copilot
**Estimated Effort**: 16-20 hours

## 1. Overview

### Feature Description
Implement a secure user authentication system for the Meeting Room Booking System API using JWT (JSON Web Tokens). This feature will enable users to register, login, and access protected endpoints based on their roles.

### Business Value
- Secure access to the system
- User identity management
- Role-based access control (Admin, Manager, User)
- Audit trail for bookings and user actions
- Compliance with security standards

### Affected Modules
- ✅ Domain (User aggregate, authentication value objects)
- ✅ Application (Authentication use cases, validators)
- ✅ Infrastructure (Identity implementation, JWT services)
- ✅ API (Authentication endpoints, middleware)
- ✅ Contracts (Authentication request/response models)

---

## 2. Architecture Decisions

### 2.1 Authentication Strategy
- **JWT Bearer Tokens**: Stateless authentication using JWT tokens
- **Refresh Tokens**: Long-lived tokens for obtaining new access tokens without re-authentication
- **Token Storage**: Refresh tokens stored in database, access tokens client-side only
- **Password Hashing**: BCrypt or ASP.NET Core Identity's PasswordHasher

### 2.2 Authorization Strategy
- **Role-Based Access Control (RBAC)**: Three roles - Admin, Manager, User
  - **Admin**: Full system access, user management, room management
  - **Manager**: Can manage rooms, view all bookings
  - **User**: Can create/manage own bookings, view available rooms
- **Claim-Based Policies**: Fine-grained permissions for specific actions
- **Resource-Based Authorization**: Users can only modify their own bookings

### 2.3 Design Patterns
1. **Result Pattern**: For authentication operations that can fail
2. **Repository Pattern**: For user and refresh token persistence
3. **Service Layer**: Authentication service in Infrastructure
4. **Value Objects**: Email, Password (hashed), RefreshToken
5. **Domain Events**: UserRegistered, UserLoggedIn, UserLoggedOut

### 2.4 Security Considerations
- Password complexity requirements (min 8 chars, uppercase, lowercase, digit, special char)
- Account lockout after failed login attempts
- Refresh token rotation on use
- Secure token generation using cryptographic RNG
- Email verification (optional, can be added later)
- HTTPS only in production

---

## 3. Requirements

### Functional Requirements
- [x] User registration with email and password
- [x] User login with credentials
- [x] JWT access token generation (short-lived: 15 minutes)
- [x] Refresh token generation (long-lived: 7 days)
- [x] Token refresh endpoint
- [x] User logout (invalidate refresh token)
- [x] Role assignment during registration
- [x] Get current user profile
- [x] Password validation
- [x] Account lockout after 5 failed attempts

### Non-Functional Requirements
- [x] Performance: Login response < 500ms
- [x] Security: Passwords hashed with BCrypt (cost factor 12)
- [x] Security: Tokens signed with HS256 algorithm
- [x] Scalability: Stateless authentication for horizontal scaling
- [x] Auditability: Log authentication events
- [x] Testability: 80%+ code coverage

---

## 4. Implementation Steps

### 4.1 Domain Layer

**Files to Create**:
- `src/Collectia.AIDD.Domain/Entities/User.cs`
- `src/Collectia.AIDD.Domain/Entities/RefreshToken.cs`
- `src/Collectia.AIDD.Domain/ValueObjects/Email.cs`
- `src/Collectia.AIDD.Domain/ValueObjects/HashedPassword.cs`
- `src/Collectia.AIDD.Domain/ValueObjects/UserRole.cs`
- `src/Collectia.AIDD.Domain/Events/UserRegisteredEvent.cs`
- `src/Collectia.AIDD.Domain/Events/UserLoggedInEvent.cs`
- `src/Collectia.AIDD.Domain/Exceptions/InvalidCredentialsException.cs`
- `src/Collectia.AIDD.Domain/Exceptions/AccountLockedException.cs`

**Tasks**:
1. [ ] Create `User` aggregate root with:
   - Properties: Id, Email, PasswordHash, FirstName, LastName, Role, IsLocked, FailedLoginAttempts, CreatedAt, UpdatedAt
   - Methods: Create(), UpdateProfile(), RecordFailedLogin(), ResetFailedLoginAttempts(), LockAccount()
   - Business rules: Email uniqueness, password complexity, lockout after 5 failed attempts
2. [ ] Create `RefreshToken` entity with:
   - Properties: Id, UserId, Token, ExpiresAt, CreatedAt, RevokedAt, IsExpired, IsRevoked
   - Methods: Create(), Revoke(), IsValid()
3. [ ] Create `Email` value object with validation
4. [ ] Create `HashedPassword` value object (immutable, no plain text)
5. [ ] Create `UserRole` enum: Admin, Manager, User
6. [ ] Create domain events: UserRegisteredEvent, UserLoggedInEvent
7. [ ] Create custom exceptions: InvalidCredentialsException, AccountLockedException, InvalidEmailException

**Example: User Entity Structure**
```csharp
public class User
{
    public Guid Id { get; private set; }
    public Email Email { get; private set; }
    public HashedPassword PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public UserRole Role { get; private set; }
    public bool IsLocked { get; private set; }
    public int FailedLoginAttempts { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    
    public static Result<User> Create(Email email, string firstName, string lastName, UserRole role);
    public void RecordFailedLogin();
    public void ResetFailedLoginAttempts();
    public Result LockAccount();
    public Result UpdateProfile(string firstName, string lastName);
}
```

---

### 4.2 Application Layer

**Files to Create**:
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/RegisterUserCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/RegisterUserCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/LoginCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/LoginCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/RefreshTokenCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/RefreshTokenCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/LogoutCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Commands/LogoutCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Queries/GetCurrentUserQuery.cs`
- `src/Collectia.AIDD.Application/UseCases/Authentication/Queries/GetCurrentUserQueryHandler.cs`
- `src/Collectia.AIDD.Application/DTOs/AuthenticationResultDto.cs`
- `src/Collectia.AIDD.Application/DTOs/UserDto.cs`
- `src/Collectia.AIDD.Application/Validators/RegisterUserValidator.cs`
- `src/Collectia.AIDD.Application/Validators/LoginValidator.cs`
- `src/Collectia.AIDD.Application/Interfaces/Services/IAuthenticationService.cs`
- `src/Collectia.AIDD.Application/Interfaces/Services/ITokenService.cs`
- `src/Collectia.AIDD.Application/Interfaces/Services/IPasswordHasher.cs`
- `src/Collectia.AIDD.Application/Interfaces/Repositories/IUserRepository.cs`
- `src/Collectia.AIDD.Application/Interfaces/Repositories/IRefreshTokenRepository.cs`

**Tasks**:
1. [ ] Create `RegisterUserCommand` and handler:
   - Input: Email, Password, FirstName, LastName, Role
   - Logic: Validate email uniqueness, hash password, create user entity, save to DB
   - Output: Result<AuthenticationResultDto> (tokens + user info)
2. [ ] Create `LoginCommand` and handler:
   - Input: Email, Password
   - Logic: Find user, verify password, check lockout, generate tokens, record login
   - Output: Result<AuthenticationResultDto>
3. [ ] Create `RefreshTokenCommand` and handler:
   - Input: RefreshToken
   - Logic: Validate token, generate new access token, rotate refresh token
   - Output: Result<AuthenticationResultDto>
4. [ ] Create `LogoutCommand` and handler:
   - Input: UserId, RefreshToken
   - Logic: Revoke refresh token
   - Output: Result
5. [ ] Create `GetCurrentUserQuery` and handler:
   - Input: UserId
   - Output: Result<UserDto>
6. [ ] Create DTOs:
   - `AuthenticationResultDto`: AccessToken, RefreshToken, ExpiresIn, User
   - `UserDto`: Id, Email, FirstName, LastName, Role
7. [ ] Create validators:
   - `RegisterUserValidator`: Email format, password strength, required fields
   - `LoginValidator`: Email format, password not empty
8. [ ] Define service interfaces:
   - `IAuthenticationService`: Register, Login, RefreshToken, Logout
   - `ITokenService`: GenerateAccessToken, GenerateRefreshToken, ValidateToken
   - `IPasswordHasher`: Hash, Verify
9. [ ] Define repository interfaces:
   - `IUserRepository`: GetById, GetByEmail, Add, Update, ExistsByEmail
   - `IRefreshTokenRepository`: GetByToken, Add, Update, RevokeAllForUser

**Example: LoginCommandHandler**
```csharp
public class LoginCommandHandler : IRequestHandler<LoginCommand, Result<AuthenticationResultDto>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<Result<AuthenticationResultDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmail(request.Email);
        if (user == null)
            return Result<AuthenticationResultDto>.Failure("Invalid credentials");
        
        if (user.IsLocked)
            return Result<AuthenticationResultDto>.Failure("Account is locked");
        
        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            user.RecordFailedLogin();
            if (user.FailedLoginAttempts >= 5)
                user.LockAccount();
            
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result<AuthenticationResultDto>.Failure("Invalid credentials");
        }
        
        user.ResetFailedLoginAttempts();
        
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshToken = _tokenService.GenerateRefreshToken();
        
        var refreshTokenEntity = RefreshToken.Create(user.Id, refreshToken, DateTime.UtcNow.AddDays(7));
        await _refreshTokenRepository.Add(refreshTokenEntity);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result<AuthenticationResultDto>.Success(new AuthenticationResultDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            ExpiresIn = 900, // 15 minutes
            User = MapToDto(user)
        });
    }
}
```

---

### 4.3 Infrastructure Layer

**Files to Create**:
- `src/Collectia.AIDD.Infrastructure/Persistence/Repositories/UserRepository.cs`
- `src/Collectia.AIDD.Infrastructure/Persistence/Repositories/RefreshTokenRepository.cs`
- `src/Collectia.AIDD.Infrastructure/Persistence/Configurations/UserConfiguration.cs`
- `src/Collectia.AIDD.Infrastructure/Persistence/Configurations/RefreshTokenConfiguration.cs`
- `src/Collectia.AIDD.Infrastructure/Services/TokenService.cs`
- `src/Collectia.AIDD.Infrastructure/Services/PasswordHasherService.cs`
- `src/Collectia.AIDD.Infrastructure/Services/AuthenticationService.cs`

**Files to Modify**:
- `src/Collectia.AIDD.Infrastructure/Persistence/ApplicationDbContext.cs` (add DbSets)
- `src/Collectia.AIDD.Infrastructure/DependencyInjection.cs` (register services)

**Tasks**:
1. [ ] Implement `UserRepository`:
   - GetById, GetByEmail, Add, Update, ExistsByEmail
   - Include proper EF Core queries with AsNoTracking for reads
2. [ ] Implement `RefreshTokenRepository`:
   - GetByToken, Add, Update, RevokeAllForUser
3. [ ] Add EF Core entity configurations:
   - `UserConfiguration`: Map Email and HashedPassword value objects, unique index on Email
   - `RefreshTokenConfiguration`: Foreign key to User, index on Token
4. [ ] Implement `TokenService`:
   - GenerateAccessToken: Create JWT with claims (UserId, Email, Role)
   - GenerateRefreshToken: Generate cryptographically secure random token
   - ValidateToken: Validate JWT signature and expiration
5. [ ] Implement `PasswordHasherService`:
   - Hash: Use BCrypt with cost factor 12
   - Verify: Compare plain text password with hash
6. [ ] Implement `AuthenticationService`: Orchestrate authentication workflows
7. [ ] Add DbSets to ApplicationDbContext:
   - DbSet<User> Users
   - DbSet<RefreshToken> RefreshTokens
8. [ ] Register services in DI container:
   - Repositories (Scoped)
   - Services (Scoped)
   - JWT configuration from appsettings.json

**Example: TokenService**
```csharp
public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;
    
    public string GenerateAccessToken(User user)
    {
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email.Value),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(15),
            signingCredentials: credentials);
        
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
    public string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }
}
```

---

### 4.4 API Layer

**Files to Create**:
- `src/Collectia.AIDD.Api/Controllers/V1/AuthenticationController.cs`
- `src/Collectia.AIDD.Api/Middleware/JwtMiddleware.cs`
- `src/Collectia.AIDD.Api/Extensions/ClaimsPrincipalExtensions.cs`
- `src/Collectia.AIDD.Contracts/Requests/Authentication/RegisterRequest.cs`
- `src/Collectia.AIDD.Contracts/Requests/Authentication/LoginRequest.cs`
- `src/Collectia.AIDD.Contracts/Requests/Authentication/RefreshTokenRequest.cs`
- `src/Collectia.AIDD.Contracts/Responses/Authentication/AuthenticationResponse.cs`
- `src/Collectia.AIDD.Contracts/Responses/Authentication/UserResponse.cs`

**Files to Modify**:
- `src/Collectia.AIDD.Api/Program.cs` (configure JWT authentication)
- `src/Collectia.AIDD.Api/Controllers/V1/BookingsController.cs` (add [Authorize] attributes)
- `src/Collectia.AIDD.Api/Controllers/V1/RoomsController.cs` (add [Authorize] attributes)

**Tasks**:
1. [ ] Create `AuthenticationController` with endpoints:
   - POST /api/v1/auth/register
   - POST /api/v1/auth/login
   - POST /api/v1/auth/refresh
   - POST /api/v1/auth/logout
   - GET /api/v1/auth/me
2. [ ] Create request models:
   - `RegisterRequest`: Email, Password, FirstName, LastName
   - `LoginRequest`: Email, Password
   - `RefreshTokenRequest`: RefreshToken
3. [ ] Create response models:
   - `AuthenticationResponse`: AccessToken, RefreshToken, ExpiresIn, User
   - `UserResponse`: Id, Email, FirstName, LastName, Role
4. [ ] Configure JWT authentication in Program.cs:
   - Add Authentication middleware
   - Configure JWT Bearer options
   - Set token validation parameters
5. [ ] Create ClaimsPrincipalExtensions:
   - GetUserId(): Extract user ID from claims
   - GetUserRole(): Extract role from claims
6. [ ] Add [Authorize] attributes to protected endpoints:
   - Bookings controller: All endpoints require authentication
   - Rooms controller: POST/PUT/DELETE require Admin or Manager role
7. [ ] Update Swagger configuration to support JWT:
   - Add security definition
   - Add security requirement

**Example: AuthenticationController**
```csharp
[ApiController]
[Route("api/v1/auth")]
public class AuthenticationController : ControllerBase
{
    private readonly IMediator _mediator;
    
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var command = new RegisterUserCommand
        {
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Role = UserRole.User
        };
        
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
            return BadRequest(new ErrorResponse { Message = result.Error });
        
        return CreatedAtAction(nameof(GetCurrentUser), null, MapToResponse(result.Value));
    }
    
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthenticationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var command = new LoginCommand
        {
            Email = request.Email,
            Password = request.Password
        };
        
        var result = await _mediator.Send(command);
        
        if (result.IsFailure)
            return Unauthorized(new ErrorResponse { Message = result.Error });
        
        return Ok(MapToResponse(result.Value));
    }
    
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCurrentUser()
    {
        var userId = User.GetUserId();
        var query = new GetCurrentUserQuery { UserId = userId };
        var result = await _mediator.Send(query);
        
        return Ok(MapToResponse(result.Value));
    }
}
```

---

### 4.5 Tests

**Files to Create**:

**Unit Tests**:
- `tests/Collectia.AIDD.UnitTests/Domain/Entities/UserTests.cs`
- `tests/Collectia.AIDD.UnitTests/Domain/Entities/RefreshTokenTests.cs`
- `tests/Collectia.AIDD.UnitTests/Domain/ValueObjects/EmailTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/RegisterUserCommandHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/LoginCommandHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/Validators/RegisterUserValidatorTests.cs`
- `tests/Collectia.AIDD.UnitTests/Infrastructure/Services/TokenServiceTests.cs`
- `tests/Collectia.AIDD.UnitTests/Infrastructure/Services/PasswordHasherServiceTests.cs`

**Integration Tests**:
- `tests/Collectia.AIDD.IntegrationTests/Api/AuthenticationControllerTests.cs`
- `tests/Collectia.AIDD.IntegrationTests/Api/AuthorizedEndpointsTests.cs`
- `tests/Collectia.AIDD.IntegrationTests/Infrastructure/UserRepositoryTests.cs`

**Tasks**:
1. [ ] Write domain unit tests:
   - User entity creation and business rules
   - Password validation
   - Account lockout logic
   - RefreshToken validation
2. [ ] Write application unit tests:
   - RegisterUserCommandHandler success and failure cases
   - LoginCommandHandler with valid/invalid credentials
   - LoginCommandHandler account lockout scenarios
   - RefreshTokenCommandHandler token rotation
   - Validators with various inputs
3. [ ] Write infrastructure unit tests:
   - TokenService generates valid JWTs
   - TokenService validates tokens correctly
   - PasswordHasher hashes and verifies passwords
4. [ ] Write API integration tests:
   - POST /register creates user and returns tokens
   - POST /login with valid credentials returns tokens
   - POST /login with invalid credentials returns 401
   - POST /login with locked account returns 401
   - POST /refresh with valid token returns new tokens
   - POST /logout revokes refresh token
   - GET /me with valid token returns user profile
   - Protected endpoints reject unauthenticated requests
   - Protected endpoints enforce role-based authorization

**Example: LoginCommandHandlerTests**
```csharp
public class LoginCommandHandlerTests
{
    [Fact]
    public async Task Handle_ValidCredentials_ReturnsSuccessWithTokens()
    {
        // Arrange
        var user = CreateTestUser();
        var mockUserRepo = CreateMockUserRepository(user);
        var mockPasswordHasher = CreateMockPasswordHasher(true);
        var handler = CreateHandler(mockUserRepo, mockPasswordHasher);
        
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "ValidPassword123!"
        };
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Value.AccessToken);
        Assert.NotNull(result.Value.RefreshToken);
        Assert.Equal(0, user.FailedLoginAttempts);
    }
    
    [Fact]
    public async Task Handle_InvalidPassword_IncrementsFailedAttempts()
    {
        // Arrange
        var user = CreateTestUser();
        var mockUserRepo = CreateMockUserRepository(user);
        var mockPasswordHasher = CreateMockPasswordHasher(false);
        var handler = CreateHandler(mockUserRepo, mockPasswordHasher);
        
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal(1, user.FailedLoginAttempts);
    }
    
    [Fact]
    public async Task Handle_FifthFailedAttempt_LocksAccount()
    {
        // Arrange
        var user = CreateTestUser();
        user.FailedLoginAttempts = 4;
        var mockUserRepo = CreateMockUserRepository(user);
        var mockPasswordHasher = CreateMockPasswordHasher(false);
        var handler = CreateHandler(mockUserRepo, mockPasswordHasher);
        
        var command = new LoginCommand
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };
        
        // Act
        var result = await handler.Handle(command, CancellationToken.None);
        
        // Assert
        Assert.True(result.IsFailure);
        Assert.True(user.IsLocked);
        Assert.Equal(5, user.FailedLoginAttempts);
    }
}
```

---

## 5. Database Changes

### New Tables

#### Users Table
```sql
CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Role INT NOT NULL, -- 0: User, 1: Manager, 2: Admin
    IsLocked BIT NOT NULL DEFAULT 0,
    FailedLoginAttempts INT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT UK_Users_Email UNIQUE (Email)
);

CREATE INDEX IX_Users_Email ON Users(Email);
```

#### RefreshTokens Table
```sql
CREATE TABLE RefreshTokens (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    UserId UNIQUEIDENTIFIER NOT NULL,
    Token NVARCHAR(500) NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    CreatedAt DATETIME2 NOT NULL,
    RevokedAt DATETIME2 NULL,
    CONSTRAINT FK_RefreshTokens_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT UK_RefreshTokens_Token UNIQUE (Token)
);

CREATE INDEX IX_RefreshTokens_UserId ON RefreshTokens(UserId);
CREATE INDEX IX_RefreshTokens_Token ON RefreshTokens(Token);
```

### Migrations
- **Migration Name**: `AddUserAuthentication`
- **Up Operations**: Create Users and RefreshTokens tables with indexes
- **Down Operations**: Drop RefreshTokens and Users tables

### Seed Data
```csharp
// Seed default admin user
var adminUser = User.Create(
    new Email("admin@collectia.com"),
    "Admin",
    "User",
    UserRole.Admin
);
adminUser.PasswordHash = _passwordHasher.Hash("Admin123!");
modelBuilder.Entity<User>().HasData(adminUser);
```

---

## 6. Dependencies

### NuGet Packages

**Infrastructure Project**:
- `Microsoft.AspNetCore.Authentication.JwtBearer` (9.0.0) - JWT authentication
- `BCrypt.Net-Next` (4.0.3) - Password hashing
- `System.IdentityModel.Tokens.Jwt` (7.3.0) - JWT generation/validation

**Application Project**:
- No new packages required (MediatR, FluentValidation already present)

**API Project**:
- No new packages required (Swashbuckle already present)

### Module Dependencies
- **Domain** → None
- **Application** → Domain
- **Infrastructure** → Application, Domain, BCrypt.Net-Next, JWT packages
- **API** → Application, Infrastructure

### Configuration Settings (appsettings.json)
```json
{
  "JwtSettings": {
    "SecretKey": "your-256-bit-secret-key-here-min-32-chars",
    "Issuer": "Collectia.AIDD.Api",
    "Audience": "Collectia.AIDD.Client",
    "AccessTokenExpirationMinutes": 15,
    "RefreshTokenExpirationDays": 7
  },
  "PasswordPolicy": {
    "MinimumLength": 8,
    "RequireUppercase": true,
    "RequireLowercase": true,
    "RequireDigit": true,
    "RequireSpecialCharacter": true
  },
  "AccountLockout": {
    "MaxFailedAttempts": 5,
    "LockoutDurationMinutes": 30
  }
}
```

---

## 7. API Endpoints

### Authentication Endpoints

```
POST   /api/v1/auth/register           # Register new user
POST   /api/v1/auth/login              # Login with credentials
POST   /api/v1/auth/refresh            # Refresh access token
POST   /api/v1/auth/logout             # Logout (revoke refresh token)
GET    /api/v1/auth/me                 # Get current user profile (requires auth)
```

### Request/Response Examples

#### POST /api/v1/auth/register
**Request**:
```json
{
  "email": "john.doe@example.com",
  "password": "SecurePass123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response** (201 Created):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "8f4b2c1d9e3a7f6b5c8d2e1a4b7c9f3e...",
  "expiresIn": 900,
  "user": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

#### POST /api/v1/auth/login
**Request**:
```json
{
  "email": "john.doe@example.com",
  "password": "SecurePass123!"
}
```

**Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "8f4b2c1d9e3a7f6b5c8d2e1a4b7c9f3e...",
  "expiresIn": 900,
  "user": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

**Error Response** (401 Unauthorized):
```json
{
  "message": "Invalid credentials",
  "timestamp": "2026-02-02T10:30:00Z",
  "path": "/api/v1/auth/login"
}
```

#### POST /api/v1/auth/refresh
**Request**:
```json
{
  "refreshToken": "8f4b2c1d9e3a7f6b5c8d2e1a4b7c9f3e..."
}
```

**Response** (200 OK):
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "new-refresh-token-here...",
  "expiresIn": 900,
  "user": {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "email": "john.doe@example.com",
    "firstName": "John",
    "lastName": "Doe",
    "role": "User"
  }
}
```

#### POST /api/v1/auth/logout
**Request**:
```json
{
  "refreshToken": "8f4b2c1d9e3a7f6b5c8d2e1a4b7c9f3e..."
}
```

**Response** (204 No Content)

#### GET /api/v1/auth/me
**Headers**:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

**Response** (200 OK):
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "role": "User"
}
```

---

## 8. Risks & Considerations

### Security Risks
- **Risk**: JWT secret key compromise
  - **Mitigation**: Store in Azure Key Vault or environment variables, never in code
  - **Mitigation**: Rotate keys periodically
- **Risk**: Brute force attacks on login endpoint
  - **Mitigation**: Implement account lockout after 5 failed attempts
  - **Mitigation**: Add rate limiting middleware (e.g., AspNetCoreRateLimit)
- **Risk**: Refresh token theft
  - **Mitigation**: Rotate refresh tokens on each use
  - **Mitigation**: Store refresh tokens securely in database
  - **Mitigation**: Implement token family tracking for anomaly detection
- **Risk**: XSS attacks stealing tokens from local storage
  - **Mitigation**: Document best practices for client apps (use httpOnly cookies if possible)
  - **Mitigation**: Implement CORS policies

### Performance Considerations
- **Database queries**: Index on Email and Token fields for fast lookups
- **Password hashing**: BCrypt is CPU-intensive; consider async processing
- **Token generation**: JWT signing is fast but validate performance under load
- **Refresh token cleanup**: Implement background job to delete expired tokens

### Breaking Changes
- **Existing endpoints**: Adding [Authorize] to BookingsController will break unauthenticated clients
  - **Migration plan**: Release authentication first, then enforce authorization in v2
- **Database schema**: Adding Users table requires migration

### Scalability Considerations
- **Stateless authentication**: JWT enables horizontal scaling
- **Token storage**: Refresh tokens stored in database; consider Redis for high traffic
- **Caching**: Cache user roles/permissions if needed

### Compliance & Audit
- **GDPR**: Store minimal user data, implement data deletion endpoint (future)
- **Logging**: Log all authentication events (login, logout, failed attempts)
- **Audit trail**: Track who created/modified bookings using UserId

---

## 9. Testing Strategy

### Unit Tests

**Domain Layer**:
- [x] User entity creation with valid data succeeds
- [x] User entity creation with invalid email fails
- [x] User RecordFailedLogin increments attempts
- [x] User LockAccount sets IsLocked to true after 5 attempts
- [x] RefreshToken IsExpired returns true for expired tokens
- [x] RefreshToken Revoke sets RevokedAt timestamp
- [x] Email value object validates format
- [x] HashedPassword cannot be created with plain text

**Application Layer**:
- [x] RegisterUserCommandHandler creates user successfully
- [x] RegisterUserCommandHandler fails if email already exists
- [x] RegisterUserCommandHandler hashes password before saving
- [x] LoginCommandHandler returns tokens for valid credentials
- [x] LoginCommandHandler increments failed attempts for invalid password
- [x] LoginCommandHandler locks account after 5 failed attempts
- [x] LoginCommandHandler resets failed attempts on successful login
- [x] RefreshTokenCommandHandler generates new access token
- [x] RefreshTokenCommandHandler rotates refresh token
- [x] RefreshTokenCommandHandler fails for expired token
- [x] RegisterUserValidator validates email format
- [x] RegisterUserValidator validates password strength

**Infrastructure Layer**:
- [x] TokenService generates valid JWT with correct claims
- [x] TokenService validates JWT signature
- [x] TokenService rejects expired JWT
- [x] PasswordHasherService hashes passwords with BCrypt
- [x] PasswordHasherService verifies correct password
- [x] PasswordHasherService rejects incorrect password

### Integration Tests

**API Layer**:
- [x] POST /register creates user in database
- [x] POST /register returns 201 with tokens
- [x] POST /register returns 400 for duplicate email
- [x] POST /register returns 400 for weak password
- [x] POST /login returns 200 with tokens for valid credentials
- [x] POST /login returns 401 for invalid credentials
- [x] POST /login returns 401 for locked account
- [x] POST /login locks account after 5 failed attempts
- [x] POST /refresh returns new tokens for valid refresh token
- [x] POST /refresh returns 401 for expired token
- [x] POST /logout revokes refresh token
- [x] GET /me returns user profile with valid JWT
- [x] GET /me returns 401 without JWT
- [x] Protected endpoints reject requests without JWT
- [x] Admin-only endpoints reject non-admin users

**Repository Layer**:
- [x] UserRepository GetByEmail returns user
- [x] UserRepository ExistsByEmail returns true for existing email
- [x] RefreshTokenRepository GetByToken returns token

### Edge Cases
- [x] Login with email in different case (should be case-insensitive)
- [x] Multiple concurrent login attempts
- [x] Refresh token reuse detection
- [x] Clock skew handling for token expiration
- [x] Very long passwords (1000+ chars)
- [x] SQL injection attempts in email/password fields
- [x] Malformed JWT tokens

### Performance Tests
- [x] 100 concurrent login requests complete in < 5 seconds
- [x] Token generation takes < 50ms
- [x] Password hashing takes < 200ms

---

## 10. Acceptance Criteria

### Functional Criteria
- [x] User can register with email, password, first name, last name
- [x] User receives access token and refresh token on successful registration
- [x] User can login with email and password
- [x] User receives access token and refresh token on successful login
- [x] User cannot login with incorrect password
- [x] User account is locked after 5 failed login attempts
- [x] User can refresh access token using refresh token
- [x] Refresh token is rotated on each refresh
- [x] User can logout and refresh token is revoked
- [x] Authenticated user can access GET /api/v1/auth/me
- [x] Unauthenticated user cannot access protected endpoints
- [x] Admin user can access admin-only endpoints
- [x] Regular user cannot access admin-only endpoints

### Non-Functional Criteria
- [x] All passwords are hashed with BCrypt (cost factor 12)
- [x] JWT tokens are signed with HS256 algorithm
- [x] Access tokens expire after 15 minutes
- [x] Refresh tokens expire after 7 days
- [x] Login response time < 500ms
- [x] All authentication events are logged
- [x] Unit test coverage > 80%
- [x] Integration test coverage for all endpoints
- [x] Swagger documentation includes JWT authentication

### Security Criteria
- [x] Passwords meet complexity requirements (8+ chars, uppercase, lowercase, digit, special char)
- [x] JWT secret key stored in configuration (not hardcoded)
- [x] Refresh tokens stored in database (not in JWT)
- [x] Account lockout prevents brute force attacks
- [x] Email addresses are unique and case-insensitive
- [x] No sensitive data in JWT claims (no password, no sensitive PII)

---

## 11. Rollout Plan

### Phase 1: Foundation (Days 1-2)
1. Create feature branch: `feature/user-authentication`
2. Implement Domain layer:
   - User entity, RefreshToken entity
   - Value objects: Email, HashedPassword, UserRole
   - Domain events and exceptions
3. Write domain unit tests

### Phase 2: Application Logic (Days 3-5)
4. Implement Application layer:
   - Commands: RegisterUser, Login, RefreshToken, Logout
   - Queries: GetCurrentUser
   - Command handlers with business logic
   - DTOs and validators
   - Interface definitions
5. Write application unit tests

### Phase 3: Infrastructure (Days 6-8)
6. Implement Infrastructure layer:
   - Repositories: UserRepository, RefreshTokenRepository
   - Services: TokenService, PasswordHasherService
   - EF Core configurations
   - Database migration
7. Register services in DI container
8. Write infrastructure unit tests

### Phase 4: API Endpoints (Days 9-11)
9. Implement API layer:
   - AuthenticationController with all endpoints
   - Request/response models
   - JWT authentication configuration in Program.cs
   - Swagger configuration for JWT
10. Add [Authorize] attributes to existing controllers
11. Write API integration tests

### Phase 5: Testing & Documentation (Days 12-13)
12. Write integration tests for authentication flow
13. Test protected endpoints with various roles
14. Update API documentation (Swagger)
15. Update architectural documentation
16. Performance testing

### Phase 6: Code Review & Merge (Days 14-15)
17. Code review by team
18. Address feedback
19. Final testing
20. Merge to main branch

### Phase 7: Deployment & Monitoring (Days 16)
21. Deploy to staging environment
22. Run smoke tests
23. Monitor authentication metrics
24. Deploy to production
25. Monitor logs for errors

---

## 12. Follow-up Tasks

### Immediate Follow-ups (Within Sprint)
- [x] Update Swagger UI to include "Authorize" button
- [x] Add example JWT token to API documentation
- [x] Create user guide for authentication flow
- [x] Update postman collection with authentication examples

### Future Enhancements (Next Sprint)
- [ ] Email verification on registration
- [ ] Forgot password / password reset flow
- [ ] Two-factor authentication (2FA)
- [ ] OAuth2 integration (Google, Microsoft)
- [ ] User profile picture upload
- [ ] Account self-service (change password, delete account)
- [ ] Admin panel for user management
- [ ] Rate limiting on authentication endpoints
- [ ] CAPTCHA on login after multiple failed attempts
- [ ] Session management (revoke all sessions)
- [ ] Audit log for authentication events
- [ ] Export user data (GDPR compliance)

### Monitoring & Observability
- [ ] Set up Application Insights for authentication metrics
- [ ] Create alerts for failed login spikes
- [ ] Dashboard for authentication analytics
- [ ] Track token refresh rate

---

## 13. Success Metrics

### Technical Metrics
- Unit test coverage: Target 85%+
- Integration test coverage: All authentication endpoints
- Login endpoint response time: < 500ms (p95)
- Zero SQL injection vulnerabilities
- Zero plaintext password storage

### Business Metrics
- Successful registration rate: > 95%
- Successful login rate: > 98%
- Account lockout rate: < 2%
- Token refresh success rate: > 99%

### User Experience Metrics
- Time to first successful login: < 2 minutes
- Authentication error rate: < 1%
- Unauthorized access attempts blocked: 100%

---

## 14. Conclusion

This implementation plan provides a comprehensive roadmap for implementing secure, scalable user authentication in the Meeting Room Booking System API. The plan follows Clean Architecture principles, ensures proper separation of concerns, and prioritizes security throughout.

### Key Highlights:
✅ JWT-based stateless authentication for scalability
✅ Refresh token rotation for enhanced security
✅ Account lockout protection against brute force
✅ Role-based access control (Admin, Manager, User)
✅ Comprehensive test coverage
✅ Clear separation of concerns across layers
✅ Production-ready security measures

### Estimated Timeline: 16-20 hours (2-3 weeks at 8 hours/week)

---

**Next Steps**: Review this plan with the team, get approval, and proceed to implementation phase.

---

✅ **Implementation plan complete and ready for review!**

**To proceed**: Say **"Switch to Developer Agent and implement the plan"** when ready to start development.
