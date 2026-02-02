using Collectia.AIDD.Domain.Entities;
using Collectia.AIDD.UnitTests.Helpers;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Domain.Entities;

/// <summary>
/// Unit tests for the RefreshToken domain entity
/// Tests cover token creation, validation, expiration, and revocation
/// </summary>
public class RefreshTokenTests
{
    #region Creation Tests

    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        // Act
        var result = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.UserId.Should().Be(userId);
        result.Value.Token.Should().Be(token);
        result.Value.ExpiresAt.Should().Be(expiresAt);
        result.Value.RevokedAt.Should().BeNull();
    }

    [Fact]
    public void Create_WithValidData_ShouldGenerateTokenId()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        // Act
        var result = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        result.Value.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_WithEmptyUserId_ShouldFail()
    {
        // Arrange
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        // Act
        var result = RefreshToken.Create(Guid.Empty, token, expiresAt);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("User ID is required");
    }

    [Fact]
    public void Create_WithEmptyToken_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        // Act
        var result = RefreshToken.Create(userId, "", expiresAt);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Token is required");
    }

    [Fact]
    public void Create_WithNullToken_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        // Act
        var result = RefreshToken.Create(userId, null!, expiresAt);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Token is required");
    }

    [Fact]
    public void Create_WithExpiredDate_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddDays(-1); // Past date

        // Act
        var result = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Expiration date must be in the future");
    }

    [Fact]
    public void Create_WithCurrentTime_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow; // Current time

        // Act
        var result = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Expiration date must be in the future");
    }

    #endregion

    #region Expiration Tests

    [Fact]
    public void IsExpired_WhenExpired_ShouldReturnTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddSeconds(1); // Expires very soon
        var refreshToken = RefreshToken.Create(userId, token, expiresAt).Value;

        // Wait for token to expire
        Thread.Sleep(1100);

        // Act & Assert
        refreshToken.IsExpired.Should().BeTrue();
    }

    [Fact]
    public void IsExpired_WhenNotExpired_ShouldReturnFalse()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken(
            expiresAt: DateTime.UtcNow.AddDays(7));

        // Act & Assert
        refreshToken.IsExpired.Should().BeFalse();
    }

    #endregion

    #region Revocation Tests

    [Fact]
    public void IsRevoked_WhenRevoked_ShouldReturnTrue()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken();

        // Act
        refreshToken.Revoke();

        // Assert
        refreshToken.IsRevoked.Should().BeTrue();
    }

    [Fact]
    public void IsRevoked_WhenNotRevoked_ShouldReturnFalse()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken();

        // Act & Assert
        refreshToken.IsRevoked.Should().BeFalse();
    }

    [Fact]
    public void Revoke_ShouldSetRevokedAt()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken();
        var beforeRevoke = DateTime.UtcNow;

        // Act
        var result = refreshToken.Revoke();

        // Assert
        result.IsSuccess.Should().BeTrue();
        refreshToken.RevokedAt.Should().NotBeNull();
        refreshToken.RevokedAt.Should().BeOnOrAfter(beforeRevoke);
    }

    [Fact]
    public void Revoke_WhenAlreadyRevoked_ShouldFail()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken();
        refreshToken.Revoke();

        // Act
        var result = refreshToken.Revoke();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Token is already revoked");
    }

    [Fact]
    public void Revoke_WhenExpired_ShouldFail()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddSeconds(1);
        var refreshToken = RefreshToken.Create(userId, token, expiresAt).Value;

        // Wait for expiration
        Thread.Sleep(1100);

        // Act
        var result = refreshToken.Revoke();

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Token is already expired");
    }

    #endregion

    #region Validation Tests

    [Fact]
    public void IsValid_WhenValidToken_ShouldReturnTrue()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken(
            expiresAt: DateTime.UtcNow.AddDays(7));

        // Act & Assert
        refreshToken.IsValid.Should().BeTrue();
    }

    [Fact]
    public void IsValid_WhenExpired_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddSeconds(1);
        var refreshToken = RefreshToken.Create(userId, token, expiresAt).Value;

        // Wait for expiration
        Thread.Sleep(1100);

        // Act & Assert
        refreshToken.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WhenRevoked_ShouldReturnFalse()
    {
        // Arrange
        var refreshToken = TestDataBuilder.CreateValidRefreshToken();
        refreshToken.Revoke();

        // Act & Assert
        refreshToken.IsValid.Should().BeFalse();
    }

    [Fact]
    public void IsValid_WhenRevokedAndExpired_ShouldReturnFalse()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddSeconds(1);
        var refreshToken = RefreshToken.Create(userId, token, expiresAt).Value;
        refreshToken.Revoke();

        // Wait for expiration
        Thread.Sleep(1100);

        // Act & Assert
        refreshToken.IsValid.Should().BeFalse();
    }

    #endregion

    #region CreatedAt Tests

    [Fact]
    public void Create_ShouldSetCreatedAt()
    {
        // Arrange
        var beforeCreation = DateTime.UtcNow;
        var userId = Guid.NewGuid();
        var token = TestDataBuilder.GenerateToken();
        var expiresAt = DateTime.UtcNow.AddDays(7);

        // Act
        var result = RefreshToken.Create(userId, token, expiresAt);

        // Assert
        result.Value.CreatedAt.Should().BeOnOrAfter(beforeCreation);
        result.Value.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion
}
