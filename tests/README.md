# Test Suite README

## Quick Start

### Run All Tests
```bash
# From solution root
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Run Specific Test Categories
```bash
# Unit tests only
dotnet test tests/Collectia.AIDD.UnitTests

# Integration tests only
dotnet test tests/Collectia.AIDD.IntegrationTests

# Specific test class
dotnet test --filter "FullyQualifiedName~LoginCommandHandlerTests"

# Specific test method
dotnet test --filter "Name~WithValidCredentials"
```

## Test Organization

```
tests/
├── Collectia.AIDD.UnitTests/
│   ├── Application/
│   │   ├── UseCases/
│   │   │   ├── Authentication/
│   │   │   │   ├── Commands/
│   │   │   │   │   ├── LoginCommandHandlerTests.cs
│   │   │   │   │   ├── LogoutCommandHandlerTests.cs
│   │   │   │   │   ├── RefreshTokenCommandHandlerTests.cs
│   │   │   │   │   └── RegisterUserCommandHandlerTests.cs
│   │   │   │   └── Queries/
│   │   │   │       └── GetCurrentUserQueryHandlerTests.cs
│   │   │   └── Users/
│   │   │       ├── Commands/
│   │   │       │   ├── ActivateUserCommandHandlerTests.cs
│   │   │       │   ├── ChangePasswordCommandHandlerTests.cs
│   │   │       │   ├── DeactivateUserCommandHandlerTests.cs
│   │   │       │   └── UpdateUserProfileCommandHandlerTests.cs
│   │   │       └── Queries/
│   │   │           └── GetUserByIdQueryHandlerTests.cs
│   │   └── Validators/
│   │       ├── ChangePasswordValidatorTests.cs
│   │       ├── DeactivateUserValidatorTests.cs
│   │       ├── LoginValidatorTests.cs
│   │       ├── RegisterUserValidatorTests.cs
│   │       └── UpdateUserProfileValidatorTests.cs
│   ├── Domain/
│   │   ├── Entities/
│   │   │   ├── UserTests.cs
│   │   │   └── RefreshTokenTests.cs
│   │   └── ValueObjects/
│   │       ├── EmailTests.cs
│   │       └── HashedPasswordTests.cs
│   ├── Infrastructure/
│   │   └── Services/
│   │       ├── PasswordHasherServiceTests.cs
│   │       └── TokenServiceTests.cs
│   └── Helpers/
│       └── TestDataBuilder.cs
│
└── Collectia.AIDD.IntegrationTests/
    ├── Api/
    │   └── AuthenticationControllerTests.cs
    └── Helpers/
        └── CustomWebApplicationFactory.cs
