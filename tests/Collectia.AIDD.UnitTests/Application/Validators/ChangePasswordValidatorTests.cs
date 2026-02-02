using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.Application.Validators.Users;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Application.Validators;

/// <summary>
/// Unit tests for ChangePasswordValidator
/// Tests validation rules for password change operations
/// </summary>
public class ChangePasswordValidatorTests
{
    private readonly ChangePasswordValidator _validator;

    public ChangePasswordValidatorTests()
    {
        _validator = new ChangePasswordValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "NewPassword123!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "NewPassword123!", "NewPassword123!", "Current password is required")]
    [InlineData("  ", "NewPassword123!", "NewPassword123!", "Current password is required")]
    [InlineData(null, "NewPassword123!", "NewPassword123!", "Current password is required")]
    public void Validate_WithEmptyCurrentPassword_ShouldFail(
        string currentPassword, 
        string newPassword, 
        string confirmPassword, 
        string expectedError)
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: currentPassword,
            NewPassword: newPassword,
            ConfirmNewPassword: confirmPassword);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == expectedError);
    }

    [Theory]
    [InlineData("", "Empty new password")]
    [InlineData("  ", "Whitespace new password")]
    [InlineData(null, "Null new password")]
    public void Validate_WithEmptyNewPassword_ShouldFail(string newPassword, string scenario)
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: newPassword,
            ConfirmNewPassword: "Anything");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse($"scenario: {scenario}");
        result.Errors.Should().Contain(e => e.ErrorMessage == "New password is required");
    }

    [Fact]
    public void Validate_WithTooShortPassword_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "Pass1!",
            ConfirmNewPassword: "Pass1!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Password must be at least 8 characters");
    }

    [Fact]
    public void Validate_WithoutUppercase_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "password123!",
            ConfirmNewPassword: "password123!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Password must contain at least one uppercase letter");
    }

    [Fact]
    public void Validate_WithoutLowercase_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "PASSWORD123!",
            ConfirmNewPassword: "PASSWORD123!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Password must contain at least one lowercase letter");
    }

    [Fact]
    public void Validate_WithoutNumber_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "PasswordABC!",
            ConfirmNewPassword: "PasswordABC!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Password must contain at least one number");
    }

    [Fact]
    public void Validate_WithoutSpecialCharacter_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "Password123",
            ConfirmNewPassword: "Password123");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Password must contain at least one special character");
    }

    [Fact]
    public void Validate_WithMismatchedPasswords_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "DifferentPassword123!");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Passwords do not match");
    }

    [Fact]
    public void Validate_WithEmptyConfirmPassword_ShouldFail()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: "NewPassword123!",
            ConfirmNewPassword: "");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Password confirmation is required");
    }

    [Theory]
    [InlineData("ValidPass1!", "Valid password with special char")]
    [InlineData("MyP@ssw0rd", "Valid password with @ symbol")]
    [InlineData("Test_Pass123", "Valid password with underscore")]
    [InlineData("Complex!Pass999", "Valid complex password")]
    public void Validate_WithVariousValidPasswords_ShouldSucceed(string password, string scenario)
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "OldPassword123!",
            NewPassword: password,
            ConfirmNewPassword: password);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue($"scenario: {scenario}");
    }

    [Fact]
    public void Validate_WithMultipleValidationErrors_ShouldReturnAllErrors()
    {
        // Arrange
        var command = new ChangePasswordCommand(
            CurrentPassword: "",
            NewPassword: "weak",
            ConfirmNewPassword: "different");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Count.Should().BeGreaterThan(1);
    }
}
