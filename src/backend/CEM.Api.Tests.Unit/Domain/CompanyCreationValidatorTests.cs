using CEM.Api.Domain;

namespace CEM.Api.Tests.Unit.Domain;

public sealed class CompanyCreationValidatorTests
{
    [Fact]
    public void ValidateName_WithValidName_ReturnsSuccess()
    {
        //Act
        var result = CompanyCreationValidator.ValidateName(
            "Acme",
            Array.Empty<string>());

        //Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void ValidateName_WithInvalidName_ReturnsInvalidNameError(
        string? name)
    {
        //Act
        var result = CompanyCreationValidator.ValidateName(
            name,
            Array.Empty<string>());

        //Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Company.InvalidName", result.Error!.Code);
    }

    [Fact]
    public void ValidateName_WithNameOfMaximumLength_ReturnsSuccess()
    {
        // Act
        var result = CompanyCreationValidator.ValidateName(
            new string('A', 255),
            Array.Empty<string>());

        // Assert
        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void ValidateName_WithNameLongerThanSchemaLimit_ReturnsNameTooLongError()
    {
        // Act
        var result = CompanyCreationValidator.ValidateName(
            new string('A', 256),
            Array.Empty<string>());

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Company.NameTooLong", result.Error!.Code);
    }

    [Theory]
    [InlineData("Acme")]
    [InlineData("ACME")]
    [InlineData("acme")]
    [InlineData("Acme ")]
    [InlineData(" Acme")]
    public void ValidateName_WithExistingNameIgnoringCase_ReturnsDuplicateNameError(
        string name)
    {
        //Act
        var result = CompanyCreationValidator.ValidateName(
            name,
            new[] { "Acme" });

        //Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Company.DuplicateName", result.Error!.Code);
    }

    [Fact]
    public void ValidateName_WithDifferentName_ReturnsSuccess()
    {
        //Act
        var result = CompanyCreationValidator.ValidateName(
            "Acme Colombia",
            new[] { "Acme" });

        //Assert
        Assert.True(result.IsSuccess);
        Assert.True(result.Value);
    }
}