using FluentValidation;

namespace CEM.Api.Features.Companies.CreateCompany;

public class CreateCompanyRequestValidator : AbstractValidator<CreateCompanyRequest>
{
    public CreateCompanyRequestValidator()
    {
        RuleFor(x => x.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage(CompanyErrors.InvalidName.Description)
            .MaximumLength(Company.MaxNameLength).WithMessage(CompanyErrors.NameTooLong.Description);

        RuleFor(x => x.Country)
            .MaximumLength(Company.MaxCountryLength).WithMessage(CompanyErrors.CountryTooLong.Description);
    }
}
