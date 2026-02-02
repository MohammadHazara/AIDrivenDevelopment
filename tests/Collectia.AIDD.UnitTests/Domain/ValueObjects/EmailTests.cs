using Collectia.AIDD.Domain.ValueObjects;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Domain.ValueObjects;

/// <summary>
/// Unit tests for the Email value object
/// Tests cover email validation, creation, and equality
/// </summary>
public class EmailTests
{
    #region Creation Tests

    [Fact]
    public void Create_WithValidEmail_ShouldSucceed()
    {
        // Arrange
        var emailString = "test@example.com";

        // Act
        var result = Email.Create(emailString);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value.Value.Should().Be(emailString);
    }

    [Theory]
    [InlineData("user@domain.com")]
    [InlineData("first.last@example.co.uk")]
    [InlineData("user+tag@example.com")]
    [InlineData("admin@subdomain.example.com")]
    public void Create_WithVariousValidFormats_ShouldSucceed(string emailString)
    {
        // Act
        var result = Email.Create(emailString);

        // Assert
        result.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public void Create_WithEmptyEmail_ShouldFail()
    {
        // Act
        var result = Email.Create("");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email cannot be empty");
    }

    [Fact]
    public void Create_WithNullEmail_ShouldFail()
    {
        // Act
        var result = Email.Create(null!);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email cannot be empty");
    }

    [Fact]
    public void Create_WithWhitespaceEmail_ShouldFail()
    {
        // Act
        var result = Email.Create("   ");

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email cannot be empty");
    }

    [Theory]
    [InlineData("invalid")]
    [InlineData("invalid@")]
    [InlineData("@example.com")]
    [InlineData("invalid@.com")]
    [InlineData("invalid email@example.com")]
    public void Create_WithInvalidFormat_ShouldFail(string invalidEmail)
    {
        // Act
        var result = Email.Create(invalidEmail);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email format is invalid");
    }

    [Fact]
    public void Create_WithEmailExceeding255Characters_ShouldFail()
    {
        // Arrange
        var longEmail = new string('a', 250) + "@example.com"; // > 255 characters

        // Act
        var result = Email.Create(longEmail);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be("Email cannot exceed 255 characters");
    }

    [Fact]
    public void Create_ShouldConvertToLowerCase()
    {
        // Arrange
        var emailString = "TEST@EXAMPLE.COM";

        // Act
        var result = Email.Create(emailString);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("test@example.com");
    }

    [Fact]
    public void Create_ShouldTrimWhitespace()
    {
        // Arrange
        var emailString = "  test@example.com  ";

        // Act
        var result = Email.Create(emailString);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Value.Should().Be("test@example.com");
    }

    #endregion

    #region Equality Tests

    [Fact]
    public void Equals_WithSameValue_ShouldReturnTrue()
    {
        // Arrange
        var email1 = Email.Create("test@example.com").Value;
        var email2 = Email.Create("test@example.com").Value;

        // Act & Assert
        email1.Equals(email2).Should().BeTrue();
        (email1 == email2).Should().BeFalse(); // Different object references
    }

    [Fact]
    public void Equals_WithDifferentValue_ShouldReturnFalse()
    {
        // Arrange
        var email1 = Email.Create("test1@example.com").Value;
        var email2 = Email.Create("test2@example.com").Value;

        // Act & Assert
        email1.Equals(email2).Should().BeFalse();
    }

    [Fact]
    public void Equals_WithNull_ShouldReturnFalse()
    {
        // Arrange
        var email = Email.Create("test@example.com").Value;

        // Act & Assert
        email.Equals(null).Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameValue_ShouldReturnSameHashCode()
    {
        // Arrange
        var email1 = Email.Create("test@example.com").Value;
        var email2 = Email.Create("test@example.com").Value;

        // Act & Assert
        email1.GetHashCode().Should().Be(email2.GetHashCode());
    }

    #endregion

    #region ToString Tests

    [Fact]
    public void ToString_ShouldReturnEmailValue()
    {
        // Arrange
        var emailString = "test@example.com";
        var email = Email.Create(emailString).Value;

        // Act
        var result = email.ToString();

        // Assert
        result.Should().Be(emailString);
    }

    #endregion

    #region Implicit Conversion Tests

    [Fact]
    public void ImplicitConversion_ToString_ShouldReturnEmailValue()
    {
        // Arrange
        var emailString = "test@example.com";
        var email = Email.Create(emailString).Value;

        // Act
        string converted = email;

        // Assert
        converted.Should().Be(emailString);
    }

    #endregion
}
