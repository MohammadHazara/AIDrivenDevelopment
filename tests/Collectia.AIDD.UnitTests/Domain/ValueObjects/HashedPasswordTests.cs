using Collectia.AIDD.Domain.ValueObjects;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Domain.ValueObjects;

/// <summary>
/// Unit tests for the HashedPassword value object
/// Tests cover creation, validation, and security (redaction)
/// </summary>
public class HashedPasswordTests
{
    #region Creation Tests

    [Fact]
    public void Create_WithValidHash_ShouldSucceed()
    {
        // Arrange
        var hash = "hashed_password_string";

        // Act
        var result = HashedPassword.Create(hash);

        // Assert
        result.Should().NotBeNull();
        result.Value.Should().Be(hash);
    }

    [Fact]
    public void Create_WithEmptyHash_ShouldThrowException()
    {
        // Act
        Action act = () => HashedPassword.Create("");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Hashed password cannot be empty*");
    }

    [Fact]
    public void Create_WithNullHash_ShouldThrowException()
    {
        // Act
        Action act = () => HashedPassword.Create(null!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Hashed password cannot be empty*");
    }

    [Fact]
    public void Create_WithWhitespaceHash_ShouldThrowException()
    {
        // Act
        Action act = () => HashedPassword.Create("   ");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("Hashed password cannot be empty*");
    }

    #endregion

    #region ToString Tests

    [Fact]
    public void ToString_ShouldReturnRedacted()
    {
        // Arrange
        var hash = "very_secret_hashed_password";
        var hashedPassword = HashedPassword.Create(hash);

        // Act
        var result = hashedPassword.ToString();

        // Assert
        result.Should().Be("[REDACTED]");
        result.Should().NotContain(hash);
    }

    #endregion

    #region Equality Tests

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var hash = "hashed_password";
        var password1 = HashedPassword.Create(hash);
        var password2 = HashedPassword.Create(hash);

        // Act & Assert
        password1.Equals(password2).Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var password1 = HashedPassword.Create("hash1");
        var password2 = HashedPassword.Create("hash2");

        // Act & Assert
        password1.Equals(password2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var password = HashedPassword.Create("hash");

        // Act & Assert
        password.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var hash = "hashed_password";
        var password1 = HashedPassword.Create(hash);
        var password2 = HashedPassword.Create(hash);

        // Act & Assert
        password1.GetHashCode().Should().Be(password2.GetHashCode());
    }

    #endregion

    #region Implicit Conversion Tests

    [Fact]
    public void ImplicitConversion_ToString_ShouldReturnHashValue()
    {
        // Arrange
        var hash = "hashed_password";
        var hashedPassword = HashedPassword.Create(hash);

        // Act
        string converted = hashedPassword;

        // Assert
        converted.Should().Be(hash);
    }

    [Fact]
    public void ImplicitConversion_ToStringShouldNotBeRedacted()
    {
        // Arrange
        var hash = "secret_hash";
        var hashedPassword = HashedPassword.Create(hash);

        // Act
        string converted = hashedPassword;

        // Assert - implicit conversion returns actual value for verification
        converted.Should().NotBe("[REDACTED]");
        converted.Should().Be(hash);
    }

    #endregion

    #region Value Access Tests

    [Fact]
    public void Value_ShouldReturnOriginalHash()
    {
        // Arrange
        var hash = "my_hashed_password";
        var hashedPassword = HashedPassword.Create(hash);

        // Act & Assert
        hashedPassword.Value.Should().Be(hash);
    }

    #endregion
}