```

## Test Writing Guidelines

### 1. Naming Conventions

**Test Class Naming**
```csharp
public class {ClassUnderTest}Tests
```

**Test Method Naming**
```csharp
public void {MethodName}_{Scenario}_{ExpectedOutcome}()
```

Examples:
- `Handle_WithValidData_ShouldSucceed()`
- `Create_WithInvalidEmail_ShouldFail()`
- `Validate_WithEmptyPassword_ShouldReturnError()`

### 2. Test Structure (AAA Pattern)

```csharp
[Fact]
public async Task TestName()
{
    // Arrange - Set up test data and mocks
    var user = TestDataBuilder.CreateValidUser();
    var command = new SomeCommand();
    
    _repositoryMock
        .Setup(x => x.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
        .ReturnsAsync(user);
    
    // Act - Execute the method under test
    var result = await _handler.Handle(command, CancellationToken.None);
    
    // Assert - Verify the outcome
    result.IsSuccess.Should().BeTrue();
    result.Value.Should().NotBeNull();
    
    _repositoryMock.Verify(
        x => x.Update(It.IsAny<User>()),
        Times.Once);
}
```

### 3. Use Test Data Builders

```csharp
// Good ✅
var user = TestDataBuilder.CreateValidUser();
var email = TestDataBuilder.CreateValidEmail();
var token = TestDataBuilder.CreateValidRefreshToken(user.Id);

// Avoid ❌
var user = new User(/* manual construction */);
```

### 4. Fluent Assertions

```csharp
// Good ✅
result.IsSuccess.Should().BeTrue();
result.Error.Should().Contain("expected text");
user.DomainEvents.Should().HaveCount(1);
list.Should().ContainSingle(x => x.Id == expectedId);

// Avoid ❌
Assert.True(result.IsSuccess);
Assert.Contains("expected text", result.Error);
```

### 5. Mock Verification

```csharp
// Verify method was called
_repositoryMock.Verify(
    x => x.Update(It.IsAny<User>()),
    Times.Once);

// Verify method was never called
_repositoryMock.Verify(
    x => x.Delete(It.IsAny<User>()),
    Times.Never);

// Verify with specific arguments
_repositoryMock.Verify(
    x => x.GetByIdAsync(specificId, It.IsAny<CancellationToken>()),
    Times.Once);
```

### 6. Theory Tests for Multiple Scenarios

```csharp
[Theory]
[InlineData("", "Empty email")]
[InlineData("  ", "Whitespace email")]
[InlineData(null, "Null email")]
public void Validate_WithInvalidEmail_ShouldFail(string email, string scenario)
{
    // Arrange
    var command = new Command { Email = email };
    
    // Act
    var result = _validator.Validate(command);
    
    // Assert
    result.IsValid.Should().BeFalse($"scenario: {scenario}");
}
```

## Common Test Scenarios

### Command Handler Tests

```csharp
public class SomeCommandHandlerTests
{
    private readonly Mock<IRepository> _repositoryMock;
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly SomeCommandHandler _handler;
    
    public SomeCommandHandlerTests()
    {
        _repositoryMock = new Mock<IRepository>();
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _handler = new SomeCommandHandler(
            _repositoryMock.Object,
            _unitOfWorkMock.Object);
    }
    
    [Fact]
    public async Task Handle_WithValidData_ShouldSucceed()
    {
        // Test implementation
    }
    
    [Fact]
    public async Task Handle_WithInvalidData_ShouldFail()
    {
        // Test implementation
    }
}
```

### Validator Tests

```csharp
public class SomeValidatorTests
{
    private readonly SomeValidator _validator;
    
    public SomeValidatorTests()
    {
        _validator = new SomeValidator();
    }
    
    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new Command { /* valid data */ };
        
        // Act
        var result = _validator.Validate(command);
        
        // Assert
        result.IsValid.Should().BeTrue();
    }
}
```

### Integration Tests

```csharp
public class SomeControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    
    public SomeControllerTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }
    
    [Fact]
    public async Task Endpoint_WithValidData_ShouldReturn200()
    {
        // Arrange
        var request = new Request { /* data */ };
        
        // Act
        var response = await _client.PostAsJsonAsync("/api/endpoint", request);
        
        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<Response>();
        result.Should().NotBeNull();
    }
}
```

## Debugging Tests

### Visual Studio
1. Right-click on test → Debug Test
2. Set breakpoints in test or implementation
3. Use Test Explorer to view results

### VS Code
1. Install C# Dev Kit extension
2. Use Test Explorer in sidebar
3. Click debug icon next to test

### Command Line
```bash
# Run with verbose output
dotnet test --logger "console;verbosity=detailed"

# Run specific test
dotnet test --filter "FullyQualifiedName~TestName"
```

## Test Coverage

### Generate Coverage Report
```bash
# Install coverage tools
dotnet tool install -g dotnet-reportgenerator-globaltool

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Generate HTML report
reportgenerator \
  -reports:"**/coverage.cobertura.xml" \
  -targetdir:"coveragereport" \
  -reporttypes:Html

# Open report
start coveragereport/index.html  # Windows
open coveragereport/index.html   # Mac
```

### Current Coverage Targets
- **Domain Layer**: >85%
- **Application Layer**: >80%
- **Infrastructure Layer**: >75%
- **Overall**: >75%

## Continuous Integration

### GitHub Actions Example
```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '9.0.x'
      - name: Restore dependencies
        run: dotnet restore
      - name: Build
        run: dotnet build --no-restore
      - name: Test
        run: dotnet test --no-build --verbosity normal
```

## Troubleshooting

### Common Issues

**Issue**: Tests fail with "Database is locked"
```bash
# Solution: Each test uses unique in-memory database
# Ensure CustomWebApplicationFactory creates unique DB per test
```

**Issue**: Mocks not returning expected values
```csharp
// Check setup is correct
_mock.Setup(x => x.Method(It.IsAny<Type>()))
     .ReturnsAsync(expectedValue);

// Verify setup was called
_mock.Verify(x => x.Method(It.IsAny<Type>()), Times.Once);
```

**Issue**: FluentAssertions not working
```bash
# Ensure using statement is present
using FluentAssertions;
```

## Best Practices

### ✅ Do
- Test one thing per test method
- Use descriptive test names
- Follow AAA pattern
- Use test data builders
- Mock external dependencies
- Verify important interactions
- Test both success and failure paths
- Use Theory for similar test cases

### ❌ Don't
- Test implementation details
- Share state between tests
- Use real databases in unit tests
- Ignore test failures
- Copy-paste test code
- Test framework code
- Write tests that depend on execution order

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions Documentation](https://fluentassertions.com/)
- [Moq Documentation](https://github.com/moq/moq4)
- [Test-Driven Development Best Practices](https://martinfowler.com/bliki/TestDrivenDevelopment.html)

## Support

For questions or issues with tests:
1. Check this README
2. Review existing test examples
3. Check test documentation in code comments
4. Contact the development team

---

Last Updated: February 2, 2026
