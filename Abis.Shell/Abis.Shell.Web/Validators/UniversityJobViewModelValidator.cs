using Abis.Shell.Web.Models;
using FluentValidation;

public class UniversityJobViewModelValidator : AbstractValidator<UniversityJobViewModel>
{
    public UniversityJobViewModelValidator()
    {
        RuleFor(x => x.UniversityId).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.StartDate).NotEmpty();
        RuleFor(x => x.EndDate)
            .Must((vm, end) => !end.HasValue || end.Value >= vm.StartDate)
            .WithMessage("Bitiş tarihi başlangıçtan önce olamaz.");
    }
}
