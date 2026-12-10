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
        var normalizedName = name?.Trim();

        if (string.IsNullOrWhiteSpace(normalizedName))
            return CompanyErrors.InvalidName;

        if (normalizedName.Length > MaxNameLength)
            return CompanyErrors.NameTooLong;

        var normalizedDescription = string.IsNullOrWhiteSpace(description)
            ? null
            : description.Trim();

        return Result<Company>.Success(new Company
        {
            Name = normalizedName,
            Description = normalizedDescription
        });
    }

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
