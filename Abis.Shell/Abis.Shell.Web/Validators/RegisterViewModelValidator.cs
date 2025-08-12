using FluentValidation;
using Abis.Shell.Web.Models;

public class RegisterViewModelValidator : AbstractValidator<RegisterViewModel>
{
    public RegisterViewModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("E-posta adresi zorunludur.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ad alanı zorunludur.");

        RuleFor(x => x.Surname)
            .NotEmpty().WithMessage("Soyad alanı zorunludur.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Şifre boş olamaz.")
            .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalıdır.")
            .Matches("[A-Z]").WithMessage("Şifre en az bir büyük harf içermelidir.")
            .Matches("[a-z]").WithMessage("Şifre en az bir küçük harf içermelidir.")
            .Matches("[0-9]").WithMessage("Şifre en az bir rakam içermelidir.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Şifre en az bir özel karakter içermelidir.");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("Şifre tekrar zorunludur.")
            .Equal(x => x.Password).WithMessage("Şifreler eşleşmiyor.");

        RuleFor(x => x.UserTypeId)
            .GreaterThan(0).WithMessage("Geçerli bir kullanıcı tipi seçiniz.");

        RuleFor(x => x.UserStateId)
            .GreaterThan(0).WithMessage("Geçerli bir kullanıcı durumu seçiniz.");

        RuleFor(x => x.GenderId)
            .GreaterThan(0).WithMessage("Geçerli bir cinsiyet seçiniz.");
    }
}
