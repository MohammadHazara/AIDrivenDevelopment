# User Management Module - Technical Architecture Documentation

**Version**: 1.0  
**Date**: February 2, 2026  
**Author**: GitHub Copilot (Documentation Agent)  
**Status**: ✅ Implementation Complete

---

## 📋 Table of Contents

1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Domain Model](#domain-model)
4. [Application Layer](#application-layer)
5. [API Endpoints](#api-endpoints)
6. [Database Schema](#database-schema)
7. [Security & Authorization](#security--authorization)
8. [Data Flow Examples](#data-flow-examples)
9. [Error Handling](#error-handling)
10. [Performance Considerations](#performance-considerations)

---

## 📖 Overview

### Purpose
The User Management Module provides comprehensive CRUD operations and administrative capabilities for managing users within the Meeting Room Booking System. It extends the authentication infrastructure with self-service profile management and administrative user control.

### Business Value
- **User Autonomy**: Users can manage their own profiles and credentials
- **Administrative Control**: Admins have full user lifecycle management capabilities
- **User Discovery**: Managers can search and assign users to bookings
- **Audit Trail**: Track user status changes and deactivations
- **Role Management**: Flexible role assignment and permission control

### Key Features
✅ User profile management (self-service)  
✅ Password change with validation  
✅ User search and filtering  
✅ Paginated user listings  
✅ Role management (Admin, Manager, User)  
✅ Account activation/deactivation  
✅ Admin protection (cannot deactivate last admin)  
✅ Audit trail for deactivations  

---

## 🏗️ Architecture

### Clean Architecture Layers

```
┌────────────────────────────────────────────────────────┐
│                     API Layer                          │
│  (Controllers, Request/Response Models, Middleware)    │
└────────────────────────────────────────────────────────┘
                          ↓
┌────────────────────────────────────────────────────────┐
│                 Application Layer                      │
│   (Commands, Queries, Handlers, Validators, DTOs)     │
└────────────────────────────────────────────────────────┘
                          ↓
┌────────────────────────────────────────────────────────┐
│                   Domain Layer                         │
│     (Entities, Value Objects, Events, Exceptions)      │
└────────────────────────────────────────────────────────┘
                          ↑
┌────────────────────────────────────────────────────────┐
│              Infrastructure Layer                      │
│  (Repositories, Services, EF Core, External APIs)     │
└────────────────────────────────────────────────────────┘
```

### Architectural Patterns

#### 1. CQRS (Command Query Responsibility Segregation)
**Commands** - Write operations that modify state:
- `UpdateUserProfileCommand`
- `ChangePasswordCommand`
- `UpdateUserCommand`
- `ChangeUserRoleCommand`
- `DeactivateUserCommand`
- `ActivateUserCommand`

**Queries** - Read operations that retrieve data:
- `GetAllUsersQuery`
- `GetUserByIdQuery`
- `SearchUsersQuery`

#### 2. Repository Pattern
Abstracts data access logic behind `IUserRepository` interface with implementations:
- `GetAllAsync()` - Paginated retrieval
- `SearchAsync()` - Advanced filtering
- `CountActiveAdminsAsync()` - Admin count check
- `ExistsAsync()` - Existence validation

#### 3. Result Pattern
Explicit error handling without exceptions:
```csharp
Result<UserDto> result = await handler.Handle(command);
if (result.IsFailure)
    return BadRequest(result.Error);
return Ok(result.Value);
```

#### 4. Domain Events
Decoupled side effects through events:
- `UserProfileUpdatedEvent`
- `UserRoleChangedEvent`
- `UserDeactivatedEvent`
- `UserActivatedEvent`

---

## 🎯 Domain Model

### User Entity Extensions

#### New Properties
```csharp
public class User
{
    // Existing authentication properties...
    public Guid Id { get; private set; }
    public Email Email { get; private set; }
    public HashedPassword PasswordHash { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public UserRole Role { get; private set; }
    
    // User Management properties
    public bool IsActive { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }
    public string? DeactivationReason { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
}
```

#### Domain Methods

**UpdateProfile()**
```csharp
public Result UpdateProfile(string firstName, string lastName)
{
    if (string.IsNullOrWhiteSpace(firstName))
        return Result.Failure("First name is required");
    
    if (string.IsNullOrWhiteSpace(lastName))
        return Result.Failure("Last name is required");
    
    FirstName = firstName.Trim();
    LastName = lastName.Trim();
    UpdatedAt = DateTime.UtcNow;
    
    _domainEvents.Add(new UserProfileUpdatedEvent(Id));
    return Result.Success();
}
```

**ChangeRole()**
```csharp
public Result ChangeRole(UserRole newRole, Guid performedByUserId)
{
    if (Role == newRole)
        return Result.Failure("User already has this role");
    
    var oldRole = Role;
    Role = newRole;
    UpdatedAt = DateTime.UtcNow;
    
    _domainEvents.Add(new UserRoleChangedEvent(
        Id, oldRole, newRole, performedByUserId));
    return Result.Success();
}
```

**Deactivate()**
```csharp
public Result Deactivate(string reason, bool isLastAdmin)
{
    if (isLastAdmin && Role == UserRole.Admin)
        return Result.Failure("Cannot deactivate the last admin");
    
    if (!IsActive)
        return Result.Failure("User is already deactivated");
    
    IsActive = false;
    DeactivatedAt = DateTime.UtcNow;
    DeactivationReason = reason.Trim();
    UpdatedAt = DateTime.UtcNow;
    
    _domainEvents.Add(new UserDeactivatedEvent(Id, reason));
    return Result.Success();
}
```

**Activate()**
```csharp
public Result Activate()
{
    if (IsActive)
        return Result.Failure("User is already active");
    
    IsActive = true;
    DeactivatedAt = null;
    DeactivationReason = null;
    UpdatedAt = DateTime.UtcNow;
    
    _domainEvents.Add(new UserActivatedEvent(Id));
    return Result.Success();
}
```

### Domain Events

#### UserProfileUpdatedEvent
```csharp
public record UserProfileUpdatedEvent(Guid UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
```

#### UserRoleChangedEvent
```csharp
public record UserRoleChangedEvent(
    Guid UserId,
    UserRole OldRole,
    UserRole NewRole,
    Guid PerformedByUserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
```

#### UserDeactivatedEvent
```csharp
public record UserDeactivatedEvent(
    Guid UserId, 
    string Reason) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
```

#### UserActivatedEvent
```csharp
public record UserActivatedEvent(Guid UserId) : IDomainEvent
{
    public DateTime OccurredOn { get; } = DateTime.UtcNow;
}
```

### Domain Exceptions

#### CannotDeactivateLastAdminException
```csharp
public class CannotDeactivateLastAdminException : Exception
{
    public CannotDeactivateLastAdminException()
        : base("Cannot deactivate the last administrator in the system")
    {
    }
}
```

### Business Rules

1. **Profile Updates**
   - First name and last name are required
   - Maximum length: 100 characters each
   - Values are trimmed automatically

2. **Role Changes**
   - Cannot assign same role user already has
   - Role change is audited with performer ID

3. **Deactivation**
   - Cannot deactivate last admin in system
   - Deactivation reason is required (max 500 characters)
   - Already deactivated users cannot be deactivated again
   - Sets `IsActive = false`, records timestamp and reason

4. **Activation**
   - Only deactivated users can be activated
   - Clears deactivation timestamp and reason
   - Sets `IsActive = true`

5. **Password Changes**
   - Current password must be verified
   - New password must meet complexity requirements
   - New password must match confirmation

---

## 💼 Application Layer

### Commands & Handlers

#### 1. UpdateUserProfileCommand (Self-Service)
**Purpose**: Allow users to update their own profile information

**Command**:
```csharp
public record UpdateUserProfileCommand(
    string FirstName,
    string LastName
) : IRequest<Result<UserDto>>;
```

**Handler Logic**:
1. Get current user ID from `ICurrentUserService`
2. Load user from repository
3. Call `user.UpdateProfile()`
4. Save changes via `IUnitOfWork`
5. Return updated UserDto

**Validation**:
- First name required, max 100 chars
- Last name required, max 100 chars

---

#### 2. ChangePasswordCommand (Self-Service)
**Purpose**: Allow users to change their own password

**Command**:
```csharp
public record ChangePasswordCommand(
    string CurrentPassword,
    string NewPassword,
    string ConfirmNewPassword
) : IRequest<Result>;
```

**Handler Logic**:
1. Get current user ID
2. Load user from repository
3. Verify current password with `IPasswordHasher`
4. Verify new password matches confirmation
5. Hash new password
6. Call `user.UpdatePassword()`
7. Save changes

**Validation**:
- Current password required
- New password: min 8 chars, uppercase, lowercase, digit, special char
- Confirmation must match new password

---

#### 3. UpdateUserCommand (Admin)
**Purpose**: Admin can update any user's profile information

**Command**:
```csharp
public record UpdateUserCommand(
    Guid UserId,
    string FirstName,
    string LastName
) : IRequest<Result<UserDto>>;
```

**Handler Logic**:
1. Load user by UserId
2. Call `user.UpdateProfile()`
3. Save changes
4. Return updated UserDto

**Authorization**: Requires `Admin` role

---

#### 4. ChangeUserRoleCommand (Admin)
**Purpose**: Admin can change user roles

**Command**:
```csharp
public record ChangeUserRoleCommand(
    Guid UserId,
    UserRole NewRole
) : IRequest<Result>;
```

**Handler Logic**:
1. Load user by UserId
2. Get current admin's ID
3. Call `user.ChangeRole(newRole, adminId)`
4. Save changes (triggers `UserRoleChangedEvent`)

**Authorization**: Requires `Admin` role

**Audit**: Event includes old role, new role, and performer ID

---

#### 5. DeactivateUserCommand (Admin)
**Purpose**: Admin can deactivate user accounts

**Command**:
```csharp
public record DeactivateUserCommand(
    Guid UserId,
    string Reason
) : IRequest<Result>;
```

**Handler Logic**:
1. Load user by UserId
2. Check if user is last admin (`CountActiveAdminsAsync()`)
3. Call `user.Deactivate(reason, isLastAdmin)`
4. Save changes

**Business Rule**: Cannot deactivate last admin

**Authorization**: Requires `Admin` role

---

#### 6. ActivateUserCommand (Admin)
**Purpose**: Admin can reactivate deactivated user accounts

**Command**:
```csharp
public record ActivateUserCommand(
    Guid UserId
) : IRequest<Result>;
```

**Handler Logic**:
1. Load user by UserId
2. Call `user.Activate()`
3. Save changes

**Authorization**: Requires `Admin` role

---

### Queries & Handlers

#### 1. GetAllUsersQuery
**Purpose**: Retrieve paginated list of all users

**Query**:
```csharp
public record GetAllUsersQuery(
    int PageNumber = 1,
    int PageSize = 20,
    bool IncludeInactive = false
) : IRequest<Result<PagedResult<UserDto>>>;
```

**Handler Logic**:
1. Call `userRepository.GetAllAsync()`
2. Map users to UserDto
3. Return PagedResult

**Authorization**: Requires `Manager` or `Admin` role

**Performance**: Uses `AsNoTracking()` for read-only queries

---

#### 2. GetUserByIdQuery
**Purpose**: Retrieve specific user by ID

**Query**:
```csharp
public record GetUserByIdQuery(
    Guid UserId
) : IRequest<Result<UserDto>>;
```

**Handler Logic**:
1. Call `userRepository.GetByIdAsync(userId)`
2. Return 404 if not found
3. Map to UserDto and return

**Authorization**: Requires `Admin` role

---

#### 3. SearchUsersQuery
**Purpose**: Advanced search with multiple filters

**Query**:
```csharp
public record SearchUsersQuery(
    string? SearchTerm = null,
    UserRole? Role = null,
    bool? IsActive = null,
    int PageNumber = 1,
    int PageSize = 20
) : IRequest<Result<PagedResult<UserDto>>>;
```

**Handler Logic**:
1. Call `userRepository.SearchAsync()` with filters
2. Map results to UserDto
3. Return PagedResult

**Filters**:
- **SearchTerm**: Searches in first name, last name, and email
- **Role**: Filter by UserRole (Admin, Manager, User)
- **IsActive**: Filter by active status

**Authorization**: Requires `Manager` or `Admin` role

**Performance**: 
- Database-level filtering
- Indexed columns used
- Pagination applied

---

### Validators

#### UpdateUserProfileValidator
```csharp
public class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileCommand>
{
    public UpdateUserProfileValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required")
            .MaximumLength(100);
    }
}
```

#### ChangePasswordValidator
```csharp
public class ChangePasswordValidator : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordValidator()
    {
        RuleFor(x => x.CurrentPassword)
            .NotEmpty();

        RuleFor(x => x.NewPassword)
            .NotEmpty()
            .MinimumLength(8)
            .Matches(@"[A-Z]").WithMessage("Must contain uppercase")
            .Matches(@"[a-z]").WithMessage("Must contain lowercase")
            .Matches(@"[0-9]").WithMessage("Must contain digit")
            .Matches(@"[\W_]").WithMessage("Must contain special char");

        RuleFor(x => x.ConfirmNewPassword)
            .Equal(x => x.NewPassword).WithMessage("Passwords do not match");
    }
}
```

---

## 🌐 API Endpoints

### Base URL
```
https://api.example.com/api/v1/users
```

### Endpoint Summary

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | `/me` | User | Get current user profile |
| PUT | `/me` | User | Update own profile |
| PUT | `/me/password` | User | Change own password |
| GET | `/` | Manager/Admin | List all users (paginated) |
| GET | `/search` | Manager/Admin | Search users with filters |
| GET | `/{id}` | Admin | Get specific user by ID |
| PUT | `/{id}` | Admin | Update user information |
| PUT | `/{id}/role` | Admin | Change user role |
| POST | `/{id}/deactivate` | Admin | Deactivate user account |
| POST | `/{id}/activate` | Admin | Activate user account |

---

### Endpoint Details

#### GET /api/v1/users/me
**Description**: Get current authenticated user's profile

**Authorization**: Authenticated user

**Response**: `200 OK`
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "role": "User",
  "isActive": true,
  "deactivatedAt": null,
  "createdAt": "2026-01-15T10:00:00Z",
  "updatedAt": "2026-02-01T14:30:00Z"
}
```

---

#### PUT /api/v1/users/me
**Description**: Update current user's profile

**Authorization**: Authenticated user

**Request Body**:
```json
{
  "firstName": "Jane",
  "lastName": "Smith"
}
```

**Response**: `200 OK` with updated UserResponse

**Errors**:
- `400 Bad Request` - Validation failure
- `401 Unauthorized` - Not authenticated

---

#### PUT /api/v1/users/me/password
**Description**: Change current user's password

**Authorization**: Authenticated user

**Request Body**:
```json
{
  "currentPassword": "OldPassword123!",
  "newPassword": "NewPassword123!",
  "confirmNewPassword": "NewPassword123!"
}
```

**Response**: `204 No Content`

**Errors**:
- `400 Bad Request` - Validation failure or incorrect current password
- `401 Unauthorized` - Not authenticated

---

#### GET /api/v1/users
**Description**: Get paginated list of all users

**Authorization**: Manager or Admin

**Query Parameters**:
- `pageNumber` (default: 1)
- `pageSize` (default: 20, max recommended: 100)
- `includeInactive` (default: false)

**Example Request**:
```http
GET /api/v1/users?pageNumber=1&pageSize=20&includeInactive=false
```

**Response**: `200 OK`
```json
{
  "items": [
    {
      "id": "...",
      "email": "...",
      "firstName": "...",
      "lastName": "...",
      "role": "User",
      "isActive": true,
      "deactivatedAt": null,
      "createdAt": "...",
      "updatedAt": "..."
    }
  ],
  "totalCount": 150,
  "pageNumber": 1,
  "pageSize": 20,
  "totalPages": 8,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

---

#### GET /api/v1/users/search
**Description**: Search users with advanced filters

**Authorization**: Manager or Admin

**Query Parameters**:
- `searchTerm` - Search in name/email
- `role` - Filter by role (Admin, Manager, User)
- `isActive` - Filter by status (true/false)
- `pageNumber` (default: 1)
- `pageSize` (default: 20)

**Example Request**:
```http
GET /api/v1/users/search?searchTerm=john&role=User&isActive=true&pageNumber=1&pageSize=20
```

**Response**: `200 OK` with PagedUsersResponse

---

#### GET /api/v1/users/{id}
**Description**: Get specific user by ID

**Authorization**: Admin

**Response**: `200 OK` with UserResponse

**Errors**:
- `404 Not Found` - User doesn't exist
- `403 Forbidden` - Insufficient permissions

---

#### PUT /api/v1/users/{id}
**Description**: Admin updates user profile

**Authorization**: Admin

**Request Body**:
```json
{
  "firstName": "Updated",
  "lastName": "Name"
}
```

**Response**: `200 OK` with updated UserResponse

---

#### PUT /api/v1/users/{id}/role
**Description**: Change user's role

**Authorization**: Admin

**Request Body**:
```json
{
  "role": "Manager"
}
```

**Valid Roles**: `Admin`, `Manager`, `User`

**Response**: `204 No Content`

**Errors**:
- `400 Bad Request` - Invalid role or user already has role
- `404 Not Found` - User doesn't exist

---

#### POST /api/v1/users/{id}/deactivate
**Description**: Deactivate user account

**Authorization**: Admin

**Request Body**:
```json
{
  "reason": "Policy violation - unauthorized access attempt"
}
```

**Response**: `204 No Content`

**Business Rules**:
- Cannot deactivate last admin
- Reason required (max 500 characters)

**Errors**:
- `400 Bad Request` - Cannot deactivate last admin, or user already deactivated
- `404 Not Found` - User doesn't exist

---

#### POST /api/v1/users/{id}/activate
**Description**: Reactivate deactivated user account

**Authorization**: Admin

**Request Body**: None

**Response**: `204 No Content`

**Errors**:
- `400 Bad Request` - User already active
- `404 Not Found` - User doesn't exist

---

## 💾 Database Schema

### Users Table Extensions

#### New Columns

```sql
-- IsActive: User account status
IsActive BIT NOT NULL DEFAULT 1

-- DeactivatedAt: Timestamp when user was deactivated
DeactivatedAt DATETIME2 NULL

-- DeactivationReason: Audit trail for deactivation
DeactivationReason NVARCHAR(500) NULL
```

#### Indexes

```sql
-- Performance indexes for filtering and sorting
CREATE INDEX IX_Users_Role ON Users (Role);
CREATE INDEX IX_Users_IsActive ON Users (IsActive);
CREATE INDEX IX_Users_CreatedAt ON Users (CreatedAt);

-- Existing indexes
CREATE UNIQUE INDEX IX_Users_Email ON Users (Email);
```

#### Complete Table Structure

```sql
CREATE TABLE Users (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Email NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(255) NOT NULL,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Role INT NOT NULL, -- 0: User, 1: Manager, 2: Admin
    IsLocked BIT NOT NULL DEFAULT 0,
    LockedUntil DATETIME2 NULL,
    FailedLoginAttempts INT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1, -- NEW
    DeactivatedAt DATETIME2 NULL, -- NEW
    DeactivationReason NVARCHAR(500) NULL, -- NEW
    CreatedAt DATETIME2 NOT NULL,
    UpdatedAt DATETIME2 NULL,
    
    CONSTRAINT UK_Users_Email UNIQUE (Email)
);

-- Indexes for performance
CREATE INDEX IX_Users_Role ON Users (Role); -- NEW
CREATE INDEX IX_Users_IsActive ON Users (IsActive); -- NEW
CREATE INDEX IX_Users_CreatedAt ON Users (CreatedAt); -- NEW
```

#### EF Core Configuration

```csharp
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // ... existing configuration ...
        
        builder.Property(u => u.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(u => u.DeactivatedAt);

        builder.Property(u => u.DeactivationReason)
            .HasMaxLength(500);

        // Indexes
        builder.HasIndex(u => u.Role);
        builder.HasIndex(u => u.IsActive);
        builder.HasIndex(u => u.CreatedAt);
    }
}
```

---

## 🔐 Security & Authorization

### Authorization Policies

#### RequireAdmin
```csharp
services.AddAuthorization(options =>
{
    options.AddPolicy("RequireAdmin", policy =>
        policy.RequireRole("Admin"));
});
```

**Enforced On**:
- GET `/users/{id}`
- PUT `/users/{id}`
- PUT `/users/{id}/role`
- POST `/users/{id}/deactivate`
- POST `/users/{id}/activate`

---

#### RequireManagerOrAdmin
```csharp
options.AddPolicy("RequireManagerOrAdmin", policy =>
    policy.RequireRole("Manager", "Admin"));
```

**Enforced On**:
- GET `/users`
- GET `/users/search`

---

### Security Features

#### 1. Password Security
- ✅ Current password verification required
- ✅ Password complexity validation
- ✅ BCrypt hashing (work factor 12)
- ✅ No password exposure in responses

#### 2. Role-Based Access Control (RBAC)
- ✅ Three roles: Admin, Manager, User
- ✅ Hierarchical permissions
- ✅ Policy-based authorization

#### 3. Admin Protection
- ✅ Cannot deactivate last admin
- ✅ Business rule enforced at domain level
- ✅ Database query confirms admin count

#### 4. Audit Trail
- ✅ Deactivation reason recorded
- ✅ Deactivation timestamp tracked
- ✅ Role changes audited with performer ID
- ✅ Domain events for all state changes

#### 5. Authentication
- ✅ JWT Bearer tokens required
- ✅ All endpoints require authentication
- ✅ Current user context via ICurrentUserService

---

### Authorization Matrix

| Action | User | Manager | Admin |
|--------|------|---------|-------|
| View own profile | ✅ | ✅ | ✅ |
| Update own profile | ✅ | ✅ | ✅ |
| Change own password | ✅ | ✅ | ✅ |
| List all users | ❌ | ✅ | ✅ |
| Search users | ❌ | ✅ | ✅ |
| View any user | ❌ | ❌ | ✅ |
| Update any user | ❌ | ❌ | ✅ |
| Change user roles | ❌ | ❌ | ✅ |
| Deactivate users | ❌ | ❌ | ✅ |
| Activate users | ❌ | ❌ | ✅ |

---

## 🔄 Data Flow Examples

### Example 1: User Updates Own Profile

```
1. User makes request:
   PUT /api/v1/users/me
   { "firstName": "Jane", "lastName": "Smith" }

2. UsersController receives request
   ↓
3. Maps to UpdateUserProfileCommand
   ↓
4. MediatR sends to UpdateUserProfileCommandHandler
   ↓
5. Handler gets current user ID from ICurrentUserService
   ↓
6. Handler loads User from IUserRepository
   ↓
7. Calls user.UpdateProfile("Jane", "Smith")
   ↓
8. Domain validates and updates properties
   ↓
9. Domain emits UserProfileUpdatedEvent
   ↓
10. Handler saves via IUnitOfWork
   ↓
11. Handler maps User to UserDto
   ↓
12. Controller maps to UserResponse
   ↓
13. Returns 200 OK with UserResponse
```

---

### Example 2: Admin Deactivates User

```
1. Admin makes request:
   POST /api/v1/users/{userId}/deactivate
   { "reason": "Policy violation" }

2. Authorization middleware checks "RequireAdmin" policy
   ↓
3. UsersController receives request
   ↓
4. Maps to DeactivateUserCommand
   ↓
5. MediatR sends to DeactivateUserCommandHandler
   ↓
6. Handler loads User from repository
   ↓
7. Handler checks: Is this last admin?
   - Calls userRepository.CountActiveAdminsAsync()
   - If count <= 1 AND role == Admin: isLastAdmin = true
   ↓
8. Calls user.Deactivate(reason, isLastAdmin)
   ↓
9. Domain validates business rules:
   - If isLastAdmin: return "Cannot deactivate last admin"
   - If !IsActive: return "Already deactivated"
   ↓
10. Domain sets:
    - IsActive = false
    - DeactivatedAt = DateTime.UtcNow
    - DeactivationReason = reason
    ↓
11. Domain emits UserDeactivatedEvent
    ↓
12. Handler saves via IUnitOfWork
    ↓
13. Returns 204 No Content
```

---

### Example 3: Manager Searches Users

```
1. Manager makes request:
   GET /api/v1/users/search?searchTerm=john&role=User&isActive=true

2. Authorization middleware checks "RequireManagerOrAdmin" policy
   ↓
3. UsersController receives request
   ↓
4. Maps to SearchUsersQuery with filters:
   - searchTerm: "john"
   - role: UserRole.User
   - isActive: true
   - pageNumber: 1
   - pageSize: 20
   ↓
5. MediatR sends to SearchUsersQueryHandler
   ↓
6. Handler calls userRepository.SearchAsync()
   ↓
7. Repository builds query:
   var query = _context.Users.AsNoTracking();
   
   // Filter by searchTerm
   query = query.Where(u => 
       u.FirstName.Contains("john") ||
       u.LastName.Contains("john") ||
       u.Email.Contains("john"));
   
   // Filter by role
   query = query.Where(u => u.Role == UserRole.User);
   
   // Filter by isActive
   query = query.Where(u => u.IsActive == true);
   
   // Count total
   totalCount = await query.CountAsync();
   
   // Apply pagination
   users = await query
       .OrderBy(u => u.LastName)
       .Skip((1 - 1) * 20)
       .Take(20)
       .ToListAsync();
   ↓
8. Repository returns PagedResult<User>
   ↓
9. Handler maps to PagedResult<UserDto>
   ↓
10. Controller maps to PagedUsersResponse
    ↓
11. Returns 200 OK with PagedUsersResponse
```

---

## ⚠️ Error Handling

### Error Response Format

```json
{
  "message": "Error description"
}
```

### HTTP Status Codes

| Status Code | When Used |
|-------------|-----------|
| `200 OK` | Successful GET/PUT with response body |
| `204 No Content` | Successful PUT/POST without response body |
| `400 Bad Request` | Validation failure, business rule violation |
| `401 Unauthorized` | Missing or invalid authentication token |
| `403 Forbidden` | Valid token but insufficient permissions |
| `404 Not Found` | Resource (user) not found |
| `500 Internal Server Error` | Unexpected server error |

### Common Error Scenarios

#### User Not Found
```json
Status: 404 Not Found
{
  "message": "User not found"
}
```

#### Validation Failure
```json
Status: 400 Bad Request
{
  "message": "One or more validation errors occurred",
  "errors": {
    "FirstName": ["First name is required"],
    "LastName": ["Last name cannot exceed 100 characters"]
  }
}
```

#### Business Rule Violation
```json
Status: 400 Bad Request
{
  "message": "Cannot deactivate the last admin"
}
```

#### Incorrect Password
```json
Status: 400 Bad Request
{
  "message": "Current password is incorrect"
}
```

#### Insufficient Permissions
```json
Status: 403 Forbidden
{
  "message": "Insufficient permissions"
}
```

---

## ⚡ Performance Considerations

### Database Optimization

#### 1. Indexes
```sql
-- Role filtering (admin operations)
CREATE INDEX IX_Users_Role ON Users (Role);

-- Status filtering (active/inactive users)
CREATE INDEX IX_Users_IsActive ON Users (IsActive);

-- Sorting by creation date
CREATE INDEX IX_Users_CreatedAt ON Users (CreatedAt);
```

**Impact**: Improves query performance for:
- Role-based filtering
- Active/inactive status filtering
- Chronological sorting

---

#### 2. AsNoTracking()
```csharp
var query = _context.Users.AsNoTracking().AsQueryable();
```

**Benefits**:
- Reduces memory usage
- Faster query execution for read-only operations
- Used in all Query handlers

---

#### 3. Pagination
```csharp
.Skip((pageNumber - 1) * pageSize)
.Take(pageSize)
```

**Benefits**:
- Limits result set size
- Reduces network transfer
- Improves API response time

**Recommendations**:
- Default page size: 20
- Maximum page size: 100

---

### Caching Strategy

#### Candidates for Caching
- ❌ User profiles (frequent updates, user-specific)
- ✅ User counts (infrequent changes, can be cached)
- ✅ Role lookup data (static, rarely changes)

#### Current Implementation
No caching implemented. Consider adding:
- Distributed cache (Redis) for user counts
- Response caching for public endpoints
- Cache invalidation on user state changes

---

### API Performance Targets

| Operation | Target Response Time |
|-----------|---------------------|
| Get current user | < 100ms |
| Update profile | < 200ms |
| Search users (20 results) | < 300ms |
| List users (20 results) | < 250ms |
| Change password | < 300ms (BCrypt hashing) |
| Deactivate user | < 150ms |

---

### Scalability Considerations

#### Horizontal Scaling
✅ **Supported**:
- Stateless API design
- No server-side session state
- JWT tokens (no server storage)

#### Database Scaling
✅ **Read Replicas**:
- All Query handlers use `AsNoTracking()`
- Read operations can route to replicas

⚠️ **Write Scaling**:
- Commands modify database state
- Consider event sourcing for audit trail
- Consider CQRS database separation

---

## 📊 Metrics & Monitoring

### Key Metrics to Track

#### Application Metrics
- Request rate per endpoint
- Response time (p50, p95, p99)
- Error rate (4xx, 5xx)
- Authentication failures
- Authorization failures

#### Business Metrics
- Active vs inactive user count
- User registration rate
- Password change frequency
- Role distribution
- User deactivation rate
- Admin count (should never be 0)

#### Infrastructure Metrics
- Database query performance
- Connection pool usage
- CPU and memory utilization
- Cache hit/miss ratio (if caching implemented)

---

## 🧪 Testing Strategy

### Unit Tests (Required)

#### Domain Layer Tests
```csharp
// User entity tests
- UpdateProfile_WithValidData_UpdatesSuccessfully()
- UpdateProfile_WithEmptyFirstName_ReturnsFailure()
- ChangeRole_ToSameRole_ReturnsFailure()
- Deactivate_LastAdmin_ReturnsFailure()
- Activate_AlreadyActive_ReturnsFailure()
```

#### Application Layer Tests
```csharp
// Command handler tests
- UpdateUserProfileHandler_WithValidCommand_ReturnsSuccess()
- ChangePasswordHandler_WithIncorrectCurrentPassword_ReturnsFailure()
- DeactivateUserHandler_LastAdmin_ReturnsFailure()

// Query handler tests
- SearchUsersHandler_WithFilters_ReturnsFilteredResults()
- GetAllUsersHandler_ReturnsPagedResults()
```

#### Validator Tests
```csharp
- ChangePasswordValidator_WithWeakPassword_Fails()
- UpdateUserProfileValidator_WithLongName_Fails()
```

---

### Integration Tests (Recommended)

```csharp
// API endpoint tests
- PUT_UsersMe_WithValidRequest_Returns200()
- POST_UsersDeactivate_LastAdmin_Returns400()
- GET_UsersSearch_WithFilters_ReturnsCorrectResults()
- PUT_UsersPassword_WithIncorrectPassword_Returns400()
```

---

### Manual Testing Checklist

- [ ] User can update own profile
- [ ] User can change password
- [ ] Password validation works correctly
- [ ] Admin can list all users
- [ ] Admin can search users with filters
- [ ] Pagination works correctly
- [ ] Admin can change user roles
- [ ] Admin can deactivate users
- [ ] Cannot deactivate last admin
- [ ] Admin can activate users
- [ ] Authorization policies enforced
- [ ] Unauthorized access returns 403
- [ ] Non-existent user returns 404

---

## 📚 Related Documentation

- [API Quick Reference](../api/user-management-api.md)
- [Database Migration Guide](../guides/user-management-migration.md)
- [Authentication Architecture](authentication-architecture.md)
- [Architecture Guidelines](../../.github/copilot-instructions.md)

---

**Document Version**: 1.0  
**Last Updated**: February 2, 2026  
**Status**: ✅ Complete
