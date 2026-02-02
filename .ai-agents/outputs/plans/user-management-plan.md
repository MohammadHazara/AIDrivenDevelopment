# Implementation Plan: User Management Module

**Date**: February 2, 2026
**Status**: Draft
**Architect**: GitHub Copilot
**Estimated Effort**: 12-16 hours

## 1. Overview

### Feature Description
Implement a comprehensive User Management module for the Meeting Room Booking System API. This extends the existing authentication infrastructure to provide full CRUD operations, profile management, role administration, and user account management capabilities.

### Business Value
- **Admin Capabilities**: Centralized user administration for system administrators
- **Self-Service**: Users can manage their own profiles and credentials
- **Role Management**: Flexible role assignment and permission control
- **User Discovery**: Search and list users for booking assignments
- **Account Lifecycle**: Activate, deactivate, and manage user accounts
- **Audit & Compliance**: Track user activities and maintain audit logs

### Affected Modules
- ✅ Domain (User entity enhancements)
- ✅ Application (User management use cases)
- ✅ Infrastructure (Repository extensions, services)
- ✅ API (UsersController endpoints)
- ✅ Contracts (User management requests/responses)

### Current State
**Already Implemented** (via authentication module):
- ✅ User entity with authentication properties
- ✅ User repository (basic operations)
- ✅ User registration via RegisterUserCommand
- ✅ GetCurrentUserQuery (get logged-in user profile)
- ✅ AuthenticationController (login, register, logout)

**To Be Implemented**:
- ❌ Full CRUD operations for users (admin)
- ❌ User profile management (update, change password)
- ❌ User search and filtering
- ❌ Role management (assign, revoke roles)
- ❌ Account activation/deactivation
- ❌ UsersController with admin and user endpoints

---

## 2. Architecture Decisions

### 2.1 Access Control Strategy
- **Self-Service Operations**: Users can view/update their own profile
- **Admin Operations**: Only Admins can view all users, change roles, activate/deactivate
- **Manager Operations**: Managers can view user list (read-only) for booking assignments
- **Authorization Policies**:
  - `RequireAdmin` - Only Admin role
  - `RequireManagerOrAdmin` - Manager or Admin roles
  - `RequireSelf` - User can only modify their own data

### 2.2 Design Patterns
1. **CQRS**: Separate commands (write) and queries (read) for user operations
2. **Repository Pattern**: Extend IUserRepository with search/filter methods
3. **Result Pattern**: Explicit error handling for all operations
4. **Specification Pattern**: Complex user search criteria
5. **Domain Events**: UserProfileUpdated, UserDeactivated, RoleChanged

### 2.3 Security Considerations
- **Password Changes**: Require current password verification
- **Role Changes**: Log all role modifications for audit
- **Account Deactivation**: Soft delete (preserve audit trail)
- **Data Exposure**: Don't return password hashes in responses
- **Self-Service Restrictions**: Users can't change their own roles
- **Admin Protection**: Prevent last admin from being deactivated

### 2.4 API Design Principles
- RESTful conventions for resource endpoints
- Consistent response formats
- Pagination for list endpoints (default 20 per page)
- Search/filter via query parameters
- Appropriate HTTP status codes (200, 201, 204, 400, 403, 404)

---

## 3. Requirements

### Functional Requirements

#### User Profile Management (Self-Service)
- [ ] View own profile (already exists via GetCurrentUserQuery)
- [ ] Update profile (first name, last name)
- [ ] Change password (with current password verification)
- [ ] View own booking history

#### User Administration (Admin Only)
- [ ] List all users with pagination
- [ ] Search users by name, email, role
- [ ] Get user by ID
- [ ] Update user information
- [ ] Assign/change user role
- [ ] Activate/deactivate user account
- [ ] View user's booking history

#### User Discovery (Manager/Admin)
- [ ] Search users for booking assignments
- [ ] Filter users by role, status

### Non-Functional Requirements
- [ ] **Performance**: List users response < 300ms for 1000 users
- [ ] **Security**: Role-based authorization for all operations
- [ ] **Scalability**: Pagination with cursor-based approach
- [ ] **Auditability**: Log all admin actions (role changes, deactivations)
- [ ] **Testability**: 80%+ code coverage
- [ ] **Validation**: Input validation on all commands

---

## 4. Implementation Steps

### 4.1 Domain Layer Enhancements

**Files to Create**:
- `src/Collectia.AIDD.Domain/Events/UserProfileUpdatedEvent.cs`
- `src/Collectia.AIDD.Domain/Events/UserDeactivatedEvent.cs`
- `src/Collectia.AIDD.Domain/Events/UserActivatedEvent.cs`
- `src/Collectia.AIDD.Domain/Events/UserRoleChangedEvent.cs`
- `src/Collectia.AIDD.Domain/Exceptions/CannotDeactivateLastAdminException.cs`
- `src/Collectia.AIDD.Domain/ValueObjects/UserStatus.cs` (Active, Inactive, Suspended)

