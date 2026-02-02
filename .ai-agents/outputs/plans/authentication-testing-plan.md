# Authentication System Test Implementation Plan

**Project**: Meeting Room Booking System API (Collectia.AIDD)  
**Feature**: User Authentication with JWT and Refresh Tokens  
**Technology Stack**: .NET 9, xUnit, Moq, FluentAssertions  
**Architecture**: Clean Architecture (Domain, Application, Infrastructure, API)  
**Date**: February 2, 2026

---

## Table of Contents
1. [Test Strategy Overview](#1-test-strategy-overview)
2. [Unit Tests Plan](#2-unit-tests-plan)
3. [Integration Tests Plan](#3-integration-tests-plan)
4. [Test Implementation Details](#4-test-implementation-details)
5. [Testing Infrastructure Setup](#5-testing-infrastructure-setup)
6. [Test Scenarios Matrix](#6-test-scenarios-matrix)
7. [Mock Strategy](#7-mock-strategy)
8. [Code Coverage Targets](#8-code-coverage-targets)
9. [Implementation Order](#9-implementation-order)
10. [Test Data Strategy](#10-test-data-strategy)
11. [Continuous Testing Considerations](#11-continuous-testing-considerations)
12. [Acceptance Criteria](#12-acceptance-criteria)

---

## 1. Test Strategy Overview

### Testing Pyramid Approach
```
        /\
       /  \      E2E Tests (5%)
      /____\     - Complete user flows
     /      \    - Critical path scenarios
    /        \   
   /  Integration Tests (25%)
  /__________\   - API endpoints
 /            \  - Database operations
/   Unit Tests (70%)
/______________\ - Domain logic
                 - Application handlers
                 - Business rules
```

### Coverage Targets
- **Overall Target**: 80%+
- **Domain Layer**: 90%+ (critical business logic)
- **Application Layer**: 85%+ (use case orchestration)
- **Infrastructure Layer**: 70%+ (data access, external services)
- **API Layer**: 80%+ (controllers, middleware)

### Test Organization Principles
1. **Arrange-Act-Assert (AAA)**: Clear test structure
2. **One assertion per test**: Focused, maintainable tests
3. **Test isolation**: No dependencies between tests
4. **Fast execution**: Unit tests < 100ms, Integration tests < 500ms
5. **Descriptive names**: Test names describe behavior, not implementation

### Naming Conventions
```csharp
// Pattern: [MethodName]_[Scenario]_[ExpectedBehavior]
[Fact]
public void Create_WithValidData_ReturnsSuccessResult()

[Fact]
public void RecordFailedLogin_AfterFifthAttempt_LocksAccount()

[Theory]
[InlineData("invalid-email")]
public void Create_WithInvalidEmail_ReturnsFailureResult(string invalidEmail)
```

### Test Categories
- `[Trait("Category", "Unit")]` - Unit tests
- `[Trait("Category", "Integration")]` - Integration tests
- `[Trait("Category", "E2E")]` - End-to-end tests
- `[Trait("Priority", "Critical")]` - Critical path tests

---

## 2. Unit Tests Plan

### 2.1 Domain Layer Tests

#### 2.1.1 User Entity Tests
**File**: `tests/Collectia.AIDD.UnitTests/Domain/Entities/UserTests.cs`

**Test Class**: `UserTests`

**Test Methods**:
```csharp
public class UserTests
{
    // Creation Tests
    [Fact] void Create_WithValidData_ReturnsSuccessResult()
    [Fact] void Create_WithValidData_GeneratesUserId()
    [Fact] void Create_WithValidData_RaisesUserRegisteredEvent()
    [Fact] void Create_WithEmptyFirstName_ReturnsFailureResult()
    [Fact] void Create_WithEmptyLastName_ReturnsFailureResult()
    [Fact] void Create_WithFirstNameExceeding100Characters_ReturnsFailureResult()
    [Fact] void Create_WithLastNameExceeding100Characters_ReturnsFailureResult()
    [Fact] void Create_TrimsFirstAndLastName()
    [Fact] void Create_WithoutRole_DefaultsToUserRole()
    
    // Failed Login Attempts Tests
    [Fact] void RecordFailedLogin_FirstAttempt_IncrementsFailedLoginAttempts()
    [Fact] void RecordFailedLogin_FirstAttempt_UpdatesUpdatedAt()
    [Fact] void RecordFailedLogin_FifthAttempt_LocksAccount()
    [Fact] void RecordFailedLogin_FifthAttempt_SetsLockedUntilTo30MinutesInFuture()
    [Fact] void RecordFailedLogin_FifthAttempt_RaisesAccountLockedEvent()
    [Theory]
    [InlineData(1), InlineData(2), InlineData(3), InlineData(4)]
    void RecordFailedLogin_BeforeFifthAttempt_DoesNotLockAccount(int attempts)
    
    // Account Locking Tests
    [Fact] void IsCurrentlyLocked_WhenAccountIsLocked_AndLockedUntilIsFuture_ReturnsTrue()
    [Fact] void IsCurrentlyLocked_WhenAccountIsLocked_AndLockedUntilIsPast_ReturnsFalse()
    [Fact] void IsCurrentlyLocked_WhenAccountIsNotLocked_ReturnsFalse()
    [Fact] void LockAccount_WhenNotLocked_LocksAccountSuccessfully()
    [Fact] void LockAccount_WhenAlreadyLocked_ReturnsFailureResult()
    [Fact] void UnlockAccount_WhenLocked_UnlocksAccountSuccessfully()
    [Fact] void UnlockAccount_WhenLocked_ResetsFailedLoginAttempts()
    [Fact] void UnlockAccount_WhenLocked_ClearsLockedUntil()
    [Fact] void UnlockAccount_WhenNotLocked_ReturnsFailureResult()
    
    // Password Update Tests
    [Fact] void UpdatePassword_WithNewHashedPassword_UpdatesPasswordHash()
    [Fact] void UpdatePassword_UpdatesUpdatedAt()
    
    // Profile Update Tests
    [Fact] void UpdateProfile_WithValidData_UpdatesFirstAndLastName()
    [Fact] void UpdateProfile_TrimsFirstAndLastName()
    [Fact] void UpdateProfile_WithEmptyFirstName_ReturnsFailureResult()
    [Fact] void UpdateProfile_WithEmptyLastName_ReturnsFailureResult()
    [Fact] void UpdateProfile_WithFirstNameExceeding100Characters_ReturnsFailureResult()
    [Fact] void UpdateProfile_WithLastNameExceeding100Characters_ReturnsFailureResult()
    [Fact] void UpdateProfile_UpdatesUpdatedAt()
    
    // Login Success Tests
    [Fact] void ResetFailedLoginAttempts_ResetsAttemptsToZero()
    [Fact] void ResetFailedLoginAttempts_RaisesUserLoggedInEvent()
    [Fact] void ResetFailedLoginAttempts_UpdatesUpdatedAt()
    
    // Domain Events Tests
    [Fact] void ClearDomainEvents_RemovesAllDomainEvents()
    [Fact] void DomainEvents_ReturnsReadOnlyCollection()
}
```

**Test Implementation Example**:
```csharp
public class UserTests
{
    [Fact]
    public void Create_WithValidData_ReturnsSuccessResult()
    {
        // Arrange
        var email = Email.Create("test@example.com").Value;
        var password = HashedPassword.Create("hashedpassword123").Value;
        var firstName = "John";
        var lastName = "Doe";

        // Act
        var result = User.Create(email, password, firstName, lastName);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Email.Should().Be(email);
        result.Value.FirstName.Should().Be(firstName);
        result.Value.LastName.Should().Be(lastName);
        result.Value.Role.Should().Be(UserRole.User);
    }

    [Fact]
    public void RecordFailedLogin_FifthAttempt_LocksAccount()
    {
        // Arrange
        var user = CreateValidUser();
        user.RecordFailedLogin();
        user.RecordFailedLogin();
        user.RecordFailedLogin();
        user.RecordFailedLogin();

        // Act
        user.RecordFailedLogin(); // 5th attempt

        // Assert
        user.IsLocked.Should().BeTrue();
        user.LockedUntil.Should().NotBeNull();
        user.LockedUntil.Should().BeCloseTo(DateTime.UtcNow.AddMinutes(30), TimeSpan.FromSeconds(1));
        user.DomainEvents.Should().ContainSingle(e => e is AccountLockedEvent);
    }

    private User CreateValidUser()
    {
        var email = Email.Create("test@example.com").Value;
        var password = HashedPassword.Create("hashedpassword123").Value;
        return User.Create(email, password, "John", "Doe").Value;
    }
}
```

---

#### 2.1.2 RefreshToken Entity Tests
**File**: `tests/Collectia.AIDD.UnitTests/Domain/Entities/RefreshTokenTests.cs`

**Test Class**: `RefreshTokenTests`

**Test Methods**:
```csharp
public class RefreshTokenTests
{
    // Creation Tests
    [Fact] void Create_WithValidData_ReturnsSuccessResult()
    [Fact] void Create_WithValidData_GeneratesTokenId()
    [Fact] void Create_WithValidData_SetsCreatedAt()
    [Fact] void Create_WithEmptyUserId_ReturnsFailureResult()
    [Fact] void Create_WithEmptyToken_ReturnsFailureResult()
    [Fact] void Create_WithWhitespaceToken_ReturnsFailureResult()
    [Fact] void Create_WithExpirationInPast_ReturnsFailureResult()
    [Fact] void Create_WithExpirationInFuture_ReturnsSuccessResult()
    
    // Validation Properties Tests
    [Fact] void IsExpired_WhenExpirationDateIsPast_ReturnsTrue()
    [Fact] void IsExpired_WhenExpirationDateIsFuture_ReturnsFalse()
    [Fact] void IsRevoked_WhenRevokedAtIsNull_ReturnsFalse()
    [Fact] void IsRevoked_WhenRevokedAtHasValue_ReturnsTrue()
    [Fact] void IsValid_WhenNotExpiredAndNotRevoked_ReturnsTrue()
    [Fact] void IsValid_WhenExpired_ReturnsFalse()
    [Fact] void IsValid_WhenRevoked_ReturnsFalse()
    [Fact] void IsValid_WhenExpiredAndRevoked_ReturnsFalse()
    
    // Revocation Tests
    [Fact] void Revoke_WhenValid_RevokesTokenSuccessfully()
    [Fact] void Revoke_WhenValid_SetsRevokedAtToCurrentTime()
    [Fact] void Revoke_WhenAlreadyRevoked_ReturnsFailureResult()
    [Fact] void Revoke_WhenExpired_ReturnsFailureResult()
}
```

---

#### 2.1.3 Value Object Tests

**File**: `tests/Collectia.AIDD.UnitTests/Domain/ValueObjects/EmailTests.cs`

**Test Methods**:
```csharp
public class EmailTests
{
    // Valid Email Tests
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.com")]
    [InlineData("user+tag@domain.co.uk")]
    [InlineData("123@numbers.com")]
    void Create_WithValidEmail_ReturnsSuccessResult(string validEmail)
    
    // Invalid Email Tests
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("notanemail")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user@domain")]
    [InlineData("user name@domain.com")]
    void Create_WithInvalidEmail_ReturnsFailureResult(string invalidEmail)
    
    // Edge Cases
    [Fact] void Create_WithEmptyString_ReturnsFailureResult()
    [Fact] void Create_WithEmailExceeding255Characters_ReturnsFailureResult()
    [Fact] void Create_ConvertsEmailToLowerCase()
    [Fact] void Create_TrimsWhitespace()
    
    // Equality Tests
    [Fact] void Equals_WithSameValue_ReturnsTrue()
    [Fact] void Equals_WithDifferentValue_ReturnsFalse()
    [Fact] void GetHashCode_WithSameValue_ReturnsSameHashCode()
    [Fact] void ImplicitOperator_ConvertsToString()
}
```

**File**: `tests/Collectia.AIDD.UnitTests/Domain/ValueObjects/HashedPasswordTests.cs`

**Test Methods**:
```csharp
public class HashedPasswordTests
{
    [Fact] void Create_WithValidHash_ReturnsSuccessResult()
    [Fact] void Create_WithEmptyHash_ReturnsFailureResult()
    [Fact] void Create_WithWhitespaceHash_ReturnsFailureResult()
    [Fact] void Equals_WithSameValue_ReturnsTrue()
    [Fact] void Equals_WithDifferentValue_ReturnsFalse()
    [Fact] void ImplicitOperator_ConvertsToString()
}
```

---

#### 2.1.4 Domain Events Tests

**File**: `tests/Collectia.AIDD.UnitTests/Domain/Events/UserRegisteredEventTests.cs`

**Test Methods**:
```csharp
public class UserRegisteredEventTests
{
    [Fact] void Constructor_CreatesEventWithUserId()
    [Fact] void Constructor_CreatesEventWithEmail()
    [Fact] void Constructor_GeneratesEventId()
    [Fact] void Constructor_SetsOccurredOn()
    [Fact] void OccurredOn_IsUtcNow()
}
```

**File**: `tests/Collectia.AIDD.UnitTests/Domain/Events/UserLoggedInEventTests.cs`

**File**: `tests/Collectia.AIDD.UnitTests/Domain/Events/AccountLockedEventTests.cs`

---

### 2.2 Application Layer Tests

#### 2.2.1 Command Handler Tests

**File**: `tests/Collectia.AIDD.UnitTests/Application/UseCases/Authentication/Commands/RegisterUserCommandHandlerTests.cs`

**Test Class**: `RegisterUserCommandHandlerTests`

**Test Methods**:
```csharp
public class RegisterUserCommandHandlerTests
{
    // Success Scenarios
    [Fact] async Task Handle_WithValidCommand_ReturnsSuccessResult()
    [Fact] async Task Handle_WithValidCommand_CreatesUserInRepository()
    [Fact] async Task Handle_WithValidCommand_HashesPassword()
    [Fact] async Task Handle_WithValidCommand_GeneratesAccessToken()
    [Fact] async Task Handle_WithValidCommand_GeneratesRefreshToken()
    [Fact] async Task Handle_WithValidCommand_SavesRefreshTokenToRepository()
    [Fact] async Task Handle_WithValidCommand_CommitsUnitOfWork()
    
    // Failure Scenarios
    [Fact] async Task Handle_WithExistingEmail_ReturnsFailureResult()
    [Fact] async Task Handle_WithInvalidEmail_ReturnsFailureResult()
    [Fact] async Task Handle_WhenRepositoryThrowsException_ReturnsFailureResult()
    [Fact] async Task Handle_WhenUnitOfWorkFails_DoesNotSaveData()
}
```

**Test Implementation Example**:
```csharp
public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
    private readonly Mock<IPasswordHasherService> _passwordHasherMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
        _passwordHasherMock = new Mock<IPasswordHasherService>();
        _tokenServiceMock = new Mock<ITokenService>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();

        _handler = new RegisterUserCommandHandler(
            _userRepositoryMock.Object,
            _refreshTokenRepositoryMock.Object,
            _passwordHasherMock.Object,
            _tokenServiceMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ReturnsSuccessResult()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "test@example.com",
            "SecurePassword123!",
            "John",
            "Doe");

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        _passwordHasherMock
            .Setup(x => x.HashPassword(command.Password))
            .Returns(HashedPassword.Create("hashedpassword").Value);

        _tokenServiceMock
            .Setup(x => x.GenerateAccessToken(It.IsAny<User>()))
            .Returns("access-token");

        _tokenServiceMock
            .Setup(x => x.GenerateRefreshToken())
            .Returns("refresh-token");

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.AccessToken.Should().Be("access-token");
        result.Value.RefreshToken.Should().Be("refresh-token");

        _userRepositoryMock.Verify(x => x.AddAsync(
            It.IsAny<User>(), 
            It.IsAny<CancellationToken>()), Times.Once);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithExistingEmail_ReturnsFailureResult()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "existing@example.com",
            "SecurePassword123!",
            "John",
            "Doe");

        var existingUser = CreateUser();
        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingUser);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already registered");

        _userRepositoryMock.Verify(x => x.AddAsync(
            It.IsAny<User>(), 
            It.IsAny<CancellationToken>()), Times.Never);
    }
}
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Application/UseCases/Authentication/Commands/LoginCommandHandlerTests.cs`

**Test Methods**:
```csharp
public class LoginCommandHandlerTests
{
    // Success Scenarios
    [Fact] async Task Handle_WithValidCredentials_ReturnsSuccessResult()
    [Fact] async Task Handle_WithValidCredentials_GeneratesAccessToken()
    [Fact] async Task Handle_WithValidCredentials_GeneratesRefreshToken()
    [Fact] async Task Handle_WithValidCredentials_ResetsFailedLoginAttempts()
    [Fact] async Task Handle_WithValidCredentials_SavesRefreshToken()
    [Fact] async Task Handle_WithValidCredentials_CommitsUnitOfWork()
    
    // Failure Scenarios
    [Fact] async Task Handle_WithNonExistentEmail_ReturnsFailureResult()
    [Fact] async Task Handle_WithInvalidPassword_ReturnsFailureResult()
    [Fact] async Task Handle_WithInvalidPassword_RecordsFailedLoginAttempt()
    [Fact] async Task Handle_WithLockedAccount_ReturnsFailureResult()
    [Fact] async Task Handle_WithLockedAccount_DoesNotGenerateTokens()
    [Fact] async Task Handle_WithFifthFailedAttempt_LocksAccount()
    
    // Edge Cases
    [Fact] async Task Handle_WithAccountLockedUntilPast_AllowsLogin()
}
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Application/UseCases/Authentication/Commands/RefreshTokenCommandHandlerTests.cs`

**Test Methods**:
```csharp
public class RefreshTokenCommandHandlerTests
{
    [Fact] async Task Handle_WithValidRefreshToken_ReturnsSuccessResult()
    [Fact] async Task Handle_WithValidRefreshToken_GeneratesNewAccessToken()
    [Fact] async Task Handle_WithValidRefreshToken_GeneratesNewRefreshToken()
    [Fact] async Task Handle_WithValidRefreshToken_RevokesOldRefreshToken()
    [Fact] async Task Handle_WithValidRefreshToken_SavesNewRefreshToken()
    [Fact] async Task Handle_WithInvalidRefreshToken_ReturnsFailureResult()
    [Fact] async Task Handle_WithExpiredRefreshToken_ReturnsFailureResult()
    [Fact] async Task Handle_WithRevokedRefreshToken_ReturnsFailureResult()
    [Fact] async Task Handle_WithNonExistentRefreshToken_ReturnsFailureResult()
}
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Application/UseCases/Authentication/Commands/LogoutCommandHandlerTests.cs`

**Test Methods**:
```csharp
public class LogoutCommandHandlerTests
{
    [Fact] async Task Handle_WithValidRefreshToken_RevokesToken()
    [Fact] async Task Handle_WithValidRefreshToken_CommitsUnitOfWork()
    [Fact] async Task Handle_WithValidRefreshToken_ReturnsSuccessResult()
    [Fact] async Task Handle_WithInvalidRefreshToken_ReturnsFailureResult()
    [Fact] async Task Handle_WithNonExistentRefreshToken_ReturnsFailureResult()
    [Fact] async Task Handle_WithAlreadyRevokedToken_ReturnsFailureResult()
}
```

---

#### 2.2.2 Query Handler Tests

**File**: `tests/Collectia.AIDD.UnitTests/Application/UseCases/Authentication/Queries/GetCurrentUserQueryHandlerTests.cs`

**Test Methods**:
```csharp
public class GetCurrentUserQueryHandlerTests
{
    [Fact] async Task Handle_WithValidUserId_ReturnsUserDto()
    [Fact] async Task Handle_WithValidUserId_MapsUserCorrectly()
    [Fact] async Task Handle_WithNonExistentUserId_ReturnsFailureResult()
    [Fact] async Task Handle_WithEmptyUserId_ReturnsFailureResult()
}
```

---

#### 2.2.3 Validator Tests

**File**: `tests/Collectia.AIDD.UnitTests/Application/Validators/RegisterUserValidatorTests.cs`

**Test Methods**:
```csharp
public class RegisterUserValidatorTests
{
    // Email Validation
    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.co.uk")]
    void Validate_WithValidEmail_PassesValidation(string email)
    
    [Theory]
    [InlineData("")]
    [InlineData("invalid-email")]
    [InlineData("@example.com")]
    void Validate_WithInvalidEmail_FailsValidation(string email)
    
    [Fact] void Validate_WithMissingEmail_FailsValidation()
    
    // Password Validation
    [Theory]
    [InlineData("SecurePass123!")]
    [InlineData("MyP@ssw0rd")]
    void Validate_WithValidPassword_PassesValidation(string password)
    
    [Theory]
    [InlineData("short")]
    [InlineData("nouppercase1!")]
    [InlineData("NOLOWERCASE1!")]
    [InlineData("NoSpecialChar1")]
    [InlineData("NoNumber!")]
    void Validate_WithInvalidPassword_FailsValidation(string password)
    
    [Fact] void Validate_WithMissingPassword_FailsValidation()
    
    // Name Validation
    [Fact] void Validate_WithValidFirstAndLastName_PassesValidation()
    [Fact] void Validate_WithMissingFirstName_FailsValidation()
    [Fact] void Validate_WithMissingLastName_FailsValidation()
    [Fact] void Validate_WithFirstNameExceeding100Characters_FailsValidation()
    [Fact] void Validate_WithLastNameExceeding100Characters_FailsValidation()
}
```

**Test Implementation Example**:
```csharp
public class RegisterUserValidatorTests
{
    private readonly RegisterUserValidator _validator;

    public RegisterUserValidatorTests()
    {
        _validator = new RegisterUserValidator();
    }

    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.com")]
    public void Validate_WithValidEmail_PassesValidation(string email)
    {
        // Arrange
        var command = new RegisterUserCommand(
            email,
            "SecurePass123!",
            "John",
            "Doe");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("short")]
    [InlineData("nouppercase1!")]
    [InlineData("NOLOWERCASE1!")]
    public void Validate_WithInvalidPassword_FailsValidation(string password)
    {
        // Arrange
        var command = new RegisterUserCommand(
            "test@example.com",
            password,
            "John",
            "Doe");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }
}
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Application/Validators/LoginValidatorTests.cs`

**Test Methods**:
```csharp
public class LoginValidatorTests
{
    [Fact] void Validate_WithValidEmailAndPassword_PassesValidation()
    [Fact] void Validate_WithInvalidEmail_FailsValidation()
    [Fact] void Validate_WithMissingEmail_FailsValidation()
    [Fact] void Validate_WithMissingPassword_FailsValidation()
}
```

---

### 2.3 Infrastructure Layer Tests

#### 2.3.1 Service Tests

**File**: `tests/Collectia.AIDD.UnitTests/Infrastructure/Services/TokenServiceTests.cs`

**Test Methods**:
```csharp
public class TokenServiceTests
{
    // Access Token Tests
    [Fact] void GenerateAccessToken_WithValidUser_ReturnsToken()
    [Fact] void GenerateAccessToken_ContainsUserId()
    [Fact] void GenerateAccessToken_ContainsEmail()
    [Fact] void GenerateAccessToken_ContainsRole()
    [Fact] void GenerateAccessToken_ContainsExpiration()
    [Fact] void GenerateAccessToken_TokenExpiresIn15Minutes()
    
    // Refresh Token Tests
    [Fact] void GenerateRefreshToken_ReturnsBase64String()
    [Fact] void GenerateRefreshToken_ReturnsUniqueTokens()
    [Fact] void GenerateRefreshToken_TokenLengthIsValid()
    
    // Validation Tests
    [Fact] void ValidateToken_WithValidToken_ReturnsUserId()
    [Fact] void ValidateToken_WithExpiredToken_ReturnsNull()
    [Fact] void ValidateToken_WithInvalidSignature_ReturnsNull()
    [Fact] void ValidateToken_WithMalformedToken_ReturnsNull()
}
```

**Test Implementation Example**:
```csharp
public class TokenServiceTests
{
    private readonly TokenService _tokenService;
    private readonly string _jwtSecret = "ThisIsAVerySecureSecretKeyForTestingPurposes12345!";
    private readonly string _issuer = "TestIssuer";
    private readonly string _audience = "TestAudience";

    public TokenServiceTests()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string>
            {
                ["Jwt:Secret"] = _jwtSecret,
                ["Jwt:Issuer"] = _issuer,
                ["Jwt:Audience"] = _audience,
                ["Jwt:AccessTokenExpirationMinutes"] = "15",
                ["Jwt:RefreshTokenExpirationDays"] = "7"
            })
            .Build();

        _tokenService = new TokenService(configuration);
    }

    [Fact]
    public void GenerateAccessToken_WithValidUser_ReturnsToken()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var token = _tokenService.GenerateAccessToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Split('.').Should().HaveCount(3); // JWT format
    }

    [Fact]
    public void GenerateAccessToken_ContainsUserId()
    {
        // Arrange
        var user = CreateUser();

        // Act
        var token = _tokenService.GenerateAccessToken(user);
        var userId = _tokenService.ValidateToken(token);

        // Assert
        userId.Should().Be(user.Id);
    }

    private User CreateUser()
    {
        var email = Email.Create("test@example.com").Value;
        var password = HashedPassword.Create("hashedpassword").Value;
        return User.Create(email, password, "John", "Doe").Value;
    }
}
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Infrastructure/Services/PasswordHasherServiceTests.cs`

**Test Methods**:
```csharp
public class PasswordHasherServiceTests
{
    [Fact] void HashPassword_WithValidPassword_ReturnsHashedPassword()
    [Fact] void HashPassword_WithSamePassword_ReturnsDifferentHashes()
    [Fact] void HashPassword_ReturnsValidBCryptHash()
    [Fact] void VerifyPassword_WithCorrectPassword_ReturnsTrue()
    [Fact] void VerifyPassword_WithIncorrectPassword_ReturnsFalse()
    [Fact] void VerifyPassword_WithMalformedHash_ReturnsFalse()
    
    [Theory]
    [InlineData("short")]
    [InlineData("averylongpasswordthatexceedsthenormallength")]
    void HashPassword_WithVariousLengths_HashesSuccessfully(string password)
}
```

---

#### 2.3.2 Repository Tests (In-Memory Database)

**File**: `tests/Collectia.AIDD.UnitTests/Infrastructure/Persistence/Repositories/UserRepositoryTests.cs`

**Test Methods**:
```csharp
public class UserRepositoryTests : IDisposable
{
    // CRUD Operations
    [Fact] async Task AddAsync_WithValidUser_AddsUserToDatabase()
    [Fact] async Task GetByIdAsync_WithExistingUser_ReturnsUser()
    [Fact] async Task GetByIdAsync_WithNonExistentUser_ReturnsNull()
    [Fact] async Task GetByEmailAsync_WithExistingEmail_ReturnsUser()
    [Fact] async Task GetByEmailAsync_WithNonExistentEmail_ReturnsNull()
    [Fact] async Task Update_WithModifiedUser_UpdatesDatabase()
    [Fact] async Task Delete_WithExistingUser_RemovesFromDatabase()
    
    // Query Tests
    [Fact] async Task GetAllAsync_ReturnsAllUsers()
    [Fact] async Task GetAllAsync_WithEmptyDatabase_ReturnsEmptyList()
    
    // Email Uniqueness
    [Fact] async Task GetByEmailAsync_IsCaseInsensitive()
}
```

**Test Implementation Example with In-Memory Database**:
```csharp
public class UserRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new UserRepository(_context);
    }

    [Fact]
    public async Task AddAsync_WithValidUser_AddsUserToDatabase()
    {
        // Arrange
        var user = CreateUser();

        // Act
        await _repository.AddAsync(user);
        await _context.SaveChangesAsync();

        // Assert
        var savedUser = await _repository.GetByIdAsync(user.Id);
        savedUser.Should().NotBeNull();
        savedUser!.Email.Value.Should().Be(user.Email.Value);
    }

    [Fact]
    public async Task GetByEmailAsync_WithExistingEmail_ReturnsUser()
    {
        // Arrange
        var user = CreateUser();
        await _repository.AddAsync(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetByEmailAsync(user.Email);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(user.Id);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }

    private User CreateUser()
    {
        var email = Email.Create($"test{Guid.NewGuid()}@example.com").Value;
        var password = HashedPassword.Create("hashedpassword").Value;
        return User.Create(email, password, "John", "Doe").Value;
    }
}
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Infrastructure/Persistence/Repositories/RefreshTokenRepositoryTests.cs`

**Test Methods**:
```csharp
public class RefreshTokenRepositoryTests : IDisposable
{
    [Fact] async Task AddAsync_WithValidToken_AddsTokenToDatabase()
    [Fact] async Task GetByTokenAsync_WithExistingToken_ReturnsToken()
    [Fact] async Task GetByTokenAsync_WithNonExistentToken_ReturnsNull()
    [Fact] async Task GetByUserIdAsync_ReturnsAllUserTokens()
    [Fact] async Task Update_WithRevokedToken_UpdatesDatabase()
    [Fact] async Task RevokeAllUserTokens_RevokesAllTokensForUser()
}
```

---

## 3. Integration Tests Plan

### 3.1 API Controller Tests

**File**: `tests/Collectia.AIDD.IntegrationTests/Api/Controllers/V1/AuthenticationControllerTests.cs`

**Test Class**: `AuthenticationControllerTests : IClassFixture<WebApplicationFactory<Program>>`

**Test Methods**:
```csharp
public class AuthenticationControllerTests
{
    // POST /api/v1/auth/register
    [Fact] async Task Register_WithValidData_ReturnsCreatedWithTokens()
    [Fact] async Task Register_WithValidData_Returns201StatusCode()
    [Fact] async Task Register_WithInvalidEmail_ReturnsBadRequest()
    [Fact] async Task Register_WithWeakPassword_ReturnsBadRequest()
    [Fact] async Task Register_WithDuplicateEmail_ReturnsConflict()
    [Fact] async Task Register_WithMissingFields_ReturnsBadRequest()
    [Fact] async Task Register_CreatesUserInDatabase()
    
    // POST /api/v1/auth/login
    [Fact] async Task Login_WithValidCredentials_ReturnsOkWithTokens()
    [Fact] async Task Login_WithValidCredentials_Returns200StatusCode()
    [Fact] async Task Login_WithInvalidEmail_ReturnsUnauthorized()
    [Fact] async Task Login_WithInvalidPassword_ReturnsUnauthorized()
    [Fact] async Task Login_WithLockedAccount_ReturnsForbidden()
    [Fact] async Task Login_AfterFiveFailedAttempts_LocksAccount()
    [Fact] async Task Login_WithLockedAccountAfter30Minutes_AllowsLogin()
    
    // POST /api/v1/auth/refresh
    [Fact] async Task RefreshToken_WithValidToken_ReturnsOkWithNewTokens()
    [Fact] async Task RefreshToken_WithValidToken_Returns200StatusCode()
    [Fact] async Task RefreshToken_WithInvalidToken_ReturnsUnauthorized()
    [Fact] async Task RefreshToken_WithExpiredToken_ReturnsUnauthorized()
    [Fact] async Task RefreshToken_WithRevokedToken_ReturnsUnauthorized()
    [Fact] async Task RefreshToken_RevokesOldToken()
    [Fact] async Task RefreshToken_CreatesNewRefreshToken()
    
    // POST /api/v1/auth/logout
    [Fact] async Task Logout_WithValidToken_ReturnsNoContent()
    [Fact] async Task Logout_WithValidToken_Returns204StatusCode()
    [Fact] async Task Logout_WithValidToken_RevokesRefreshToken()
    [Fact] async Task Logout_WithInvalidToken_ReturnsUnauthorized()
    [Fact] async Task Logout_WithAlreadyRevokedToken_ReturnsBadRequest()
    
    // GET /api/v1/auth/me
    [Fact] async Task GetCurrentUser_WithValidToken_ReturnsOkWithUserData()
    [Fact] async Task GetCurrentUser_WithValidToken_Returns200StatusCode()
    [Fact] async Task GetCurrentUser_WithoutToken_ReturnsUnauthorized()
    [Fact] async Task GetCurrentUser_WithInvalidToken_ReturnsUnauthorized()
    [Fact] async Task GetCurrentUser_WithExpiredToken_ReturnsUnauthorized()
}
```

**Test Implementation Example**:
```csharp
public class AuthenticationControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AuthenticationControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database for testing
                services.AddDbContext<ApplicationDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDatabase");
                });

                // Ensure database is created
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                db.Database.EnsureCreated();
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ReturnsCreatedWithTokens()
    {
        // Arrange
        var request = new RegisterUserRequest
        {
            Email = "newuser@example.com",
            Password = "SecurePass123!",
            FirstName = "John",
            LastName = "Doe"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        // Act
        var response = await _client.PostAsync("/api/v1/auth/register", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var responseContent = await response.Content.ReadAsStringAsync();
        var authResult = JsonSerializer.Deserialize<AuthenticationResponse>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        authResult.Should().NotBeNull();
        authResult!.AccessToken.Should().NotBeNullOrEmpty();
        authResult.RefreshToken.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Login_AfterFiveFailedAttempts_LocksAccount()
    {
        // Arrange - Register a user first
        await RegisterTestUser("locktest@example.com", "SecurePass123!");

        var loginRequest = new LoginRequest
        {
            Email = "locktest@example.com",
            Password = "WrongPassword!"
        };

        // Act - Attempt login 5 times with wrong password
        for (int i = 0; i < 5; i++)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(loginRequest),
                Encoding.UTF8,
                "application/json");

            await _client.PostAsync("/api/v1/auth/login", content);
        }

        // Attempt login with correct password (should be locked)
        loginRequest.Password = "SecurePass123!";
        var finalContent = new StringContent(
            JsonSerializer.Serialize(loginRequest),
            Encoding.UTF8,
            "application/json");

        var response = await _client.PostAsync("/api/v1/auth/login", finalContent);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    private async Task<AuthenticationResponse> RegisterTestUser(string email, string password)
    {
        var request = new RegisterUserRequest
        {
            Email = email,
            Password = password,
            FirstName = "Test",
            LastName = "User"
        };

        var content = new StringContent(
            JsonSerializer.Serialize(request),
            Encoding.UTF8,
            "application/json");

        var response = await _client.PostAsync("/api/v1/auth/register", content);
        var responseContent = await response.Content.ReadAsStringAsync();

        return JsonSerializer.Deserialize<AuthenticationResponse>(
            responseContent,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })!;
    }
}
```

---

### 3.2 Database Integration Tests

**File**: `tests/Collectia.AIDD.IntegrationTests/Infrastructure/Persistence/DatabaseTests.cs`

**Test Methods**:
```csharp
public class DatabaseTests
{
    // Migration Tests
    [Fact] async Task Database_CanApplyMigrations()
    [Fact] async Task Database_MigrationsAreIdempotent()
    
    // Entity Configuration Tests
    [Fact] async Task UserConfiguration_EmailIsConvertedCorrectly()
    [Fact] async Task UserConfiguration_HashedPasswordIsConvertedCorrectly()
    [Fact] async Task UserConfiguration_EmailHasUniqueIndex()
    [Fact] async Task RefreshTokenConfiguration_TokenHasUniqueIndex()
    
    // Foreign Key Tests
    [Fact] async Task RefreshToken_CascadesOnUserDeletion()
    
    // Query Tests
    [Fact] async Task Database_CanQueryUserByEmail()
    [Fact] async Task Database_CanQueryRefreshTokenByToken()
}
```

---

### 3.3 End-to-End Scenario Tests

**File**: `tests/Collectia.AIDD.IntegrationTests/Scenarios/AuthenticationFlowTests.cs`

**Test Methods**:
```csharp
public class AuthenticationFlowTests
{
    [Fact] async Task CompleteFlow_RegisterLoginRefreshLogout_Succeeds()
    [Fact] async Task AccountLockoutFlow_FiveFailedAttemptsLocksAccount()
    [Fact] async Task AccountUnlockFlow_AccountUnlocksAfter30Minutes()
    [Fact] async Task TokenExpirationFlow_ExpiredTokenRequiresRefresh()
    [Fact] async Task ConcurrentLogin_FromMultipleDevices_GeneratesUniqueTokens()
}
```

**Test Implementation Example**:
```csharp
[Fact]
public async Task CompleteFlow_RegisterLoginRefreshLogout_Succeeds()
{
    // Step 1: Register
    var registerRequest = new RegisterUserRequest
    {
        Email = "flowtest@example.com",
        Password = "SecurePass123!",
        FirstName = "Flow",
        LastName = "Test"
    };

    var registerResponse = await PostAsync("/api/v1/auth/register", registerRequest);
    registerResponse.StatusCode.Should().Be(HttpStatusCode.Created);
    
    var registerResult = await DeserializeResponse<AuthenticationResponse>(registerResponse);
    var initialAccessToken = registerResult.AccessToken;
    var initialRefreshToken = registerResult.RefreshToken;

    // Step 2: Get current user with access token
    _client.DefaultRequestHeaders.Authorization = 
        new AuthenticationHeaderValue("Bearer", initialAccessToken);
    
    var userResponse = await _client.GetAsync("/api/v1/auth/me");
    userResponse.StatusCode.Should().Be(HttpStatusCode.OK);

    // Step 3: Refresh token
    var refreshRequest = new RefreshTokenRequest
    {
        RefreshToken = initialRefreshToken
    };

    var refreshResponse = await PostAsync("/api/v1/auth/refresh", refreshRequest);
    refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    
    var refreshResult = await DeserializeResponse<AuthenticationResponse>(refreshResponse);
    var newAccessToken = refreshResult.AccessToken;
    var newRefreshToken = refreshResult.RefreshToken;

    newAccessToken.Should().NotBe(initialAccessToken);
    newRefreshToken.Should().NotBe(initialRefreshToken);

    // Step 4: Logout
    var logoutRequest = new LogoutRequest
    {
        RefreshToken = newRefreshToken
    };

    var logoutResponse = await PostAsync("/api/v1/auth/logout", logoutRequest);
    logoutResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

    // Step 5: Verify token is revoked
    var retryRefreshResponse = await PostAsync("/api/v1/auth/refresh", logoutRequest);
    retryRefreshResponse.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
}
```

---

## 4. Test Implementation Details

### 4.1 File Structure

```
tests/
├── Collectia.AIDD.UnitTests/
│   ├── Domain/
│   │   ├── Entities/
│   │   │   ├── UserTests.cs
│   │   │   └── RefreshTokenTests.cs
│   │   ├── ValueObjects/
│   │   │   ├── EmailTests.cs
│   │   │   └── HashedPasswordTests.cs
│   │   └── Events/
│   │       ├── UserRegisteredEventTests.cs
│   │       ├── UserLoggedInEventTests.cs
│   │       └── AccountLockedEventTests.cs
│   ├── Application/
│   │   ├── UseCases/
│   │   │   └── Authentication/
│   │   │       ├── Commands/
│   │   │       │   ├── RegisterUserCommandHandlerTests.cs
│   │   │       │   ├── LoginCommandHandlerTests.cs
│   │   │       │   ├── RefreshTokenCommandHandlerTests.cs
│   │   │       │   └── LogoutCommandHandlerTests.cs
│   │   │       └── Queries/
│   │   │           └── GetCurrentUserQueryHandlerTests.cs
│   │   └── Validators/
│   │       ├── RegisterUserValidatorTests.cs
│   │       └── LoginValidatorTests.cs
│   ├── Infrastructure/
│   │   ├── Services/
│   │   │   ├── TokenServiceTests.cs
│   │   │   └── PasswordHasherServiceTests.cs
│   │   └── Persistence/
│   │       └── Repositories/
│   │           ├── UserRepositoryTests.cs
│   │           └── RefreshTokenRepositoryTests.cs
│   ├── Helpers/
│   │   ├── UserBuilder.cs
│   │   ├── RefreshTokenBuilder.cs
│   │   └── TestDataGenerator.cs
│   └── Collectia.AIDD.UnitTests.csproj
│
└── Collectia.AIDD.IntegrationTests/
    ├── Api/
    │   └── Controllers/
    │       └── V1/
    │           └── AuthenticationControllerTests.cs
    ├── Infrastructure/
    │   └── Persistence/
    │       └── DatabaseTests.cs
    ├── Scenarios/
    │   └── AuthenticationFlowTests.cs
    ├── Fixtures/
    │   ├── WebApplicationFactoryFixture.cs
    │   └── DatabaseFixture.cs
    ├── Helpers/
    │   ├── HttpClientExtensions.cs
    │   └── TestAuthenticationHelper.cs
    └── Collectia.AIDD.IntegrationTests.csproj
```

---

### 4.2 Test Data Builders

**File**: `tests/Collectia.AIDD.UnitTests/Helpers/UserBuilder.cs`

```csharp
public class UserBuilder
{
    private Email _email = Email.Create("test@example.com").Value;
    private HashedPassword _password = HashedPassword.Create("hashedpassword123").Value;
    private string _firstName = "John";
    private string _lastName = "Doe";
    private UserRole _role = UserRole.User;
    private int _failedLoginAttempts = 0;
    private bool _isLocked = false;

    public UserBuilder WithEmail(string email)
    {
        _email = Email.Create(email).Value;
        return this;
    }

    public UserBuilder WithPassword(string password)
    {
        _password = HashedPassword.Create(password).Value;
        return this;
    }

    public UserBuilder WithName(string firstName, string lastName)
    {
        _firstName = firstName;
        _lastName = lastName;
        return this;
    }

    public UserBuilder WithRole(UserRole role)
    {
        _role = role;
        return this;
    }

    public UserBuilder WithFailedLoginAttempts(int attempts)
    {
        _failedLoginAttempts = attempts;
        return this;
    }

    public UserBuilder AsLocked()
    {
        _isLocked = true;
        return this;
    }

    public User Build()
    {
        var user = User.Create(_email, _password, _firstName, _lastName, _role).Value;

        // Use reflection to set private properties for testing
        for (int i = 0; i < _failedLoginAttempts; i++)
        {
            user.RecordFailedLogin();
        }

        return user;
    }
}
```

**Usage**:
```csharp
var user = new UserBuilder()
    .WithEmail("admin@example.com")
    .WithRole(UserRole.Admin)
    .WithFailedLoginAttempts(3)
    .Build();
```

---

**File**: `tests/Collectia.AIDD.UnitTests/Helpers/RefreshTokenBuilder.cs`

```csharp
public class RefreshTokenBuilder
{
    private Guid _userId = Guid.NewGuid();
    private string _token = Convert.ToBase64String(Guid.NewGuid().ToByteArray());
    private DateTime _expiresAt = DateTime.UtcNow.AddDays(7);

    public RefreshTokenBuilder ForUser(Guid userId)
    {
        _userId = userId;
        return this;
    }

    public RefreshTokenBuilder WithToken(string token)
    {
        _token = token;
        return this;
    }

    public RefreshTokenBuilder ExpiresAt(DateTime expiresAt)
    {
        _expiresAt = expiresAt;
        return this;
    }

    public RefreshTokenBuilder Expired()
    {
        _expiresAt = DateTime.UtcNow.AddDays(-1);
        return this;
    }

    public RefreshToken Build()
    {
        return RefreshToken.Create(_userId, _token, _expiresAt).Value;
    }
}
```

---

## 5. Testing Infrastructure Setup

### 5.1 Required NuGet Packages

**File**: `tests/Collectia.AIDD.UnitTests/Collectia.AIDD.UnitTests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <!-- Test Framework -->
    <PackageReference Include="xunit" Version="2.9.0" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    
    <!-- Mocking -->
    <PackageReference Include="Moq" Version="4.20.70" />
    
    <!-- Assertions -->
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
    
    <!-- In-Memory Database -->
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="9.0.0" />
    
    <!-- Test Data Generation -->
    <PackageReference Include="Bogus" Version="35.6.1" />
    
    <!-- Code Coverage -->
    <PackageReference Include="coverlet.collector" Version="6.0.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\Collectia.AIDD.Domain\Collectia.AIDD.Domain.csproj" />
    <ProjectReference Include="..\..\src\Collectia.AIDD.Application\Collectia.AIDD.Application.csproj" />
    <ProjectReference Include="..\..\src\Collectia.AIDD.Infrastructure\Collectia.AIDD.Infrastructure.csproj" />
  </ItemGroup>

</Project>
```

---

**File**: `tests/Collectia.AIDD.IntegrationTests/Collectia.AIDD.IntegrationTests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
    <IsTestProject>true</IsTestProject>
  </PropertyGroup>

  <ItemGroup>
    <!-- Test Framework -->
    <PackageReference Include="xunit" Version="2.9.0" />
    <PackageReference Include="xunit.runner.visualstudio" Version="2.8.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
    
    <!-- Assertions -->
    <PackageReference Include="FluentAssertions" Version="6.12.0" />
    
    <!-- Integration Testing -->
    <PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="9.0.0" />
    
    <!-- In-Memory Database -->
    <PackageReference Include="Microsoft.EntityFrameworkCore.InMemory" Version="9.0.0" />
    
    <!-- Test Data Generation -->
    <PackageReference Include="Bogus" Version="35.6.1" />
    
    <!-- Code Coverage -->
    <PackageReference Include="coverlet.collector" Version="6.0.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
    </PackageReference>
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\Collectia.AIDD.Api\Collectia.AIDD.Api.csproj" />
    <ProjectReference Include="..\..\src\Collectia.AIDD.Application\Collectia.AIDD.Application.csproj" />
    <ProjectReference Include="..\..\src\Collectia.AIDD.Infrastructure\Collectia.AIDD.Infrastructure.csproj" />
  </ItemGroup>

</Project>
```

---

### 5.2 Test Fixtures and Helpers

**File**: `tests/Collectia.AIDD.IntegrationTests/Fixtures/WebApplicationFactoryFixture.cs`

```csharp
public class WebApplicationFactoryFixture : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remove existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));

            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add in-memory database
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseInMemoryDatabase($"TestDb_{Guid.NewGuid()}");
            });

            // Build service provider and create database
            var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var scopedServices = scope.ServiceProvider;
            var db = scopedServices.GetRequiredService<ApplicationDbContext>();

            db.Database.EnsureCreated();
        });

        builder.UseEnvironment("Testing");
    }
}
```

---

**File**: `tests/Collectia.AIDD.IntegrationTests/Helpers/HttpClientExtensions.cs`

```csharp
public static class HttpClientExtensions
{
    public static async Task<HttpResponseMessage> PostAsJsonAsync<T>(
        this HttpClient client,
        string requestUri,
        T content)
    {
        var json = JsonSerializer.Serialize(content);
        var httpContent = new StringContent(json, Encoding.UTF8, "application/json");
        return await client.PostAsync(requestUri, httpContent);
    }

    public static async Task<T?> ReadAsJsonAsync<T>(this HttpContent content)
    {
        var json = await content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
    }

    public static void SetBearerToken(this HttpClient client, string token)
    {
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", token);
    }
}
```

---

**File**: `tests/Collectia.AIDD.IntegrationTests/Helpers/TestAuthenticationHelper.cs`

```csharp
public static class TestAuthenticationHelper
{
    public static async Task<AuthenticationResponse> RegisterUserAsync(
        HttpClient client,
        string email = "test@example.com",
        string password = "SecurePass123!",
        string firstName = "Test",
        string lastName = "User")
    {
        var request = new RegisterUserRequest
        {
            Email = email,
            Password = password,
            FirstName = firstName,
            LastName = lastName
        };

        var response = await client.PostAsJsonAsync("/api/v1/auth/register", request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsJsonAsync<AuthenticationResponse>() 
            ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    public static async Task<AuthenticationResponse> LoginUserAsync(
        HttpClient client,
        string email,
        string password)
    {
        var request = new LoginRequest
        {
            Email = email,
            Password = password
        };

        var response = await client.PostAsJsonAsync("/api/v1/auth/login", request);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsJsonAsync<AuthenticationResponse>()
            ?? throw new InvalidOperationException("Failed to deserialize response");
    }

    public static string GenerateTestJwtToken(Guid userId, string email, UserRole role)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes("ThisIsATestSecretKeyForTestingPurposes12345!");

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, role.ToString())
            }),
            Expires = DateTime.UtcNow.AddMinutes(15),
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
```

---

## 6. Test Scenarios Matrix

| Feature | Test Type | Test Class | Test Count | Priority |
|---------|-----------|------------|------------|----------|
| **User Entity** | Unit | UserTests | 35 | Critical |
| RefreshToken Entity | Unit | RefreshTokenTests | 17 | Critical |
| Email Value Object | Unit | EmailTests | 12 | High |
| HashedPassword Value Object | Unit | HashedPasswordTests | 6 | High |
| Domain Events | Unit | *EventTests | 15 | Medium |
| **Register Command** | Unit | RegisterUserCommandHandlerTests | 8 | Critical |
| **Login Command** | Unit | LoginCommandHandlerTests | 10 | Critical |
| Refresh Token Command | Unit | RefreshTokenCommandHandlerTests | 8 | Critical |
| Logout Command | Unit | LogoutCommandHandlerTests | 6 | High |
| Get Current User Query | Unit | GetCurrentUserQueryHandlerTests | 4 | High |
| Register Validator | Unit | RegisterUserValidatorTests | 14 | High |
| Login Validator | Unit | LoginValidatorTests | 4 | High |
| Token Service | Unit | TokenServiceTests | 11 | Critical |
| Password Hasher Service | Unit | PasswordHasherServiceTests | 7 | Critical |
| User Repository | Unit | UserRepositoryTests | 9 | High |
| RefreshToken Repository | Unit | RefreshTokenRepositoryTests | 6 | High |
| **Authentication API** | Integration | AuthenticationControllerTests | 27 | Critical |
| Database Configuration | Integration | DatabaseTests | 8 | High |
| **E2E Scenarios** | Integration | AuthenticationFlowTests | 5 | Critical |
| **Total** | | | **212** | |

---

## 7. Mock Strategy

### 7.1 What to Mock

**Always Mock**:
- External services (email, SMS)
- Database repositories (in unit tests)
- Time providers (DateTime.UtcNow)
- Configuration settings
- Third-party APIs

**Never Mock**:
- Domain entities (test real instances)
- Value objects (test real instances)
- DTOs
- Result types
- Exceptions

### 7.2 Mocking Approach by Layer

#### Domain Layer
- **No mocking**: Test real domain entities and value objects
- **Reason**: Domain logic is critical and must be tested with real implementations

#### Application Layer
- **Mock repositories**: `IUserRepository`, `IRefreshTokenRepository`
- **Mock services**: `ITokenService`, `IPasswordHasherService`, `IEmailService`
- **Mock infrastructure**: `IUnitOfWork`, `IDateTime`
- **Don't mock**: Domain entities, validators, DTOs

#### Infrastructure Layer
- **Mock external services**: Email providers, SMS gateways
- **Use in-memory database**: For repository tests
- **Don't mock**: EF Core DbContext in integration tests

#### API Layer (Integration Tests)
- **Use real implementations**: Controllers, middleware, services
- **Mock external dependencies**: Email services
- **Use in-memory database**: For isolated testing

### 7.3 Mock Setup Examples

```csharp
// Repository Mock - Setup successful operation
_userRepositoryMock
    .Setup(x => x.GetByEmailAsync(It.IsAny<Email>(), It.IsAny<CancellationToken>()))
    .ReturnsAsync((User?)null);

// Repository Mock - Setup exception
_userRepositoryMock
    .Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
    .ThrowsAsync(new DbUpdateException());

// Service Mock - Return specific value
_tokenServiceMock
    .Setup(x => x.GenerateAccessToken(It.IsAny<User>()))
    .Returns("mock-access-token");

// Service Mock - Verify method was called
_unitOfWorkMock.Verify(
    x => x.SaveChangesAsync(It.IsAny<CancellationToken>()),
    Times.Once);

// Service Mock - Verify method was never called
_emailServiceMock.Verify(
    x => x.SendEmailAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()),
    Times.Never);
```

---

## 8. Code Coverage Targets

### 8.1 Overall Targets

| Layer | Target | Critical Components Target |
|-------|--------|----------------------------|
| **Domain** | 90%+ | 95%+ (User, RefreshToken) |
| **Application** | 85%+ | 90%+ (Command handlers) |
| **Infrastructure** | 70%+ | 80%+ (TokenService, PasswordHasher) |
| **API** | 80%+ | 85%+ (Controllers) |
| **Overall** | 80%+ | - |

### 8.2 Coverage Exclusions

**Exclude from coverage**:
- Auto-generated code (migrations, designer files)
- EF Core configurations (entity type configurations)
- Program.cs (startup configuration)
- DTOs (simple data containers)
- Extension methods that wrap framework methods
- Private constructors for EF Core

### 8.3 Running Coverage Reports

```powershell
# Run tests with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura

# Generate HTML report (requires reportgenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool

reportgenerator `
  -reports:"**/coverage.cobertura.xml" `
  -targetdir:"coverage-report" `
  -reporttypes:Html

# Open report
start coverage-report/index.html
```

### 8.4 Coverage Thresholds in CI/CD

```xml
<!-- Directory.Build.props -->
<PropertyGroup>
  <CoverletOutputFormat>cobertura</CoverletOutputFormat>
  <Threshold>80</Threshold>
  <ThresholdType>line</ThresholdType>
  <ThresholdStat>total</ThresholdStat>
</PropertyGroup>
```

---

## 9. Implementation Order

### Phase 1: Critical Path Tests (Week 1)
**Priority**: Highest  
**Goal**: Ensure core authentication functionality works

1. **Domain Layer**
   - [ ] User entity tests (UserTests.cs) - 4 hours
   - [ ] RefreshToken entity tests (RefreshTokenTests.cs) - 2 hours
   - [ ] Email value object tests (EmailTests.cs) - 2 hours
   - [ ] HashedPassword tests (HashedPasswordTests.cs) - 1 hour

2. **Application Layer - Command Handlers**
   - [ ] RegisterUserCommandHandlerTests - 4 hours
   - [ ] LoginCommandHandlerTests - 4 hours
   - [ ] RefreshTokenCommandHandlerTests - 3 hours

3. **Infrastructure Services**
   - [ ] TokenServiceTests - 3 hours
   - [ ] PasswordHasherServiceTests - 2 hours

**Total: ~25 hours / 1 week**

---

### Phase 2: API Integration Tests (Week 2)
**Priority**: High  
**Goal**: Ensure API endpoints work correctly

4. **Integration Tests Setup**
   - [ ] WebApplicationFactoryFixture - 2 hours
   - [ ] HttpClientExtensions - 1 hour
   - [ ] TestAuthenticationHelper - 2 hours

5. **API Controller Tests**
   - [ ] POST /register tests - 3 hours
   - [ ] POST /login tests - 4 hours
   - [ ] POST /refresh tests - 3 hours
   - [ ] POST /logout tests - 2 hours
   - [ ] GET /me tests - 2 hours

**Total: ~19 hours**

---

### Phase 3: Validation and Security Tests (Week 3)
**Priority**: High  
**Goal**: Ensure security and validation logic

6. **Validators**
   - [ ] RegisterUserValidatorTests - 3 hours
   - [ ] LoginValidatorTests - 2 hours

7. **Security Features**
   - [ ] Account lockout tests - 3 hours
   - [ ] Token expiration tests - 2 hours
   - [ ] Token revocation tests - 2 hours

8. **Domain Events**
   - [ ] UserRegisteredEventTests - 1 hour
   - [ ] UserLoggedInEventTests - 1 hour
   - [ ] AccountLockedEventTests - 1 hour

**Total: ~15 hours**

---

### Phase 4: Repository and Database Tests (Week 4)
**Priority**: Medium  
**Goal**: Ensure data persistence works correctly

9. **Repository Tests**
   - [ ] UserRepositoryTests - 4 hours
   - [ ] RefreshTokenRepositoryTests - 3 hours

10. **Database Tests**
    - [ ] Migration tests - 2 hours
    - [ ] Entity configuration tests - 3 hours

**Total: ~12 hours**

---

### Phase 5: End-to-End Scenarios and Edge Cases (Week 5)
**Priority**: Medium  
**Goal**: Test complete user flows and edge cases

11. **E2E Scenarios**
    - [ ] Complete registration → login → refresh → logout flow - 3 hours
    - [ ] Account lockout flow - 2 hours
    - [ ] Account unlock flow - 2 hours
    - [ ] Concurrent login flow - 2 hours

12. **Edge Cases**
    - [ ] Boundary value tests - 2 hours
    - [ ] Error handling tests - 2 hours
    - [ ] Race condition tests - 2 hours

**Total: ~15 hours**

---

### Phase 6: Test Infrastructure and Quality (Week 6)
**Priority**: Low  
**Goal**: Improve test maintainability and reliability

13. **Test Helpers and Builders**
    - [ ] UserBuilder - 1 hour
    - [ ] RefreshTokenBuilder - 1 hour
    - [ ] TestDataGenerator (Bogus) - 2 hours

14. **Code Coverage**
    - [ ] Set up coverage reporting - 1 hour
    - [ ] Analyze and fill gaps - 4 hours
    - [ ] Document exclusions - 1 hour

15. **Test Documentation**
    - [ ] Update test README - 2 hours
    - [ ] Add test examples - 2 hours

**Total: ~14 hours**

---

**Grand Total: ~100 hours (6 weeks)**

---

## 10. Test Data Strategy

### 10.1 Valid Test Users

```csharp
public static class TestUsers
{
    public static class Valid
    {
        public const string Email = "test@example.com";
        public const string Password = "SecurePass123!";
        public const string FirstName = "John";
        public const string LastName = "Doe";

        public static RegisterUserCommand CreateRegisterCommand() =>
            new(Email, Password, FirstName, LastName);

        public static User CreateUser()
        {
            var email = Email.Create(Email).Value;
            var password = HashedPassword.Create("hashed" + Password).Value;
            return User.Create(email, password, FirstName, LastName).Value;
        }
    }

    public static class Admin
    {
        public const string Email = "admin@example.com";
        public const string Password = "AdminPass123!";
        public const string FirstName = "Admin";
        public const string LastName = "User";

        public static User CreateAdminUser()
        {
            var email = Email.Create(Email).Value;
            var password = HashedPassword.Create("hashed" + Password).Value;
            return User.Create(email, password, FirstName, LastName, UserRole.Admin).Value;
        }
    }
}
```

### 10.2 Invalid Input Examples

```csharp
public static class InvalidTestData
{
    public static class Emails
    {
        public const string Empty = "";
        public const string Whitespace = "   ";
        public const string MissingAtSymbol = "notanemail.com";
        public const string MissingDomain = "user@";
        public const string MissingLocal = "@example.com";
        public const string WithSpaces = "user name@example.com";
        public const string TooLong = "a" + new string('b', 250) + "@example.com"; // 256+ chars
    }

    public static class Passwords
    {
        public const string TooShort = "Short1!";
        public const string NoUppercase = "lowercase123!";
        public const string NoLowercase = "UPPERCASE123!";
        public const string NoDigit = "NoNumberHere!";
        public const string NoSpecialChar = "NoSpecialChar123";
    }

    public static class Names
    {
        public const string Empty = "";
        public const string TooLong = new string('a', 101); // 101 characters
        public const string OnlyWhitespace = "   ";
    }
}
```

### 10.3 Boundary Conditions

```csharp
public static class BoundaryTestData
{
    // Email boundaries
    public const string MinValidEmail = "a@b.c"; // Minimum valid email
    public const string MaxValidEmail = // 255 characters
        "averylongemailaddressthatistechnicallyvalibutunusuallylong" +
        "@" +
        "averylongdomainthatistechnicallyvalibutunusuallylong.com";

    // Password boundaries
    public const string MinValidPassword = "Pass123!"; // 8 characters
    public const string MaxValidPassword = new string('P', 100) + "1!"; // 102 chars

    // Name boundaries
    public const string MinValidName = "A"; // 1 character
    public const string MaxValidName = new string('A', 100); // 100 characters

    // Failed login attempts
    public const int MaxFailedLoginAttempts = 5;
    public const int LockoutDurationMinutes = 30;

    // Token expiration
    public const int AccessTokenExpirationMinutes = 15;
    public const int RefreshTokenExpirationDays = 7;
}
```

### 10.4 Using Bogus for Test Data

**File**: `tests/Collectia.AIDD.UnitTests/Helpers/TestDataGenerator.cs`

```csharp
using Bogus;

public static class TestDataGenerator
{
    private static readonly Faker _faker = new Faker();

    public static string GenerateEmail() =>
        _faker.Internet.Email();

    public static string GeneratePassword() =>
        _faker.Internet.Password(10, false, "\\w", "Aa1!");

    public static string GenerateFirstName() =>
        _faker.Name.FirstName();

    public static string GenerateLastName() =>
        _faker.Name.LastName();

    public static RegisterUserCommand GenerateRegisterCommand() =>
        new(
            GenerateEmail(),
            GeneratePassword(),
            GenerateFirstName(),
            GenerateLastName());

    public static User GenerateUser()
    {
        var email = Email.Create(GenerateEmail()).Value;
        var password = HashedPassword.Create($"hashed{GeneratePassword()}").Value;
        var firstName = GenerateFirstName();
        var lastName = GenerateLastName();

        return User.Create(email, password, firstName, lastName).Value;
    }

    public static List<User> GenerateUsers(int count) =>
        Enumerable.Range(0, count)
            .Select(_ => GenerateUser())
            .ToList();
}
```

---

## 11. Continuous Testing Considerations

### 11.1 Test Execution Time Targets

| Test Type | Target per Test | Total Suite Target |
|-----------|----------------|-------------------|
| Unit Test | < 100ms | < 30 seconds |
| Integration Test | < 500ms | < 2 minutes |
| E2E Test | < 2 seconds | < 10 seconds |
| **Total** | - | **< 3 minutes** |

### 11.2 Parallelization Strategy

**xUnit Configuration** (`xunit.runner.json`):
```json
{
  "$schema": "https://xunit.net/schema/current/xunit.runner.schema.json",
  "parallelizeAssembly": true,
  "parallelizeTestCollections": true,
  "maxParallelThreads": 4,
  "diagnosticMessages": false,
  "methodDisplay": "method"
}
```

**Collection Fixtures for Shared Resources**:
```csharp
[CollectionDefinition("Database")]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    // This class has no code, and is never created.
    // Its purpose is simply to be the place to apply [CollectionDefinition]
}

[Collection("Database")]
public class UserRepositoryTests
{
    private readonly DatabaseFixture _fixture;

    public UserRepositoryTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    // Tests...
}
```

### 11.3 Test Isolation

**Database Isolation**:
- Each integration test uses a unique in-memory database name
- Database is created at test start and deleted at test end
- No shared state between tests

**Unit Test Isolation**:
- Each test creates its own instances
- Mocks are created per test method
- No static shared state

**Example**:
```csharp
public class UserRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly UserRepository _repository;

    public UserRepositoryTests()
    {
        // Unique database per test instance
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        _repository = new UserRepository(_context);
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
```

### 11.4 Database Cleanup Between Tests

**Approach 1: New Database Per Test** (Recommended for in-memory)
```csharp
// Each test gets a fresh database
var dbName = $"TestDb_{Guid.NewGuid()}";
var options = new DbContextOptionsBuilder<ApplicationDbContext>()
    .UseInMemoryDatabase(databaseName: dbName)
    .Options;
```

**Approach 2: Clean Database Per Test**
```csharp
public async Task CleanDatabaseAsync()
{
    await _context.Users.ExecuteDeleteAsync();
    await _context.RefreshTokens.ExecuteDeleteAsync();
    await _context.SaveChangesAsync();
}
```

### 11.5 CI/CD Integration

**GitHub Actions Workflow** (`.github/workflows/tests.yml`):
```yaml
name: Tests

on:
  push:
    branches: [ main, develop ]
  pull_request:
    branches: [ main, develop ]

jobs:
  test:
    runs-on: ubuntu-latest
    
    steps:
    - uses: actions/checkout@v4
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v4
      with:
        dotnet-version: '9.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
    
    - name: Run Unit Tests
      run: |
        dotnet test tests/Collectia.AIDD.UnitTests \
          --no-build \
          --configuration Release \
          --logger "trx;LogFileName=unit-tests.trx" \
          /p:CollectCoverage=true \
          /p:CoverletOutputFormat=cobertura
    
    - name: Run Integration Tests
      run: |
        dotnet test tests/Collectia.AIDD.IntegrationTests \
          --no-build \
          --configuration Release \
          --logger "trx;LogFileName=integration-tests.trx"
    
    - name: Generate Coverage Report
      run: |
        dotnet tool install -g dotnet-reportgenerator-globaltool
        reportgenerator \
          -reports:"**/coverage.cobertura.xml" \
          -targetdir:"coverage-report" \
          -reporttypes:"Html;Cobertura"
    
    - name: Upload Coverage Report
      uses: codecov/codecov-action@v3
      with:
        files: ./coverage-report/Cobertura.xml
        fail_ci_if_error: true
    
    - name: Check Coverage Threshold
      run: |
        COVERAGE=$(grep -oP 'line-rate="\K[^"]+' coverage-report/Cobertura.xml)
        COVERAGE_PERCENT=$(echo "$COVERAGE * 100" | bc)
        echo "Code coverage: $COVERAGE_PERCENT%"
        if (( $(echo "$COVERAGE_PERCENT < 80" | bc -l) )); then
          echo "Coverage is below 80% threshold"
          exit 1
        fi
```

---

## 12. Acceptance Criteria

### 12.1 Test Completion Checklist

#### Domain Layer
- [ ] All User entity tests implemented (35 tests)
- [ ] All RefreshToken entity tests implemented (17 tests)
- [ ] All value object tests implemented (18 tests)
- [ ] All domain event tests implemented (15 tests)
- [ ] Domain layer coverage ≥ 90%

#### Application Layer
- [ ] All command handler tests implemented (32 tests)
- [ ] All query handler tests implemented (4 tests)
- [ ] All validator tests implemented (18 tests)
- [ ] Application layer coverage ≥ 85%

#### Infrastructure Layer
- [ ] TokenService tests implemented (11 tests)
- [ ] PasswordHasherService tests implemented (7 tests)
- [ ] Repository tests implemented (15 tests)
- [ ] Infrastructure layer coverage ≥ 70%

#### API Layer
- [ ] Authentication controller tests implemented (27 tests)
- [ ] Database integration tests implemented (8 tests)
- [ ] E2E scenario tests implemented (5 tests)
- [ ] API layer coverage ≥ 80%

### 12.2 Quality Gates

- [ ] **All tests passing**: 100% pass rate
- [ ] **No flaky tests**: Tests pass consistently on multiple runs
- [ ] **Test execution time**: Total suite < 3 minutes
- [ ] **Code coverage**: Overall ≥ 80%
- [ ] **No test warnings**: Zero xUnit warnings
- [ ] **Documentation**: All complex tests have clear comments

### 12.3 Code Review Checklist

- [ ] Tests follow AAA (Arrange-Act-Assert) pattern
- [ ] Test names are descriptive and follow convention
- [ ] Each test has single, clear assertion
- [ ] Mocks are properly configured and verified
- [ ] Test data is realistic and relevant
- [ ] Edge cases are covered
- [ ] Error scenarios are tested
- [ ] Tests are isolated and independent
- [ ] No hardcoded values (use constants/helpers)
- [ ] Test classes are organized logically

### 12.4 Performance Criteria

- [ ] Unit test average execution time < 100ms
- [ ] Integration test average execution time < 500ms
- [ ] No memory leaks in test execution
- [ ] Test database cleanup is efficient
- [ ] Parallel execution works correctly

### 12.5 Security Testing

- [ ] Password hashing is tested
- [ ] Token validation is tested
- [ ] Account lockout mechanism is tested
- [ ] Token expiration is tested
- [ ] Token revocation is tested
- [ ] Input validation is tested
- [ ] SQL injection protection is verified

### 12.6 Documentation

- [ ] Test strategy document completed
- [ ] Test README in test projects
- [ ] Complex test scenarios documented
- [ ] Test data strategy documented
- [ ] Mock strategy documented
- [ ] CI/CD integration documented

### 12.7 Final Sign-Off Criteria

#### Must Have (Blocking)
- [ ] All critical path tests implemented and passing (Phase 1-2)
- [ ] Code coverage ≥ 80%
- [ ] No failing tests
- [ ] CI/CD pipeline runs successfully
- [ ] Security tests passing

#### Should Have (Non-Blocking)
- [ ] All validation tests implemented (Phase 3)
- [ ] All repository tests implemented (Phase 4)
- [ ] Test documentation completed
- [ ] Code coverage ≥ 85%

#### Nice to Have
- [ ] All E2E scenarios implemented (Phase 5)
- [ ] Test helpers and builders (Phase 6)
- [ ] Performance benchmarks
- [ ] Load testing

---

## Summary

This comprehensive test implementation plan provides:

1. **212 total test cases** covering all layers of the authentication system
2. **Clear prioritization** with a 6-week implementation schedule
3. **Detailed test examples** showing exact implementation patterns
4. **Test infrastructure** with fixtures, helpers, and builders
5. **Quality metrics** with specific coverage targets and acceptance criteria
6. **CI/CD integration** for automated testing
7. **Best practices** for test organization, naming, and isolation

### Key Metrics
- **Total Tests**: 212
- **Implementation Time**: ~100 hours (6 weeks)
- **Coverage Target**: 80%+ overall
- **Execution Time Target**: < 3 minutes

### Implementation Approach
- **Test-Driven**: Follow TDD where possible (write tests first)
- **Incremental**: Implement in priority order (critical path first)
- **Quality-Focused**: Ensure high-quality, maintainable tests
- **Documented**: Clear examples and documentation throughout

### Next Steps
1. Review and approve this plan
2. Set up test infrastructure (NuGet packages, fixtures)
3. Begin Phase 1: Critical Path Tests (Domain + Core Handlers)
4. Implement tests incrementally following the priority order
5. Monitor coverage and adjust as needed
6. Conduct code reviews for test quality
7. Integrate with CI/CD pipeline

---

**Document Version**: 1.0  
**Last Updated**: February 2, 2026  
**Owner**: Senior Software Architect  
**Status**: Ready for Implementation
