using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Abis.Shell.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Abis.Shell.Web.Controllers;

[Authorize]
public class TenantController : Controller
{
    private readonly ITenantRepository _tenantRepository;
    private readonly IUniversityRepository _universityRepository;

    public TenantController(ITenantRepository tenantRepository, IUniversityRepository universityRepository)
    {
        _tenantRepository = tenantRepository;
        _universityRepository = universityRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var universities = (await _universityRepository.GetAllAsync())
            .Where(u => u.IsActive)
            .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name })
            .ToList();

        var viewModel = new TenantViewModel { Universities = universities };
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TenantViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            // dropdown yeniden doldurulsun
            model.Universities = (await _universityRepository.GetAllAsync())
                .Where(u => u.IsActive)
                .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name })
                .ToList();
            return View(model);
        }

        var tenant = new Tenant
        {
            Name = model.Name,
            WebAddress = model.WebAddress,
            UniversityId = model.UniversityId,
            IsDeleted = false,
            IsEnabled = false,
            IsSuspended = false,
            IsSetupInProgress = false,
            IpAddress = "127.0.0.1",
            IsReviewerSSOEnabled = false
        };

        await _tenantRepository.AddAsync(tenant);
        await _tenantRepository.SaveAsync();

        TempData["SuccessMessage"] = "Kiracı başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var tenant = await _tenantRepository.GetAsync(t => t.Id == id && !t.IsDeleted);
        if (tenant == null) return NotFound();

        var universities = (await _universityRepository.GetAllAsync())
            .Where(u => u.IsActive)
            .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name })
            .ToList();

        var viewModel = new TenantViewModel
        {
            Name = tenant.Name,
            WebAddress = tenant.WebAddress,
            UniversityId = tenant.UniversityId,
            Universities = universities
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(TenantViewModel model, int id)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            model.Universities = (await _universityRepository.GetAllAsync())
                .Where(u => u.IsActive)
                .Select(u => new SelectListItem { Value = u.Id.ToString(), Text = u.Name })
                .ToList();
            return View(model);
        }

        var tenant = await _tenantRepository.GetAsync(t => t.Id == id && !t.IsDeleted);
        if (tenant == null) return NotFound();

        tenant.Name = model.Name;
        tenant.WebAddress = model.WebAddress;
        tenant.UniversityId = model.UniversityId;

        await _tenantRepository.UpdateAsync(tenant);
        await _tenantRepository.SaveAsync();

        TempData["SuccessMessage"] = "Kiracı bilgileri güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var tenant = await _tenantRepository.GetAsync(t => t.Id == id && !t.IsDeleted);
        if (tenant == null) return NotFound();

        tenant.IsDeleted = true;
        await _tenantRepository.SaveAsync();

        TempData["SuccessMessage"] = "Kiracı silindi.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var tenants = await _tenantRepository.GetAllAsync();
        var tenant = tenants
            .AsQueryable()
            .Include(t => t.University)
            .FirstOrDefault(t => t.Id == id && !t.IsDeleted);

        if (tenant == null) return NotFound();

        var model = new TenantDetailsViewModel
        {
            Name = tenant.Name,
            WebAddress = tenant.WebAddress,
            UniversityName = tenant.University?.Name,
            IsEnabled = tenant.IsEnabled,
            IsSuspended = tenant.IsSuspended,
            IsSetupInProgress = tenant.IsSetupInProgress,
            IpAddress = tenant.IpAddress,
            IpAddress2 = tenant.IpAddress2,
            RootService = tenant.RootService,
            BapsisAddress = tenant.BapsisAddress,
            IsReviewerSSOEnabled = tenant.IsReviewerSSOEnabled,
            ReviewerSSOAddress = tenant.ReviewerSSOAddress,
            HasNewAvesis = tenant.HasNewAvesis,
            AbisisAddress = tenant.AbisisAddress,
            HasNewBapsis = tenant.HasNewBapsis
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Index(string search)
    {
        var tenants = await _tenantRepository.GetAllAsync();
        var query = tenants.AsQueryable()
            .Where(t => !t.IsDeleted);

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(t =>
                EF.Functions.ILike(t.Name, $"%{search}%") ||
                EF.Functions.ILike(t.WebAddress, $"%{search}%"));
        }

        query = query.Include(t => t.University);
        var tenantEntities = query.ToList();

        var tenantsVM = tenantEntities.Select(t => new TenantListViewModel
        {
            Id = t.Id,
            Name = t.Name ?? "(İsimsiz)",
            WebAddress = t.WebAddress ?? "-",
            UniversityName = t.University != null ? t.University.Name : "-",
            IsEnabled = t.IsEnabled,
            IsSuspended = t.IsSuspended,
            IsSetupInProgress = t.IsSetupInProgress
        }).ToList();

        return View(tenantsVM);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleEnabled(int id)
    {
        var tenant = await _tenantRepository.GetAsync(t => t.Id == id && !t.IsDeleted);
        if (tenant == null) return NotFound();

        tenant.IsEnabled = !tenant.IsEnabled;
        await _tenantRepository.SaveAsync();

        TempData["SuccessMessage"] = tenant.IsEnabled ? "Kiracı etkinleştirildi." : "Kiracı devre dışı bırakıldı.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSuspended(int id)
    {
        var tenant = await _tenantRepository.GetAsync(t => t.Id == id && !t.IsDeleted);
        if (tenant == null) return NotFound();

        tenant.IsSuspended = !tenant.IsSuspended;
        await _tenantRepository.SaveAsync();

        TempData["SuccessMessage"] = tenant.IsSuspended ? "Kiracı askıya alındı." : "Kiracı askıdan indirildi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSetup(int id)
    {
        var tenant = await _tenantRepository.GetAsync(t => t.Id == id && !t.IsDeleted);
        if (tenant == null) return NotFound();

        tenant.IsSetupInProgress = !tenant.IsSetupInProgress;
        await _tenantRepository.SaveAsync();

        TempData["SuccessMessage"] = tenant.IsSetupInProgress ? "Kurulum başlatıldı." : "Kurulum durduruldu.";
        return RedirectToAction("Index");
    }
}
