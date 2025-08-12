using FluentValidation;
using Abis.Shell.Web.Models;

namespace Abis.Shell.Web.Validators;

public class UniversityViewModelValidator : AbstractValidator<UniversityViewModel>
{
    public UniversityViewModelValidator()
    {
        RuleFor(x => x.CountryId)
            .NotNull().WithMessage("Lütfen ülke seçiniz.")
            .GreaterThan(0).WithMessage("Geçerli bir ülke seçiniz.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Üniversite adı boş olamaz.")
            .MaximumLength(150).WithMessage("Üniversite adı en fazla 150 karakter olabilir.");

        RuleFor(x => x.WebAddress)
            .MaximumLength(200).WithMessage("Web adresi en fazla 200 karakter olabilir.");

        RuleFor(x => x.WebAddress2)
            .MaximumLength(200).WithMessage("Web adresi (ikincil) en fazla 200 karakter olabilir.");

        RuleFor(x => x.Telephone)
            .MaximumLength(50).WithMessage("Telefon numarası en fazla 50 karakter olabilir.");

        RuleFor(x => x.Fax)
            .MaximumLength(50).WithMessage("Fax numarası en fazla 50 karakter olabilir.");
    }
}
