using CEM.Api.Domain.Common;

namespace CEM.Api.Features.Companies;

public sealed class Company
{
    public const int MaxNameLength = 255;

    public byte Id { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    private Company()
    {
    }

    public static Result<Company> Create(string? name, string? description)
    {
        var nameResult = NormalizeName(name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        var normalizedDescription = NormalizeDescription(description);

        return Result<Company>.Success(new Company
        {
            Name = nameResult.Value!,
            Description = normalizedDescription
        });
    }

    public Result<Company> Update(string? name, string? description)
    {
        var nameResult = NormalizeName(name);
        if (nameResult.IsFailure)
            return nameResult.Error;

        var normalizedDescription = NormalizeDescription(description);

        Name = nameResult.Value!;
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

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

    internal static Company CreateUnsafe(string name, string? description = null)
    {
        return new Company
        {
            Name = name,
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

    public static readonly Error DuplicateName = new(
        "Company.DuplicateName",
        "A company with this name already exists.",
        ErrorType.Conflict);

    public static readonly Error NotFound = new(
        "Company.NotFound",
        "The company does not exist.",
        ErrorType.NotFound);
}
