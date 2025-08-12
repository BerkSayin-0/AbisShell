using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Abis.Shell.Domain.Enums;
using Abis.Shell.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Abis.Shell.Web.Controllers;

[Authorize]
public class UniversityJobController : Controller
{
    private readonly IUniversityJobRepository _jobRepo;
    private readonly IUniversityRepository _uniRepo;

    public UniversityJobController(IUniversityJobRepository jobRepo, IUniversityRepository uniRepo)
    {
        _jobRepo = jobRepo;
        _uniRepo = uniRepo;
    }

    private static DateTime FixDate(DateTime date)
    {
        if (date.TimeOfDay == TimeSpan.Zero)
            date = date.Date.AddHours(12);
        return date;
    }

    public async Task<IActionResult> Index(int? universityId)
    {
        var items = universityId.HasValue
            ? (await _jobRepo.GetByUniversityIdAsync(universityId.Value)).OrderBy(x => x.Id).ToList()
            : (await _jobRepo.GetWithUniversityAsync()).OrderBy(x => x.Id).ToList();

        var vm = items.Select(x => new UniversityJobViewModel
        {
            Id = x.Id,
            UniversityId = x.UniversityId,
            UniversityName = x.University?.Name,
            Title = x.Title,
            Description = x.Description,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            Status = x.Status
        }).ToList();

        ViewBag.CurrentUniversityId = universityId;
        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Create(int? universityId)
    {
        var model = new UniversityJobViewModel
        {
            StartDate = DateTime.Today,
            Status = JobStatus.Active
        };

        var universities = await _uniRepo.GetAllAsync();
        model.UniversityOptions = universities
            .Select(u => new SelectListItem(u.Name, u.Id.ToString()))
            .ToList();

        if (universityId.HasValue && universityId.Value > 0)
            model.UniversityId = universityId.Value;

        return View(model);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UniversityJobViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            var universities = await _uniRepo.GetAllAsync();
            vm.UniversityOptions = universities
                .Select(u => new SelectListItem(u.Name, u.Id.ToString()))
                .ToList();
            return View(vm);
        }

        var entity = new UniversityJob
        {
            UniversityId = vm.UniversityId,
            Title = vm.Title,
            Description = vm.Description,
            StartDate = FixDate(vm.StartDate),
            EndDate = vm.EndDate.HasValue ? FixDate(vm.EndDate.Value) : null,
            Status = vm.Status
        };

        await _jobRepo.AddAsync(entity);
        await _jobRepo.SaveAsync();

        // Geri uyumluluk + toast
        TempData["Success"] = "İş kaydı oluşturuldu.";
        TempData["SuccessMessage"] = "İş kaydı oluşturuldu.";
        return RedirectToAction(nameof(Index), new { universityId = vm.UniversityId });
    }

    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var x = await _jobRepo.GetByIdAsync(id);
        if (x is null) return NotFound();

        var vm = new UniversityJobViewModel
        {
            Id = x.Id,
            UniversityId = x.UniversityId,
            Title = x.Title,
            Description = x.Description,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            Status = x.Status
        };

        var universities = await _uniRepo.GetAllAsync();
        vm.UniversityOptions = universities
            .Select(u => new SelectListItem(u.Name, u.Id.ToString(), u.Id == vm.UniversityId))
            .ToList();

        return View(vm);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UniversityJobViewModel vm)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            var universities = await _uniRepo.GetAllAsync();
            vm.UniversityOptions = universities
                .Select(u => new SelectListItem(u.Name, u.Id.ToString(), u.Id == vm.UniversityId))
                .ToList();
            return View(vm);
        }

        var x = await _jobRepo.GetByIdAsync(vm.Id!.Value);
        if (x is null) return NotFound();

        x.UniversityId = vm.UniversityId;
        x.Title = vm.Title;
        x.Description = vm.Description;
        x.StartDate = FixDate(vm.StartDate);
        x.EndDate = vm.EndDate.HasValue ? FixDate(vm.EndDate.Value) : null;
        x.Status = vm.Status;

        await _jobRepo.UpdateAsync(x);
        await _jobRepo.SaveAsync();

        TempData["Success"] = "İş kaydı güncellendi.";
        TempData["SuccessMessage"] = "İş kaydı güncellendi.";
        return RedirectToAction(nameof(Index), new { universityId = vm.UniversityId });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var x = await _jobRepo.GetByIdAsync(id);
        if (x is null) return NotFound();

        var uniId = x.UniversityId;
        await _jobRepo.DeleteAsync(x);
        await _jobRepo.SaveAsync();

        TempData["Success"] = "İş kaydı silindi.";
        TempData["SuccessMessage"] = "İş kaydı silindi.";
        return RedirectToAction(nameof(Index), new { universityId = uniId });
    }

    public async Task<IActionResult> Details(int id)
    {
        var x = await _jobRepo.GetByIdAsync(id);
        if (x is null) return NotFound();

        var vm = new UniversityJobViewModel
        {
            Id = x.Id,
            UniversityId = x.UniversityId,
            UniversityName = x.University?.Name,
            Title = x.Title,
            Description = x.Description,
            StartDate = x.StartDate,
            EndDate = x.EndDate,
            Status = x.Status
        };

        return View(vm);
    }

    // Index’te artık kullanılmıyor; kalsın ama çağrılmıyor.
    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleComplete(int id)
    {
        var x = await _jobRepo.GetByIdAsync(id);
        if (x is null) return NotFound();

        if (x.Status == JobStatus.Completed)
        {
            x.Status = JobStatus.Active;
            x.EndDate = null;
        }
        else
        {
            x.Status = JobStatus.Completed;
            if (!x.EndDate.HasValue)
                x.EndDate = FixDate(DateTime.Today);
        }

        await _jobRepo.SaveAsync();

        TempData["Success"] = x.Status == JobStatus.Completed
            ? "İş tamamlandı."
            : "Tamamlandı durumu geri alındı.";
        TempData["SuccessMessage"] = (string)TempData["Success"]!;
        return RedirectToAction(nameof(Index), new { universityId = x.UniversityId });
    }
}
