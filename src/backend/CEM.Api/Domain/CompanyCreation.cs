using CEM.Api.Domain.Entities;
using CEM.Api.Domain.Common;

namespace CEM.Api.Domain;

public static class CompanyErrors
{
    public const int MaxNameLength = 255;

    public static readonly Error InvalidName = new(
        "Company.InvalidName",
        "Company name cannot be null or whitespace.");

    public static readonly Error NameTooLong = new(
        "Company.NameTooLong",
        $"Company name cannot exceed {MaxNameLength} characters.");

    public static readonly Error DuplicateName = new(
        "Company.DuplicateName",
        "A company with this name already exists.");
}

public static class CompanyCreationValidator
{
    public static Result<bool> ValidateName(
        string? name,
        IEnumerable<string> existingNames)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<bool>.Failure(CompanyErrors.InvalidName);
        }

        if (name.Trim().Length > CompanyErrors.MaxNameLength)
        {
            return Result<bool>.Failure(CompanyErrors.NameTooLong);
        }

        if (existingNames.Contains(
            name.Trim(),
            StringComparer.OrdinalIgnoreCase))
        {
            return Result<bool>.Failure(CompanyErrors.DuplicateName);
        }

        return Result<bool>.Success(true);
    }
}

public static class CompanyCreator
{
    public static Result<Company> Create(
        string? name,
        string? description,
        IEnumerable<string> existingNames)
    {
        var validation = CompanyCreationValidator.ValidateName(
            name,
            existingNames);

        if (validation.IsFailure)
        {
            return Result<Company>.Failure(validation.Error!);
        }

        var company = new Company
        {
            Name = name!.Trim(),
            Description = description
        };

        return Result<Company>.Success(company);
        }
}
