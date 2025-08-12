using FluentValidation;
using Abis.Shell.Web.Models;

namespace Abis.Shell.Web.Validators;

public class ResetPasswordViewModelValidator : AbstractValidator<ResetPasswordViewModel>
{
    public ResetPasswordViewModelValidator()
    {
        RuleFor(x => x.NewPassword)
        .NotEmpty().WithMessage("Yeni şifre boş olamaz.")
        .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalıdır.")
        .Matches("[A-Z]").WithMessage("Şifre en az bir büyük harf içermelidir.")
        .Matches("[a-z]").WithMessage("Şifre en az bir küçük harf içermelidir.")
        .Matches("[0-9]").WithMessage("Şifre en az bir rakam içermelidir.")
        .Matches("[^a-zA-Z0-9]").WithMessage("Şifre en az bir özel karakter içermelidir.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.NewPassword).WithMessage("Şifreler uyuşmuyor.");
    }
}