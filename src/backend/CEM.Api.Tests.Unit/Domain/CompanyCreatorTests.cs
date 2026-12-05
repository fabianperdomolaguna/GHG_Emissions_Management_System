using CEM.Api.Domain;

namespace CEM.Api.Tests.Unit.Domain;

public sealed class CompanyCreatorTests
{
    [Fact]
    public void Create_WithValidData_ReturnsCompany()
    {
        // Arrange
        const string name = "Acme";
        const string description = "Company description";

        // Act
        var result = CompanyCreator.Create(
            name,
            description,
            Array.Empty<string>());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(name, result.Value!.Name);
        Assert.Equal(description, result.Value.Description);
    }

    [Fact]
    public void Create_WithNullDescription_ReturnsCompany()
    {
        // Arrange
        const string name = "Acme";

        // Act
        var result = CompanyCreator.Create(
            name,
            null,
            Array.Empty<string>());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(name, result.Value!.Name);
        Assert.Null(result.Value.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Create_WithInvalidName_ReturnsInvalidNameError(
        string? name)
    {
        // Act
        var result = CompanyCreator.Create(
            name,
            null,
            Array.Empty<string>());

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Company.InvalidName", result.Error!.Code);
    }

    [Fact]
    public void Create_WithPaddedName_TrimsIt()
    {
        // Act
        var result = CompanyCreator.Create(
            "  Acme  ",
            null,
            Array.Empty<string>());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Acme", result.Value!.Name);
    }

    [Fact]
    public void Create_WithExistingNameIgnoringCase_ReturnsDuplicateNameError()
    {
        // Act
        var result = CompanyCreator.Create(
            "ACME",
            null,
            new[] { "Acme" });

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("Company.DuplicateName", result.Error!.Code);
    }
}