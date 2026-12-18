using CEM.Api.Features.Companies;

namespace CEM.Api.Tests.Unit.Features.Companies;

public sealed class CreateCompanyTests
{
    [Fact]
    public void CreateCompany_WithValidPaddedData_TrimsNameAndDescription()
    {
        var result = Company.Create("  Acme  ", " United States ", "  Company description  ");

        Assert.True(result.IsSuccess);
        Assert.Equal("Acme", result.Value!.Name);
        Assert.Equal("United States", result.Value.Country);
        Assert.Equal("Company description", result.Value.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void CreateCompany_WithNullOrWhitespaceDescription_StoresNull(string? description)
    {
        var result = Company.Create("Acme", "United States", description);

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
        var result = Company.Create(name, null, null);

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.InvalidName, result.Error);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void CreateCompany_WithNullOrWhitespaceCountry_StoresNull(string? country)
    {
        var result = Company.Create("Acme", country, "Description");

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value!.Country);
    }

    [Fact]
    public void CreateCompany_WithValidPaddedCountry_TrimsCountry()
    {
        var result = Company.Create("Acme", "  United States  ", null);

        Assert.True(result.IsSuccess);
        Assert.Equal("United States", result.Value!.Country);
    }

    [Fact]
    public void CreateCompany_WithCountryOfMaximumLength_ReturnsSuccess()
    {
        var result = Company.Create("Acme", new string('A', Company.MaxCountryLength), null);

        Assert.True(result.IsSuccess);
    }


    [Fact]
    public void CreateCompany_WithCountryLongerThanMaxLength_ReturnsCountryTooLongError()
    {
        var result = Company.Create("Acme", new string('A', Company.MaxCountryLength + 1), null);

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.CountryTooLong, result.Error);
    }

    [Fact]
    public void CreateCompany_WithNameOfMaximumLength_ReturnsSuccess()
    {
        var result = Company.Create(new string('A', Company.MaxNameLength), null, null);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public void CreateCompany_WithNameLongerThanMaxLength_ReturnsNameTooLongError()
    {
        var result = Company.Create(new string('A', Company.MaxNameLength + 1), null, null);

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.NameTooLong, result.Error);
    }
}