**Files to Modify**:
- `src/Collectia.AIDD.Domain/Entities/User.cs` (add new methods)

**Tasks**:
1. [ ] Add `IsActive` property to User entity (default: true)
2. [ ] Add `UpdateProfile()` method to User entity
3. [ ] Add `ChangeRole()` method to User entity
4. [ ] Add `Deactivate()` method to User entity
5. [ ] Add `Activate()` method to User entity
6. [ ] Add `ChangePassword()` method to User entity
7. [ ] Create domain events: UserProfileUpdatedEvent, UserDeactivatedEvent, UserActivatedEvent, UserRoleChangedEvent
8. [ ] Create custom exception: CannotDeactivateLastAdminException
9. [ ] Add business rule: Cannot deactivate the last admin in the system

**Example: User Entity Extensions**
```csharp
public class User
{
    // Existing properties...
    public bool IsActive { get; private set; }
    public DateTime? DeactivatedAt { get; private set; }
    public string? DeactivationReason { get; private set; }
    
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
    
    public Result ChangeRole(UserRole newRole, Guid performedByUserId)
    {
        if (Role == newRole)
            return Result.Failure("User already has this role");
        
        var oldRole = Role;
        Role = newRole;
        UpdatedAt = DateTime.UtcNow;
        
        _domainEvents.Add(new UserRoleChangedEvent(Id, oldRole, newRole, performedByUserId));
        return Result.Success();
    }
    
    public Result Deactivate(string reason, bool isLastAdmin)
    {
        if (isLastAdmin && Role == UserRole.Admin)
            return Result.Failure("Cannot deactivate the last admin");
        
        if (!IsActive)
            return Result.Failure("User is already deactivated");
        
        IsActive = false;
        DeactivatedAt = DateTime.UtcNow;
        DeactivationReason = reason;
        UpdatedAt = DateTime.UtcNow;
        
        _domainEvents.Add(new UserDeactivatedEvent(Id));
        return Result.Success();
    }
    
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
    
    public Result ChangePassword(HashedPassword currentPasswordHash, HashedPassword newPasswordHash)
    {
        // In handler: verify currentPasswordHash matches before calling this
        PasswordHash = newPasswordHash;
        UpdatedAt = DateTime.UtcNow;
        
        return Result.Success();
    }
}
```

---

### 4.2 Application Layer

**Files to Create**:

#### Commands
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/UpdateUserProfileCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/UpdateUserProfileCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/ChangePasswordCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/ChangePasswordCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/UpdateUserCommand.cs` (admin)
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/UpdateUserCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/ChangeUserRoleCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/ChangeUserRoleCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/DeactivateUserCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/DeactivateUserCommandHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/ActivateUserCommand.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Commands/ActivateUserCommandHandler.cs`

#### Queries
- `src/Collectia.AIDD.Application/UseCases/Users/Queries/GetAllUsersQuery.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Queries/GetAllUsersQueryHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Queries/GetUserByIdQuery.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Queries/GetUserByIdQueryHandler.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Queries/SearchUsersQuery.cs`
- `src/Collectia.AIDD.Application/UseCases/Users/Queries/SearchUsersQueryHandler.cs`

#### Validators
- `src/Collectia.AIDD.Application/Validators/Users/UpdateUserProfileValidator.cs`
- `src/Collectia.AIDD.Application/Validators/Users/ChangePasswordValidator.cs`
- `src/Collectia.AIDD.Application/Validators/Users/UpdateUserValidator.cs`
- `src/Collectia.AIDD.Application/Validators/Users/ChangeUserRoleValidator.cs`

#### DTOs (if needed)
- Reuse existing `UserDto.cs`

**Files to Modify**:
- `src/Collectia.AIDD.Application/Interfaces/Repositories/IUserRepository.cs` (add search methods)

**Tasks**:

**Commands:**
1. [ ] **UpdateUserProfileCommand** (self-service)
   - Properties: FirstName, LastName
   - Handler: Get current user ID from context, validate, update profile
   - Validator: Required fields, max length

2. [ ] **ChangePasswordCommand** (self-service)
   - Properties: CurrentPassword, NewPassword, ConfirmNewPassword
   - Handler: Verify current password, hash new password, update
   - Validator: Password complexity, match confirmation

3. [ ] **UpdateUserCommand** (admin)
   - Properties: UserId, FirstName, LastName, Email (optional email change)
   - Handler: Admin can update any user's basic info
   - Validator: Valid user ID, required fields

