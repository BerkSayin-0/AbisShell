using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace Abis.Shell.Web.Controllers;

public class UserController : Controller
{
    private readonly IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    // GET: /User
    public async Task<IActionResult> Index()
    {
        var users = await _userRepository.GetAll()
            .Include(u => u.UserType)
            .Include(u => u.UserState)
            .Include(u => u.Gender)
            .ToListAsync();

        return View(users);
    }

    // GET: /User/Create
    public IActionResult Create()
    {
        return View(new User());
    }

    // POST: /User/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(User user)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Lütfen formu geçerli bilgilerle doldurun.";
            return View(user);
        }

        // Şifreyi hashle (mevcut mantığı bozmadım)
        user.PasswordHash = HashPassword("default123"); // varsayılan ya da formdan gelen şifre

        await _userRepository.AddAsync(user);
        await _userRepository.SaveAsync();

        TempData["SuccessMessage"] = "Kullanıcı başarıyla oluşturuldu.";
        return RedirectToAction("Index");
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }
}
