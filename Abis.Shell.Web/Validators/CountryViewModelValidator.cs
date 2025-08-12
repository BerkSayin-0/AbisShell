using FluentValidation;
using Abis.Shell.Web.Models;

namespace Abis.Shell.Web.Validators;

public class CountryViewModelValidator : AbstractValidator<CountryViewModel>
{
    public CountryViewModelValidator()
    {
        RuleFor(x => x.NameTurkish)
            .NotEmpty().WithMessage("Türkçe isim zorunludur.");

        RuleFor(x => x.NameEnglish)
            .NotEmpty().WithMessage("İngilizce isim zorunludur.");

        RuleFor(x => x.IsoCountryCode)
            .NotEmpty().WithMessage("ISO kodu zorunludur.");

        RuleFor(x => x.Iso3CountryCode)
            .NotEmpty().WithMessage("ISO3 kodu zorunludur.");

        RuleFor(x => x.DialCode)
            .NotEmpty().WithMessage("Dial code zorunludur.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Para birimi zorunludur.");
    }
}
