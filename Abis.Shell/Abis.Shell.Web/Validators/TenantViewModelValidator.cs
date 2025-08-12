using FluentValidation;
using Abis.Shell.Web.Models;

namespace Abis.Shell.Web.Validators;

public class TenantViewModelValidator : AbstractValidator<TenantViewModel>
{
    public TenantViewModelValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name alanı zorunludur.")
            .MaximumLength(100).WithMessage("Name en fazla 100 karakter olabilir.");

        RuleFor(x => x.WebAddress)
            .NotEmpty().WithMessage("WebAddress zorunludur.")
            .MaximumLength(200).WithMessage("WebAddress en fazla 200 karakter olabilir.");

        RuleFor(x => x.UniversityId)
            .NotNull().WithMessage("University seçimi zorunludur.")
            .GreaterThan(0).WithMessage("Geçerli bir üniversite seçiniz.");
    }
}

