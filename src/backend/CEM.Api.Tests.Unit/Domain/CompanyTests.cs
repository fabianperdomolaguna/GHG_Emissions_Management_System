using CEM.Api.Domain.Entities;
using System.Text.Json;

namespace CEM.Api.Tests.Unit.Domain;

public sealed class CompanyTests
{
    [Fact]
    public void CreateCompany_WithValidPaddedData_TrimsNameAndDescription()
    {
        var result = Company.Create("  Acme  ", "  Company description  ");

        Assert.True(result.IsSuccess);
        Assert.Equal("Acme", result.Value!.Name);
        Assert.Equal("Company description", result.Value.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void CreateCompany_WithNullOrWhitespaceDescription_StoresNull(string? description)
    {
        var result = Company.Create("Acme", description);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value!.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void CreateCompany_WithInvalidName_ReturnsInvalidNameError(string? name)
    {
        var result = Company.Create(name, null);

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.InvalidName, result.Error);
    }

    [Fact]
    public void CreateCompany_WithNameOfMaximumLength_ReturnsSuccess()
    {
        var result = Company.Create(new string('A', Company.MaxNameLength), null);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void CreateCompany_WithNameLongerThanMaxLength_ReturnsNameTooLongError()
    {
        var result = Company.Create(new string('A', Company.MaxNameLength + 1), null);

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.NameTooLong, result.Error);
    }
}
