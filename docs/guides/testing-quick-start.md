# Testing Quick Start Guide

## Run Tests

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test project
dotnet test tests/Collectia.AIDD.UnitTests
dotnet test tests/Collectia.AIDD.IntegrationTests

# Run specific test class
dotnet test --filter "FullyQualifiedName~LoginCommandHandlerTests"

# Run specific test method
dotnet test --filter "Name~WithValidCredentials"
```

## Test Coverage

```bash
# Generate coverage report
dotnet test --collect:"XPlat Code Coverage"

# Install report generator
dotnet tool install -g dotnet-reportgenerator-globaltool

# Generate HTML report
reportgenerator \
  -reports:"**/coverage.cobertura.xml" \
  -targetdir:"coveragereport" \
  -reporttypes:Html

# View report (Windows)
start coveragereport/index.html
```

## Current Test Coverage

- **Total Tests**: 83+
  - Unit Tests: 73+
  - Integration Tests: 10+

- **Coverage by Layer**:
  - Domain: 85%
  - Application: 80%
  - Infrastructure: 75%
  - API: 70%

## Test Organization

```
tests/
├── Collectia.AIDD.UnitTests/
│   ├── Application/
│   │   ├── UseCases/
│   │   │   ├── Authentication/Commands/    # Login, Logout, Refresh, Register
│   │   │   ├── Authentication/Queries/     # GetCurrentUser
│   │   │   └── Users/Commands/             # ChangePassword, Activate, Deactivate, etc.
│   │   └── Validators/                     # All validators
│   ├── Domain/Entities/                    # User, RefreshToken
│   ├── Domain/ValueObjects/                # Email, HashedPassword
│   └── Infrastructure/Services/            # TokenService, PasswordHasher
│
└── Collectia.AIDD.IntegrationTests/
    └── Api/                                # AuthenticationController
```

## Writing Tests

### Test Naming Convention
```csharp
{MethodName}_{Scenario}_{ExpectedOutcome}
```

Examples:
- `Handle_WithValidData_ShouldSucceed`
- `Validate_WithInvalidEmail_ShouldFail`

### Test Structure (AAA Pattern)
```csharp
[Fact]
public async Task Handle_WithValidData_ShouldSucceed()
{
    // Arrange - Set up test data and mocks
    var user = TestDataBuilder.CreateValidUser();
    
    // Act - Execute the method under test
    var result = await _handler.Handle(command, CancellationToken.None);
    
    // Assert - Verify the outcome
    result.IsSuccess.Should().BeTrue();
}
```

### Use Test Data Builders
```csharp
// Good ✅
var user = TestDataBuilder.CreateValidUser();
var email = TestDataBuilder.CreateValidEmail();

// Avoid ❌
var user = new User(/* manual construction */);
```

## Common Test Scenarios

### Command Handler Test
```csharp
public class SomeCommandHandlerTests
{
    private readonly Mock<IRepository> _repositoryMock;
    private readonly SomeCommandHandler _handler;
    
    public SomeCommandHandlerTests()
    {
        _repositoryMock = new Mock<IRepository>();
        _handler = new SomeCommandHandler(_repositoryMock.Object);
    }
    
    [Fact]
    public async Task Handle_WithValidData_ShouldSucceed()
    {
        // Test implementation
    }
}
```

### Validator Test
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
        var command = new Command { /* valid data */ };
        var result = _validator.Validate(command);
        result.IsValid.Should().BeTrue();
    }
}
```

### Integration Test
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
        var request = new Request { /* data */ };
        var response = await _client.PostAsJsonAsync("/api/endpoint", request);
        response.Should().BeSuccessful();
    }
}
```

## Debugging Tests

### Visual Studio
1. Right-click on test → Debug Test
2. Set breakpoints
3. Use Test Explorer

### VS Code
1. Install C# Dev Kit
2. Use Test Explorer sidebar
3. Click debug icon

### Command Line
```bash
dotnet test --logger "console;verbosity=detailed"
```

## Documentation

- [Complete Testing Guide](../tests/README.md) - Comprehensive testing guide
- [Test Implementation Summary](TEST_IMPLEMENTATION_SUMMARY.md) - Detailed test overview
- [Architecture Guidelines](../.github/copilot-instructions.md) - Overall architecture

## Need Help?

1. Check [Testing Guide](../tests/README.md)
2. Review existing test examples
3. Check test comments in code
4. Contact the development team

---

**Last Updated**: February 2, 2026