4. [ ] **ChangeUserRoleCommand** (admin)
   - Properties: UserId, NewRole
   - Handler: Change user role, publish event
   - Validator: Valid role, user exists

5. [ ] **DeactivateUserCommand** (admin)
   - Properties: UserId, Reason
   - Handler: Check if last admin, deactivate user
   - Validator: User exists, reason provided

6. [ ] **ActivateUserCommand** (admin)
   - Properties: UserId
   - Handler: Activate deactivated user
   - Validator: User exists, currently inactive

**Queries:**
1. [ ] **GetAllUsersQuery** (admin/manager)
   - Properties: PageNumber, PageSize, IncludeInactive
   - Handler: Return paginated user list
   - Response: PagedResult<UserDto>

2. [ ] **GetUserByIdQuery** (admin)
   - Properties: UserId
   - Handler: Return single user by ID
   - Response: UserDto

3. [ ] **SearchUsersQuery** (admin/manager)
   - Properties: SearchTerm, Role, IsActive, PageNumber, PageSize
   - Handler: Search users by name/email, filter by role/status
   - Response: PagedResult<UserDto>

**Repository Extensions:**
```csharp
public interface IUserRepository
{
    // Existing methods...
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<User?> GetByEmailAsync(Email email, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    Task UpdateAsync(User user, CancellationToken cancellationToken = default);
    
    // New methods for user management
    Task<PagedResult<User>> GetAllAsync(
        int pageNumber, 
        int pageSize, 
        bool includeInactive = false,
        CancellationToken cancellationToken = default);
    
    Task<PagedResult<User>> SearchAsync(
        string? searchTerm,
        UserRole? role,
        bool? isActive,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    
    Task<int> CountActiveAdminsAsync(CancellationToken cancellationToken = default);
    
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
```

---

### 4.3 Infrastructure Layer

**Files to Modify**:
- `src/Collectia.AIDD.Infrastructure/Persistence/Repositories/UserRepository.cs`
- `src/Collectia.AIDD.Infrastructure/Persistence/Configurations/UserConfiguration.cs`

**Files to Create**:
- `src/Collectia.AIDD.Infrastructure/Migrations/AddUserManagementFields.cs` (migration)

**Tasks**:

1. [ ] **Update UserRepository** with new methods:
   - Implement `GetAllAsync()` with pagination
   - Implement `SearchAsync()` with filtering
   - Implement `CountActiveAdminsAsync()`
   - Implement `ExistsAsync()`
   - Use `AsNoTracking()` for read-only queries
   - Optimize with proper indexing

2. [ ] **Update UserConfiguration** (EF Core):
   - Add `IsActive` column (default: true)
   - Add `DeactivatedAt` column (nullable)
   - Add `DeactivationReason` column (nullable, max length 500)
   - Add indexes: Email (unique), Role, IsActive, CreatedAt

3. [ ] **Create Migration**: `AddUserManagementFields`
   - Add new columns to Users table
   - Set default values for existing users (IsActive = true)
   - Add indexes

**Example: UserRepository Search Implementation**
```csharp
public async Task<PagedResult<User>> SearchAsync(
    string? searchTerm,
    UserRole? role,
    bool? isActive,
    int pageNumber,
    int pageSize,
    CancellationToken cancellationToken = default)
{
    var query = _context.Users.AsNoTracking().AsQueryable();
    
    // Filter by search term (name or email)
    if (!string.IsNullOrWhiteSpace(searchTerm))
    {
        var term = searchTerm.ToLower();
        query = query.Where(u => 
            u.FirstName.ToLower().Contains(term) ||
            u.LastName.ToLower().Contains(term) ||
            u.Email.Value.ToLower().Contains(term));
    }
    
    // Filter by role
    if (role.HasValue)
        query = query.Where(u => u.Role == role.Value);
    
    // Filter by active status
    if (isActive.HasValue)
        query = query.Where(u => u.IsActive == isActive.Value);
    
    // Count total
    var totalCount = await query.CountAsync(cancellationToken);
    
    // Apply pagination
    var users = await query
        .OrderBy(u => u.LastName)
        .ThenBy(u => u.FirstName)
        .Skip((pageNumber - 1) * pageSize)
        .Take(pageSize)
        .ToListAsync(cancellationToken);
    
    return new PagedResult<User>(users, totalCount, pageNumber, pageSize);
}
```

---

### 4.4 API Layer

**Files to Create**:
- `src/Collectia.AIDD.Api/Controllers/V1/UsersController.cs`

**Files to Modify**:
- `src/Collectia.AIDD.Api/Extensions/ServiceCollectionExtensions.cs` (add authorization policies)

**Tasks**:

