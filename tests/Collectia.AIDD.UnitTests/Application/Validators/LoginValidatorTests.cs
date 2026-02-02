using Collectia.AIDD.Application.UseCases.Authentication.Commands;
using Collectia.AIDD.Application.Validators;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Application.Validators;

/// <summary>
/// Unit tests for LoginValidator
/// Tests validation rules for login operations
/// </summary>
public class LoginValidatorTests
{
    private readonly LoginValidator _validator;

    public LoginValidatorTests()
    {
        _validator = new LoginValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = "user@example.com",
            Password = "Password123!"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Validate_WithEmptyEmail_ShouldFail(string email)
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = email,
            Password = "Password123!"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Email is required");
    }

    [Theory]
    [InlineData("notanemail")]
    [InlineData("missing@domain")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    [InlineData("user name@example.com")]
    public void Validate_WithInvalidEmail_ShouldFail(string email)
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = email,
            Password = "Password123!"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Email is invalid");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Validate_WithEmptyPassword_ShouldFail(string password)
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = "user@example.com",
            Password = password
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Password is required");
    }

    [Theory]
    [InlineData("user@example.com", "AnyPassword")]
    [InlineData("test.user@subdomain.example.com", "123")]
    [InlineData("user+tag@example.co.uk", "short")]
    public void Validate_WithValidEmailAndAnyPassword_ShouldSucceed(string email, string password)
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = email,
            Password = password
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithBothFieldsEmpty_ShouldReturnMultipleErrors()
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = "",
            Password = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Count.Should().BeGreaterThanOrEqualTo(2);
        result.Errors.Should().Contain(e => e.ErrorMessage == "Email is required");
        result.Errors.Should().Contain(e => e.ErrorMessage == "Password is required");
    }

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("test.user+tag@subdomain.example.co.uk")]
    [InlineData("user_name@example-domain.com")]
    [InlineData("123@numbers.net")]
    public void Validate_WithValidEmailFormats_ShouldSucceed(string email)
    {
        // Arrange
        var command = new LoginCommand
        {
            Email = email,
            Password = "AnyPassword"
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
