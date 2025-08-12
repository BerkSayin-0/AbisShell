using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Abis.Shell.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Abis.Shell.Web.Controllers;

[Authorize]
public class CountryController : Controller
{
    private readonly ICountryRepository _countryRepository;

    public CountryController(ICountryRepository countryRepository)
    {
        _countryRepository = countryRepository;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var countries = await _countryRepository.GetAllAsync();
        var activeCountries = countries.Where(c => !c.IsDeleted).ToList();
        return View(activeCountries);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CountryViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CountryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            return View(model);
        }

        var country = new Country
        {
            NameTurkish = model.NameTurkish!,
            NameEnglish = model.NameEnglish!,
            IsoCountryCode = model.IsoCountryCode!,
            Iso3CountryCode = model.Iso3CountryCode!,
            DialCode = model.DialCode!,
            Currency = model.Currency!,
            Latitude = model.Latitude,
            Longitude = model.Longitude,
            IsDeleted = false
        };

        await _countryRepository.AddAsync(country);
        await _countryRepository.SaveAsync();

        TempData["SuccessMessage"] = "Ülke başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var country = await _countryRepository.GetByIdAsync(id);
        if (country == null || country.IsDeleted)
        {
            return NotFound();
        }

        var model = new CountryViewModel
        {
            Id = country.Id,
            NameTurkish = country.NameTurkish,
            NameEnglish = country.NameEnglish,
            IsoCountryCode = country.IsoCountryCode,
            Iso3CountryCode = country.Iso3CountryCode,
            DialCode = country.DialCode,
            Currency = country.Currency,
            Latitude = country.Latitude,
            Longitude = country.Longitude
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(CountryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            return View(model);
        }

        var country = await _countryRepository.GetByIdAsync(model.Id);
        if (country == null || country.IsDeleted)
        {
            return NotFound();
        }

        country.NameTurkish = model.NameTurkish!;
        country.NameEnglish = model.NameEnglish!;
        country.IsoCountryCode = model.IsoCountryCode!;
        country.Iso3CountryCode = model.Iso3CountryCode!;
        country.DialCode = model.DialCode!;
        country.Currency = model.Currency!;
        country.Latitude = model.Latitude;
        country.Longitude = model.Longitude;

        await _countryRepository.UpdateAsync(country);
        await _countryRepository.SaveAsync();

        TempData["SuccessMessage"] = "Ülke bilgileri güncellendi.";
        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var country = await _countryRepository.GetByIdAsync(id);
        if (country == null || country.IsDeleted)
        {
            return NotFound();
        }

        country.IsDeleted = true;
        await _countryRepository.SaveAsync();

        TempData["SuccessMessage"] = "Ülke silindi.";
        return RedirectToAction("Index");
    }
}