1. [ ] **Create UsersController** with endpoints:
   - `GET /api/v1/users/me` - Get current user profile (authenticated)
   - `PUT /api/v1/users/me` - Update own profile (authenticated)
   - `PUT /api/v1/users/me/password` - Change own password (authenticated)
   - `GET /api/v1/users` - List all users (admin/manager)
   - `GET /api/v1/users/{id}` - Get user by ID (admin)
   - `PUT /api/v1/users/{id}` - Update user (admin)
   - `PUT /api/v1/users/{id}/role` - Change user role (admin)
   - `POST /api/v1/users/{id}/deactivate` - Deactivate user (admin)
   - `POST /api/v1/users/{id}/activate` - Activate user (admin)
   - `GET /api/v1/users/search` - Search users (admin/manager)

2. [ ] **Add Authorization Policies**:
   ```csharp
   services.AddAuthorization(options =>
   {
       options.AddPolicy("RequireAdmin", policy => 
           policy.RequireRole("Admin"));
       
       options.AddPolicy("RequireManagerOrAdmin", policy => 
           policy.RequireRole("Manager", "Admin"));
   });
   ```

3. [ ] **Implement Endpoints** following RESTful conventions
4. [ ] **Add Swagger annotations** for API documentation
5. [ ] **Add response caching** for read-only endpoints (GET)

**Example: UsersController Structure**
```csharp
[ApiController]
[Route("api/v1/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    
    public UsersController(IMediator mediator)
    {
        _mediator = mediator;
    }
    
    /// <summary>
    /// Get current user's profile
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyProfile()
    {
        var query = new GetCurrentUserQuery();
        var result = await _mediator.Send(query);
        return result.IsSuccess 
            ? Ok(result.Value) 
            : NotFound(result.Error);
    }
    
    /// <summary>
    /// Update current user's profile
    /// </summary>
    [HttpPut("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateProfileRequest request)
    {
        var command = new UpdateUserProfileCommand
        {
            FirstName = request.FirstName,
            LastName = request.LastName
        };
        
        var result = await _mediator.Send(command);
        return result.IsSuccess 
            ? Ok(result.Value) 
            : BadRequest(result.Error);
    }
    
    /// <summary>
    /// Change current user's password
    /// </summary>
    [HttpPut("me/password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var command = new ChangePasswordCommand
        {
            CurrentPassword = request.CurrentPassword,
            NewPassword = request.NewPassword,
            ConfirmNewPassword = request.ConfirmNewPassword
        };
        
        var result = await _mediator.Send(command);
        return result.IsSuccess 
            ? NoContent() 
            : BadRequest(result.Error);
    }
    
    /// <summary>
    /// Get all users (admin/manager only)
    /// </summary>
    [HttpGet]
    [Authorize(Policy = "RequireManagerOrAdmin")]
    [ProducesResponseType(typeof(PagedResponse<UserResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] bool includeInactive = false)
    {
        var query = new GetAllUsersQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IncludeInactive = includeInactive
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }
    
    /// <summary>
    /// Get user by ID (admin only)
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetUserById(Guid id)
    {
        var query = new GetUserByIdQuery { UserId = id };
        var result = await _mediator.Send(query);
        return result.IsSuccess 
            ? Ok(result.Value) 
            : NotFound(result.Error);
    }
    
    /// <summary>
    /// Update user (admin only)
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateUser(Guid id, [FromBody] UpdateUserRequest request)
    {
        var command = new UpdateUserCommand
        {
            UserId = id,
            FirstName = request.FirstName,
            LastName = request.LastName
        };
        
        var result = await _mediator.Send(command);
        return result.IsSuccess 
            ? Ok(result.Value) 
            : NotFound(result.Error);
    }
    
    /// <summary>
    /// Change user role (admin only)
    /// </summary>
    [HttpPut("{id:guid}/role")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ChangeUserRole(Guid id, [FromBody] ChangeRoleRequest request)
    {
        var command = new ChangeUserRoleCommand
        {
            UserId = id,
            NewRole = request.Role
        };
        
        var result = await _mediator.Send(command);
        return result.IsSuccess 
            ? NoContent() 
            : BadRequest(result.Error);
    }
    
    /// <summary>
    /// Deactivate user (admin only)
    /// </summary>
    [HttpPost("{id:guid}/deactivate")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeactivateUser(Guid id, [FromBody] DeactivateUserRequest request)
    {
        var command = new DeactivateUserCommand
        {
            UserId = id,
            Reason = request.Reason
        };
        
        var result = await _mediator.Send(command);
        return result.IsSuccess 
            ? NoContent() 
            : BadRequest(result.Error);
    }
    
    /// <summary>
    /// Activate user (admin only)
    /// </summary>
    [HttpPost("{id:guid}/activate")]
    [Authorize(Policy = "RequireAdmin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ActivateUser(Guid id)
    {
        var command = new ActivateUserCommand { UserId = id };
        var result = await _mediator.Send(command);
        return result.IsSuccess 
            ? NoContent() 
            : BadRequest(result.Error);
    }
    
    /// <summary>
    /// Search users (admin/manager only)
    /// </summary>
    [HttpGet("search")]
    [Authorize(Policy = "RequireManagerOrAdmin")]
    [ProducesResponseType(typeof(PagedResponse<UserResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> SearchUsers(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? role = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 20)
    {
        var query = new SearchUsersQuery
        {
            SearchTerm = searchTerm,
            Role = role != null ? Enum.Parse<UserRole>(role) : null,
            IsActive = isActive,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
        
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
```

