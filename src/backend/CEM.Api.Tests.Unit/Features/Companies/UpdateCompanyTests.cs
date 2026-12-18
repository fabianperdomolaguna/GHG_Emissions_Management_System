using CEM.Api.Features.Companies;

namespace CEM.Api.Tests.Unit.Features.Companies;

public sealed class UpdateCompanyTests
{
    [Fact]
    public void UpdateCompany_WithValidPaddedData_TrimsNameAndDescription()
    {
        var company = Company.Create("Initial Name", "Initial Country", "Initial Description").Value!;

        var result = company.Update("  Updated Name  ", " Udpated Country ", "  Updated description  ");

        Assert.True(result.IsSuccess);
        Assert.Equal("Updated Name", result.Value!.Name);
        Assert.Equal("Updated description", result.Value!.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void UpdateCompany_WithNullOrWhitespaceDescription_StoresNull(string? description)
    {
        var company = Company.Create("Initial Name", "Initial Country", "Initial Description").Value!;

        var result = company.Update("Updated Name", "Udpated Country", description);

        Assert.True(result.IsSuccess);
        Assert.Null(result.Value!.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("   ")]
    public void UpdateCompany_WithInvalidName_ReturnsInvalidNameError(string? name)
    {
        var company = Company.Create("Initial Name", "Initial Country", "Initial Description").Value!;

        var result = company.Update(name, "Updated Country", "Updated description");

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.InvalidName, result.Error);
        Assert.Equal("Initial Name", company.Name);
    }


    [Fact]
    public void UpdateCompany_WithNameOfMaximumLength_ReturnsSuccess()
    {
        var company = Company.Create("Initial Name", "Initial Country", "Initial Description").Value!;
        var maxLengthName = new string('A', Company.MaxNameLength);

        var result = company.Update(maxLengthName, "Updated Country", "Updated description");

        Assert.True(result.IsSuccess);
        Assert.Equal(maxLengthName, result.Value!.Name);
    }

    [Fact]
    public void UpdateCompany_WithNameLongerThanMaxLength_ReturnsNameTooLongError()
    {
        var company = Company.Create("Initial Name", "Initial Country", "Initial Description").Value!;
        var tooLongName = new string('A', Company.MaxNameLength + 1);

        var result = company.Update(tooLongName, "Updated Country", "Updated description");

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.NameTooLong, result.Error);
        Assert.Equal("Initial Name", company.Name);
    }

    [Fact]
    public void UpdateCompany_WithValidPaddedCountry_TrimsCountry()
    {
        var company = Company.Create("Initial Name", "United States", "Initial Description").Value!;

        var result = company.Update("Updated Name", "  Canada  ", "Updated description");

        Assert.True(result.IsSuccess);
        Assert.Equal("Canada", result.Value!.Country);
    }

    [Fact]
    public void UpdateCompany_WithCountryLongerThanMaxLength_ReturnsCountryTooLongError()
    {
        var company = Company.Create("Initial Name", "United States", "Initial Description").Value!;

        var result = company.Update("Updated Name", new string('A', Company.MaxCountryLength + 1), "Updated description");

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.CountryTooLong, result.Error);
        Assert.Equal("United States", company.Country);
    }

    [Fact]
    public void UpdateCompany_WhenNameIsInvalid_DoesNotModifyExistingState()
    {
        var company = Company.Create("Initial Name", "Initial Country", "Initial Description").Value!;

        var result = company.Update("   ", "Updated Country", "Updated description");

        Assert.True(result.IsFailure);
        Assert.Equal(CompanyErrors.InvalidName, result.Error);
        Assert.Equal("Initial Name", company.Name);
        Assert.Equal("Initial Country", company.Country);
        Assert.Equal("Initial Description", company.Description);
    }
}
