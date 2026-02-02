using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.Application.Validators.Users;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Application.Validators;

/// <summary>
/// Unit tests for DeactivateUserValidator
/// Tests validation rules for user deactivation operations
/// </summary>
public class DeactivateUserValidatorTests
{
    private readonly DeactivateUserValidator _validator;

    public DeactivateUserValidatorTests()
    {
        _validator = new DeactivateUserValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new DeactivateUserCommand(
            UserId: Guid.NewGuid(),
            Reason: "Account violation");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_WithEmptyUserId_ShouldFail()
    {
        // Arrange
        var command = new DeactivateUserCommand(
            UserId: Guid.Empty,
            Reason: "Test reason");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "User ID is required");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void Validate_WithEmptyReason_ShouldFail(string reason)
    {
        // Arrange
        var command = new DeactivateUserCommand(
            UserId: Guid.NewGuid(),
            Reason: reason);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Deactivation reason is required");
    }

    [Fact]
    public void Validate_WithTooLongReason_ShouldFail()
    {
        // Arrange
        var command = new DeactivateUserCommand(
            UserId: Guid.NewGuid(),
            Reason: new string('A', 501));

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Reason cannot exceed 500 characters");
    }

    [Fact]
    public void Validate_WithExactly500CharacterReason_ShouldSucceed()
    {
        // Arrange
        var command = new DeactivateUserCommand(
            UserId: Guid.NewGuid(),
            Reason: new string('A', 500));

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("Account violation")]
    [InlineData("User requested account closure")]
    [InlineData("Security concerns - multiple failed login attempts")]
    [InlineData("Terms of service violation: spam activity detected")]
    public void Validate_WithVariousValidReasons_ShouldSucceed(string reason)
    {
        // Arrange
        var command = new DeactivateUserCommand(
            UserId: Guid.NewGuid(),
            Reason: reason);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