---

### 4.5 Contracts Layer

**Files to Create**:

#### Requests
- `src/Collectia.AIDD.Contracts/Requests/Users/UpdateProfileRequest.cs`
- `src/Collectia.AIDD.Contracts/Requests/Users/ChangePasswordRequest.cs`
- `src/Collectia.AIDD.Contracts/Requests/Users/UpdateUserRequest.cs`
- `src/Collectia.AIDD.Contracts/Requests/Users/ChangeRoleRequest.cs`
- `src/Collectia.AIDD.Contracts/Requests/Users/DeactivateUserRequest.cs`

#### Responses
- Reuse existing `src/Collectia.AIDD.Contracts/Responses/Authentication/UserResponse.cs`
- Create `src/Collectia.AIDD.Contracts/Responses/Users/UserListResponse.cs` (for paginated list)

**Tasks**:

1. [ ] **UpdateProfileRequest**
   ```csharp
   public class UpdateProfileRequest
   {
       public string FirstName { get; set; } = string.Empty;
       public string LastName { get; set; } = string.Empty;
   }
   ```

2. [ ] **ChangePasswordRequest**
   ```csharp
   public class ChangePasswordRequest
   {
       public string CurrentPassword { get; set; } = string.Empty;
       public string NewPassword { get; set; } = string.Empty;
       public string ConfirmNewPassword { get; set; } = string.Empty;
   }
   ```

3. [ ] **UpdateUserRequest** (admin)
   ```csharp
   public class UpdateUserRequest
   {
       public string FirstName { get; set; } = string.Empty;
       public string LastName { get; set; } = string.Empty;
   }
   ```

4. [ ] **ChangeRoleRequest**
   ```csharp
   public class ChangeRoleRequest
   {
       public string Role { get; set; } = string.Empty; // "Admin", "Manager", "User"
   }
   ```

5. [ ] **DeactivateUserRequest**
   ```csharp
   public class DeactivateUserRequest
   {
       public string Reason { get; set; } = string.Empty;
   }
   ```

6. [ ] **Extend UserResponse** (add new fields)
   ```csharp
   public class UserResponse
   {
       public Guid Id { get; set; }
       public string Email { get; set; } = string.Empty;
       public string FirstName { get; set; } = string.Empty;
       public string LastName { get; set; } = string.Empty;
       public string Role { get; set; } = string.Empty;
       public bool IsActive { get; set; } // New
       public DateTime? DeactivatedAt { get; set; } // New
       public DateTime CreatedAt { get; set; }
       public DateTime? UpdatedAt { get; set; }
   }
   ```

---

### 4.6 Tests

**Files to Create**:

#### Unit Tests - Domain
- `tests/Collectia.AIDD.UnitTests/Domain/Entities/UserProfileTests.cs`
- `tests/Collectia.AIDD.UnitTests/Domain/Entities/UserRoleChangeTests.cs`
- `tests/Collectia.AIDD.UnitTests/Domain/Entities/UserActivationTests.cs`

