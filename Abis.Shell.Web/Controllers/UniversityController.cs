using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Abis.Shell.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Abis.Shell.Web.Controllers;

[Authorize]
public class UniversityController : Controller
{
    private readonly IUniversityRepository _universityRepository;
    private readonly ICountryRepository _countryRepository;

    public UniversityController(IUniversityRepository universityRepository, ICountryRepository countryRepository)
    {
        _universityRepository = universityRepository;
        _countryRepository = countryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var universities = (await _universityRepository.GetAllAsync())
            .Where(u => !u.IsDeleted)
            .ToList();

        return View(universities);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateCountriesAsync();
        return View(new UniversityViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(UniversityViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            await PopulateCountriesAsync();
            return View(model);
        }

        var university = new University
        {
            CountryId = model.CountryId!.Value,
            Name = model.Name,
            NameSecondary = model.NameSecondary,
            Telephone = model.Telephone,
            Fax = model.Fax,
            WebAddress = model.WebAddress,
            WebAddress2 = model.WebAddress2,
            YoksisId = model.YoksisId,
            IsActive = model.IsActive,
            IsDeleted = false
        };

        await _universityRepository.AddAsync(university);
        await _universityRepository.SaveAsync();

        TempData["SuccessMessage"] = "Üniversite başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var universities = await _universityRepository.GetAllAsync();
        var university = universities.FirstOrDefault(u => u.Id == id && !u.IsDeleted);

        if (university == null)
            return NotFound();

        var viewModel = new UniversityViewModel
        {
            Id = university.Id,
            CountryId = university.CountryId,
            Name = university.Name,
            NameSecondary = university.NameSecondary,
            Telephone = university.Telephone,
            Fax = university.Fax,
            WebAddress = university.WebAddress,
            WebAddress2 = university.WebAddress2,
            IsActive = university.IsActive,
            YoksisId = university.YoksisId
        };

        await PopulateCountriesAsync();
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(UniversityViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            await PopulateCountriesAsync();
            return View(model);
        }

        var universities = await _universityRepository.GetAllAsync();
        var university = universities.FirstOrDefault(u => u.Id == model.Id && !u.IsDeleted);

        if (university == null)
            return NotFound();

        university.CountryId = model.CountryId ?? 0;
        university.Name = model.Name;
        university.NameSecondary = model.NameSecondary;
        university.Telephone = model.Telephone;
        university.Fax = model.Fax;
        university.WebAddress = model.WebAddress;
        university.WebAddress2 = model.WebAddress2;
        university.YoksisId = model.YoksisId;
        university.IsActive = model.IsActive;

        await _universityRepository.UpdateAsync(university);
        await _universityRepository.SaveAsync();

        TempData["SuccessMessage"] = "Üniversite bilgileri güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var universities = await _universityRepository.GetAllAsync();
        var university = universities.FirstOrDefault(u => u.Id == id && !u.IsDeleted);

        if (university == null)
            return NotFound();

        return View(university);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var universities = await _universityRepository.GetAllAsync();
        var university = universities.FirstOrDefault(u => u.Id == id && !u.IsDeleted);

        if (university != null)
        {
            university.IsDeleted = true;
            await _universityRepository.SaveAsync();
            TempData["SuccessMessage"] = "Üniversite silindi.";
        }

        return RedirectToAction("Index");
    }

    private async Task PopulateCountriesAsync()
    {
        var countries = (await _countryRepository.GetAllAsync())
            .Where(c => !c.IsDeleted)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.NameTurkish
            }).ToList();

        ViewBag.Countries = countries;
    }
}
