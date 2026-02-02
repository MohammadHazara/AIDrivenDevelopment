using System.Net.Http.Headers;
using System.Net.Http.Json;
using Collectia.AIDD.Contracts.Requests.Authentication;
using Collectia.AIDD.Contracts.Responses.Authentication;
using Collectia.AIDD.Contracts.Responses.Common;
using Collectia.AIDD.IntegrationTests.Helpers;
using FluentAssertions;

namespace Collectia.AIDD.IntegrationTests.Api;

/// <summary>
/// Integration tests for AuthenticationController
/// Tests complete authentication flows including registration, login, and token refresh
/// </summary>
public class AuthenticationControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;
    private readonly CustomWebApplicationFactory _factory;

    public AuthenticationControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_WithValidData_ShouldReturn200WithTokens()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = $"test_{Guid.NewGuid()}@example.com",
            Password = "Password123!",
            FirstName = "Test",
            LastName = "User"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", request);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().NotBeEmpty();
        result.Data.RefreshToken.Should().NotBeEmpty();
        result.Data.User.Should().NotBeNull();
        result.Data.User.Email.Should().Be(request.Email);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturn400()
    {
        // Arrange
        var email = $"duplicate_{Guid.NewGuid()}@example.com";
        var request = new RegisterRequest
        {
            Email = email,
            Password = "Password123!",
            FirstName = "Test",
            LastName = "User"
        };

        // First registration
        await _client.PostAsJsonAsync("/api/v1/auth/register", request);

        // Act - Second registration with same email
        var response = await _client.PostAsJsonAsync("/api/v1/auth/register", request);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("already exists");
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturn200WithTokens()
    {
        // Arrange - First register a user
        var email = $"login_{Guid.NewGuid()}@example.com";
        var password = "Password123!";
        var registerRequest = new RegisterUserRequest
        {Request
        {
            Email = email,
            me = "Test",
            LastName = "User"
        };
        await _client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);

        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = password
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().NotBeEmpty();
        result.Data.RefreshToken.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ShouldReturn401()
    {
        // Arrange
        var loginRequest = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "WrongPassword123!"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid credentials");
    }

    [Fact]
    public async Task RefreshToken_WithValidToken_ShouldReturn200WithNewTokens()
    {
        // Arrange - Register and login to get tokens
        var email = $"refresh_{Guid.NewGuid()}@example.com";
        var password = "Password123!";
        var registerRequest = new RegisterUserRequest
        {
            Email = email,Request
        {
            Email = email,
            e = "User"
        };
        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);
        var registerResult = await registerResponse.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();

        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = registerResult!.Data!.RefreshToken
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/refresh", refreshRequest);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.AccessToken.Should().NotBeEmpty();
        result.Data.RefreshToken.Should().NotBeEmpty();
        result.Data.RefreshToken.Should().NotBe(registerResult.Data.RefreshToken);
    }

    [Fact]
    public async Task RefreshToken_WithInvalidToken_ShouldReturn400()
    {
        // Arrange
        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = "invalid_token"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/refresh", refreshRequest);

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public async Task Logout_WithValidToken_ShouldReturn200()
    {
        // Arrange - Register to get tokens
        var email = $"logout_{Guid.NewGuid()}@example.com";
        var password = "Password123!";
        var registerRequest = new RegisterUserRequest
        {
            Email = email,
            Password = password,Request
        {
            Email = email,
            
        var registerResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);
        var registerResult = await registerResponse.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();

        var logoutRequest = new LogoutRequest
        {
            RefreshToken = registerResult!.Data!.RefreshToken
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/v1/auth/logout", logoutRequest);

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<object>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task GetCurrentUser_WithValidToken_ShouldReturn200WithUserData()
    {
        // Arrange - Register to get tokens
        var email = $"current_{Guid.NewGuid()}@example.com";
        var password = "Password123!";
        var registerRequest = new RegisterUserRequest
        {
            Email = email,
            Password = password,
            ConfirmPassword = password,Request
        {
            Email = email,
            rResponse = await _client.PostAsJsonAsync("/api/v1/auth/register", registerRequest);
        var registerResult = await registerResponse.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();

        // Set authorization header
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", registerResult!.Data!.AccessToken);

        // Act
        var response = await _client.GetAsync("/api/v1/auth/me");

        // Assert
        response.Should().BeSuccessful();
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<UserResponse>>();
        result.Should().NotBeNull();
        result!.IsSuccess.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Email.Should().Be(email);
        result.Data.FirstName.Should().Be("Test");
        result.Data.LastName.Should().Be("User");
    }

    [Fact]
    public async Task GetCurrentUser_WithoutToken_ShouldReturn401()
    {
        // Act
        var response = await _client.GetAsync("/api/v1/auth/me");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CompleteAuthenticationFlow_ShouldWorkEndToEnd()
    {
        // 1. Register
        var email = $"flow_{Guid.NewGuid()}@example.com";
        var password = "Password123!";
        var registerRequest = new RegisterUserRequest
        {
            Email = email,
            Password = password,
            ConfirmPassword = password,
            FirstName = "Flow",Request
        {
            Email = email,
            ponse.Should().BeSuccessful();
        var registerResult = await registerResponse.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();

        // 2. Login
        var loginRequest = new LoginRequest
        {
            Email = email,
            Password = password
        };
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", loginRequest);
        loginResponse.Should().BeSuccessful();
        var loginResult = await loginResponse.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();

        // 3. Access protected resource
        _client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", loginResult!.Data!.AccessToken);
        var meResponse = await _client.GetAsync("/api/v1/auth/me");
        meResponse.Should().BeSuccessful();

        // 4. Refresh token
        var refreshRequest = new RefreshTokenRequest
        {
            RefreshToken = loginResult.Data.RefreshToken
        };
        var refreshResponse = await _client.PostAsJsonAsync("/api/v1/auth/refresh", refreshRequest);
        refreshResponse.Should().BeSuccessful();
        var refreshResult = await refreshResponse.Content.ReadFromJsonAsync<ApiResponse<AuthenticationResponse>>();

        // 5. Logout
        var logoutRequest = new LogoutRequest
        {
            RefreshToken = refreshResult!.Data!.RefreshToken
        };
        var logoutResponse = await _client.PostAsJsonAsync("/api/v1/auth/logout", logoutRequest);
        logoutResponse.Should().BeSuccessful();

        // 6. Try to refresh with revoked token should fail
        var failedRefreshResponse = await _client.PostAsJsonAsync("/api/v1/auth/refresh", refreshRequest);
        failedRefreshResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
    }
}