#### Unit Tests - Application
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/Users/UpdateProfileCommandHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/Users/ChangePasswordCommandHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/Users/ChangeRoleCommandHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/Users/DeactivateUserCommandHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/Users/GetAllUsersQueryHandlerTests.cs`
- `tests/Collectia.AIDD.UnitTests/Application/UseCases/Users/SearchUsersQueryHandlerTests.cs`

#### Integration Tests - API
- `tests/Collectia.AIDD.IntegrationTests/Api/UsersControllerTests.cs`

**Tasks**:

1. [ ] **Domain Tests** - Test user entity methods:
   - UpdateProfile() - valid/invalid inputs
   - ChangeRole() - valid role changes, duplicate role
   - Deactivate() - prevent last admin deactivation
   - Activate() - reactivate user
   - ChangePassword() - password update

2. [ ] **Application Tests** - Test command/query handlers:
   - Mock repository and dependencies
   - Test success scenarios
   - Test validation failures
   - Test authorization (ensure correct user context)

3. [ ] **Integration Tests** - Test API endpoints:
   - Test all CRUD operations
   - Test authorization (user vs admin)
   - Test pagination and search
   - Test error responses (404, 403, 400)

**Example: Integration Test Structure**
```csharp
public class UsersControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;
    
    [Fact]
    public async Task GetMyProfile_Authenticated_ReturnsOk()
    {
        // Arrange: Create user and login
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);
        
        // Act
        var response = await _client.GetAsync("/api/v1/users/me");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var user = await response.Content.ReadFromJsonAsync<UserResponse>();
        user.Should().NotBeNull();
    }
    
    [Fact]
    public async Task UpdateMyProfile_ValidData_ReturnsOk()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);
        
        var request = new UpdateProfileRequest
        {
            FirstName = "John",
            LastName = "Doe"
        };
        
        // Act
        var response = await _client.PutAsJsonAsync("/api/v1/users/me", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
    
    [Fact]
    public async Task GetAllUsers_AsUser_ReturnsForbidden()
    {
        // Arrange: Login as regular user
        var token = await GetAuthTokenAsync(UserRole.User);
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);
        
        // Act
        var response = await _client.GetAsync("/api/v1/users");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }
    
    [Fact]
    public async Task GetAllUsers_AsAdmin_ReturnsOk()
    {
        // Arrange: Login as admin
        var token = await GetAuthTokenAsync(UserRole.Admin);
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);
        
        // Act
        var response = await _client.GetAsync("/api/v1/users?pageNumber=1&pageSize=10");
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResponse<UserResponse>>();
        pagedResult.Should().NotBeNull();
        pagedResult.Items.Should().NotBeEmpty();
    }
    
    [Fact]
    public async Task DeactivateUser_LastAdmin_ReturnsBadRequest()
    {
        // Arrange: Get last admin user ID
        var adminToken = await GetAuthTokenAsync(UserRole.Admin);
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", adminToken);
        
        var lastAdminId = await GetLastAdminIdAsync();
        var request = new DeactivateUserRequest { Reason = "Testing" };
        
        // Act
        var response = await _client.PostAsJsonAsync(
            $"/api/v1/users/{lastAdminId}/deactivate", request);
        
        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
```

---

## 5. Database Changes

### Migration: AddUserManagementFields

**Up Operations**:
```sql
ALTER TABLE Users 
ADD IsActive BIT NOT NULL DEFAULT 1,
    DeactivatedAt DATETIME2(7) NULL,
    DeactivationReason NVARCHAR(500) NULL;

-- Add indexes for performance
CREATE INDEX IX_Users_IsActive ON Users(IsActive);
CREATE INDEX IX_Users_Role ON Users(Role);
CREATE INDEX IX_Users_CreatedAt ON Users(CreatedAt DESC);

-- Ensure Email is unique
CREATE UNIQUE INDEX IX_Users_Email ON Users(Email);
```

**Down Operations**:
```sql
DROP INDEX IX_Users_IsActive ON Users;
DROP INDEX IX_Users_Role ON Users;
DROP INDEX IX_Users_CreatedAt ON Users;
DROP INDEX IX_Users_Email ON Users;

ALTER TABLE Users 
DROP COLUMN IsActive,
     DeactivationReason,
     DeactivatedAt;
```

---

## 6. Dependencies

### NuGet Packages
- No new packages required (reuse existing MediatR, FluentValidation, EF Core)

### Module Dependencies
- Domain → None
- Application → Domain
- Infrastructure → Application, Domain
- API → Application, Infrastructure
- Contracts → None

---

## 7. API Endpoints Summary

### User Self-Service (Authenticated Users)
```
GET    /api/v1/users/me              # Get own profile
PUT    /api/v1/users/me              # Update own profile
PUT    /api/v1/users/me/password     # Change own password
```

### User Administration (Admin Only)
```
GET    /api/v1/users                 # List all users (paginated)
GET    /api/v1/users/{id}            # Get user by ID
PUT    /api/v1/users/{id}            # Update user
PUT    /api/v1/users/{id}/role       # Change user role
POST   /api/v1/users/{id}/deactivate # Deactivate user
POST   /api/v1/users/{id}/activate   # Activate user
```

### User Discovery (Admin/Manager)
```
GET    /api/v1/users/search          # Search users with filters
```

### Request/Response Examples

#### GET /api/v1/users/me
**Response 200 OK**:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "john.doe@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "role": "User",
  "isActive": true,
  "deactivatedAt": null,
  "createdAt": "2026-02-01T10:00:00Z",
  "updatedAt": "2026-02-02T15:30:00Z"
}
```

#### PUT /api/v1/users/me
**Request**:
```json
{
  "firstName": "Jane",
  "lastName": "Smith"
}
```

**Response 200 OK**:
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "email": "john.doe@example.com",
  "firstName": "Jane",
  "lastName": "Smith",
  "role": "User",
  "isActive": true,
  "createdAt": "2026-02-01T10:00:00Z",
  "updatedAt": "2026-02-02T16:00:00Z"
}
```

#### PUT /api/v1/users/me/password
**Request**:
```json
{
  "currentPassword": "OldPass123!",
  "newPassword": "NewSecurePass456!",
  "confirmNewPassword": "NewSecurePass456!"
}
```

**Response 204 No Content**

#### GET /api/v1/users?pageNumber=1&pageSize=20&includeInactive=false
**Response 200 OK**:
```json
{
  "items": [
    {
      "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "email": "admin@example.com",
      "firstName": "Admin",
      "lastName": "User",
      "role": "Admin",
      "isActive": true,
      "createdAt": "2026-01-01T10:00:00Z"
    },
    {
      "id": "7b8c9d10-1234-5678-90ab-cdef12345678",
      "email": "john.doe@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "role": "User",
      "isActive": true,
      "createdAt": "2026-01-15T14:30:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 42,
  "totalPages": 3,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

#### PUT /api/v1/users/{id}/role
**Request**:
```json
{
  "role": "Manager"
}
```

**Response 204 No Content**

#### POST /api/v1/users/{id}/deactivate
**Request**:
```json
{
  "reason": "Employee left the company"
}
```

**Response 204 No Content**

#### GET /api/v1/users/search?searchTerm=john&role=User&isActive=true
**Response 200 OK**:
```json
{
  "items": [
    {
      "id": "7b8c9d10-1234-5678-90ab-cdef12345678",
      "email": "john.doe@example.com",
      "firstName": "John",
      "lastName": "Doe",
      "role": "User",
      "isActive": true,
      "createdAt": "2026-01-15T14:30:00Z"
    }
  ],
  "pageNumber": 1,
  "pageSize": 20,
  "totalCount": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

---

## 8. Risks & Considerations

### Risk 1: Last Admin Protection
**Risk**: Accidentally deactivating or demoting the last admin locks out system administration.

**Mitigation**:
- Business rule in User entity prevents deactivating last admin
- Command handler checks admin count before deactivation
- Unit tests cover this scenario
- Consider adding a "Super Admin" that can't be modified

### Risk 2: Performance with Large User Base
**Risk**: User listing and search may be slow with thousands of users.

**Mitigation**:
- Pagination with reasonable defaults (20 per page)
- Database indexes on Email, Role, IsActive, CreatedAt
- Use `AsNoTracking()` for read-only queries
- Consider caching frequently accessed user lists
- Future: Implement Elasticsearch for advanced search

### Risk 3: Authorization Bypass
**Risk**: Users might access admin endpoints without proper authorization.

**Mitigation**:
- Role-based authorization policies on all admin endpoints
- Integration tests verify authorization
- Resource-based authorization for self-service operations
- Use `[Authorize(Policy = "RequireAdmin")]` attribute

### Risk 4: Password Change Security
**Risk**: Weak password change flow could compromise accounts.

**Mitigation**:
- Require current password verification
- Enforce password complexity rules
- Consider rate limiting password change attempts
- Log all password changes for audit

### Risk 5: Data Exposure
**Risk**: Returning sensitive data in API responses.

**Mitigation**:
- Never return password hashes in responses
- Use DTOs to control what data is exposed
- Different response models for users vs admins if needed
- Implement field-level access control

### Risk 6: Concurrent Updates
**Risk**: Race conditions when updating user data concurrently.

**Mitigation**:
- Use optimistic concurrency (RowVersion in EF Core)
- Unit of Work pattern ensures transaction integrity
- Return appropriate error if concurrent update detected

---

## 9. Testing Strategy

### Unit Tests
**Coverage Target**: 80%+

**Domain Tests**:
- User entity methods (UpdateProfile, ChangeRole, Deactivate, Activate)
- Business rules validation (last admin protection)
- Domain event publication

**Application Tests**:
- Command handlers (success and failure scenarios)
- Query handlers (pagination, filtering)
- Validators (input validation)

### Integration Tests
**API Tests**:
- All endpoints (GET, PUT, POST)
- Authentication and authorization
- Pagination and search
- Error responses (400, 403, 404)
- End-to-end workflows (create user, update, deactivate)

### Manual Testing Checklist
- [ ] User can view and update their own profile
- [ ] User can change their own password
- [ ] User cannot access admin endpoints
- [ ] Admin can list all users
- [ ] Admin can search users by name/email
- [ ] Admin can change user roles
- [ ] Admin can deactivate users
- [ ] Admin cannot deactivate last admin
- [ ] Manager can view user list (read-only)
- [ ] Pagination works correctly
- [ ] Inactive users are excluded by default

---

## 10. Acceptance Criteria

### User Self-Service
- [ ] ✅ Users can view their own profile via GET /api/v1/users/me
- [ ] ✅ Users can update their first and last name via PUT /api/v1/users/me
- [ ] ✅ Users can change their password via PUT /api/v1/users/me/password
- [ ] ✅ Password change requires current password verification
- [ ] ✅ Users cannot access other users' profiles or admin endpoints

### User Administration
- [ ] ✅ Admins can list all users with pagination via GET /api/v1/users
- [ ] ✅ Admins can search users by name, email, role via GET /api/v1/users/search
- [ ] ✅ Admins can get user details by ID via GET /api/v1/users/{id}
- [ ] ✅ Admins can update user information via PUT /api/v1/users/{id}
- [ ] ✅ Admins can change user roles via PUT /api/v1/users/{id}/role
- [ ] ✅ Admins can deactivate users via POST /api/v1/users/{id}/deactivate
- [ ] ✅ Admins can activate users via POST /api/v1/users/{id}/activate
- [ ] ✅ System prevents deactivating the last admin user

### User Discovery
- [ ] ✅ Managers can view user lists (read-only)
- [ ] ✅ Managers can search users for booking assignments

### Performance
- [ ] ✅ User list endpoint responds in < 300ms with 1000 users
- [ ] ✅ Search endpoint responds in < 400ms

### Security
- [ ] ✅ All endpoints require authentication
- [ ] ✅ Admin endpoints require Admin role
- [ ] ✅ Manager endpoints require Manager or Admin role
- [ ] ✅ Users cannot modify other users' data
- [ ] ✅ Password hashes are never exposed in responses

### Testing
- [ ] ✅ 80%+ code coverage
- [ ] ✅ All integration tests pass
- [ ] ✅ All edge cases covered

---

## 11. Implementation Order

Follow this sequence for efficient implementation:

### Phase 1: Domain Foundation (2-3 hours)
1. Add IsActive, DeactivatedAt, DeactivationReason to User entity
2. Implement UpdateProfile(), ChangeRole(), Deactivate(), Activate() methods
3. Create domain events
4. Add business rules and validation
5. Write domain unit tests

### Phase 2: Application Layer (3-4 hours)
1. Create commands and command handlers (UpdateProfile, ChangePassword, etc.)
2. Create queries and query handlers (GetAll, Search)
3. Create validators
4. Extend IUserRepository interface
5. Write application unit tests

### Phase 3: Infrastructure Layer (2-3 hours)
1. Implement new repository methods (GetAll, Search, CountActiveAdmins)
2. Update UserConfiguration with new fields
3. Create and apply migration
4. Test repository methods

### Phase 4: API Layer (2-3 hours)
1. Create UsersController with all endpoints
2. Create request/response models
3. Add authorization policies
4. Add Swagger annotations
5. Test endpoints manually with Postman/Swagger

### Phase 5: Testing (2-3 hours)
1. Write integration tests for all endpoints
2. Test authorization scenarios
3. Test pagination and search
4. Test edge cases (last admin, etc.)
5. Verify code coverage

### Phase 6: Documentation (1 hour)
1. Update API documentation
2. Create user management guide
3. Update architecture documentation

---

## 12. Success Metrics

- ✅ All acceptance criteria met
- ✅ 80%+ code coverage achieved
- ✅ All tests passing (unit + integration)
- ✅ API documented in Swagger
- ✅ Performance targets met
- ✅ Zero security vulnerabilities
- ✅ Code review approved
- ✅ Ready for production deployment

---

## 13. Next Steps After Implementation

Once user management is complete, consider these enhancements:

1. **Email Verification**: Require email verification during registration
2. **Two-Factor Authentication (2FA)**: Add optional 2FA for enhanced security
3. **Audit Logs**: Track all user management actions (who changed what and when)
4. **User Groups**: Create user groups for easier permission management
5. **Advanced Search**: Implement full-text search with Elasticsearch
6. **Bulk Operations**: Import/export users, bulk role changes
7. **User Analytics**: Dashboard showing user activity, login frequency

---

## 14. Handoff to Developer Agent

✅ **Implementation plan complete!**

This plan is ready for implementation by the Developer Agent.

**To proceed, say:**
```
"Switch to Developer Agent and implement the user management module 
following the plan in .ai-agents/outputs/plans/user-management-plan.md"
```

The Developer Agent will:
1. Read this implementation plan
2. Implement each phase in order
3. Track progress in `.ai-agents/outputs/implementations/user-management-progress.md`
4. Create all required files
5. Run tests and verify implementation
6. Signal when ready for code review

**Estimated Total Time**: 12-16 hours
**Complexity**: Medium (builds on existing authentication infrastructure)
**Risk Level**: Low (well-defined requirements, existing patterns)

---

*Plan created by Architect Agent on February 2, 2026*
