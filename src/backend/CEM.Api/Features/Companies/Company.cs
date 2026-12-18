using CEM.Api.Domain.Common;

namespace CEM.Api.Features.Companies;

public sealed class Company
{
    public const int MaxNameLength = 255;
    public const int MaxCountryLength = 150;

    public short Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Country { get; private set; }
    public string? Description { get; private set; }

    private Company()
    {
    }

    public static Result<Company> Create(string? name, string? country, string? description)
    {
        var nameResult = NormalizeName(name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        var countryResult = NormalizeCountry(country);
        if (countryResult.IsFailure)
            return countryResult.Error;

        var normalizedDescription = NormalizeDescription(description);

        return Result<Company>.Success(new Company
        {
            Name = nameResult.Value,
            Country = countryResult.Value,
            Description = normalizedDescription
        });
    }

    public Result<Company> Update(string? name, string? country, string? description)
    {
        var nameResult = NormalizeName(name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        var countryResult = NormalizeCountry(country);
        if (countryResult.IsFailure)
            return countryResult.Error;

        var normalizedDescription = NormalizeDescription(description);

        Name = nameResult.Value;
        Country = countryResult.Value;
        Description = normalizedDescription;

        return Result<Company>.Success(this);
    }

    private static Result<string> NormalizeName(string? name)
    {
        var normalizedName = name?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
            return CompanyErrors.InvalidName;

        if (normalizedName.Length > MaxNameLength)
            return CompanyErrors.NameTooLong;

        return Result<string>.Success(normalizedName);
    }

    private static Result<string?> NormalizeCountry(string? country)
    {
        var normalizedCountry = country?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedCountry))
            return Result<string?>.Success(null);

        if (normalizedCountry.Length > MaxCountryLength)
            return CompanyErrors.CountryTooLong;

        return Result<string?>.Success(normalizedCountry);
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

    internal static Company CreateUnsafe(string name, string? country = null, string? description = null)
    {
        return new Company
        {
            Name = name,
            Country = country,
            Description = description
        };
    }
}

public static class CompanyErrors
{
    public static readonly Error InvalidName = new(
        "Company.InvalidName",
        "Company name cannot be null or whitespace.",
        ErrorType.Validation);

    public static readonly Error NameTooLong = new(
        "Company.NameTooLong",
        $"Company name cannot exceed {Company.MaxNameLength} characters.",
        ErrorType.Validation);

    public static readonly Error CountryTooLong = new(
        "Company.CountryTooLong",
        $"Company country cannot exceed {Company.MaxCountryLength} characters.",
        ErrorType.Validation);

    public static readonly Error DuplicateName = new(
        "Company.DuplicateName",
        "A company with this name already exists.",
        ErrorType.Conflict);

    public static readonly Error NotFound = new(
        "Company.NotFound",
        "The company does not exist.",
        ErrorType.NotFound);

    // Temporary: how to delete companies that have related data will be evaluated later.
    public static readonly Error HasLocations = new(
        "Company.HasLocations",
        "The company has locations and cannot be deleted.",
        ErrorType.Conflict);
}
