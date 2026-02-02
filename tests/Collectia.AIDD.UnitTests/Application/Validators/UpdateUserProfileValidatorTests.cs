using Collectia.AIDD.Application.UseCases.Users.Commands;
using Collectia.AIDD.Application.Validators.Users;
using FluentAssertions;

namespace Collectia.AIDD.UnitTests.Application.Validators;

/// <summary>
/// Unit tests for UpdateUserProfileValidator
/// Tests validation rules for profile update operations
/// </summary>
public class UpdateUserProfileValidatorTests
{
    private readonly UpdateUserProfileValidator _validator;

    public UpdateUserProfileValidatorTests()
    {
        _validator = new UpdateUserProfileValidator();
    }

    [Fact]
    public void Validate_WithValidData_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: "John",
            LastName: "Doe");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("", "Doe")]
    [InlineData("  ", "Doe")]
    [InlineData(null, "Doe")]
    public void Validate_WithEmptyFirstName_ShouldFail(string firstName, string lastName)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: firstName,
            LastName: lastName);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "First name is required");
    }

    [Theory]
    [InlineData("John", "")]
    [InlineData("John", "  ")]
    [InlineData("John", null)]
    public void Validate_WithEmptyLastName_ShouldFail(string firstName, string lastName)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: firstName,
            LastName: lastName);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.ErrorMessage == "Last name is required");
    }

    [Fact]
    public void Validate_WithTooLongFirstName_ShouldFail()
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: new string('A', 101),
            LastName: "Doe");

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "First name cannot exceed 100 characters");
    }

    [Fact]
    public void Validate_WithTooLongLastName_ShouldFail()
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: "John",
            LastName: new string('B', 101));

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => 
            e.ErrorMessage == "Last name cannot exceed 100 characters");
    }

    [Fact]
    public void Validate_WithExactly100Characters_ShouldSucceed()
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: new string('A', 100),
            LastName: new string('B', 100));

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("Mary", "Smith")]
    [InlineData("José", "García")]
    [InlineData("李", "明")]
    [InlineData("O'Brien", "O'Connor")]
    public void Validate_WithVariousValidNames_ShouldSucceed(string firstName, string lastName)
    {
        // Arrange
        var command = new UpdateUserProfileCommand(
            FirstName: firstName,
            LastName: lastName);

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }
}
