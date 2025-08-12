using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Abis.Shell.Web.Helpers;
using Abis.Shell.Web.Helpers.Interfaces;
using Abis.Shell.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Abis.Shell.Web.Controllers;

public class AccountController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IUserResetTokenRepository _userResetTokenRepository;
    private readonly EmailService _emailService;

    public AccountController(
        IUserRepository userRepository,
        IJwtTokenGenerator jwtTokenGenerator,
        IUserResetTokenRepository userResetTokenRepository,
        EmailService emailService
    )
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _userResetTokenRepository = userResetTokenRepository;
        _emailService = emailService;
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login()
    {
        return View(new LoginViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var user = await _userRepository.GetAsync(u =>
            u.Email == model.Email && !u.IsDeleted);

        if (user == null || user.PasswordHash != HashPassword(model.Password))
        {
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            TempData["ErrorMessage"] = "Giriş başarısız. Bilgilerinizi kontrol edin.";
            return View(model);
        }

        if (user.UserStateId != 1) // 1 = Aktif
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı durumu aktif değil.");
            TempData["ErrorMessage"] = "Hesabınız aktif değil.";
            return View(model);
        }

        var token = _jwtTokenGenerator.GenerateToken(user);

        Response.Cookies.Append("AbisShell.AuthToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddMinutes(60)
        });

        TempData["SuccessMessage"] = "Giriş başarılı. Hoş geldiniz!";
        return RedirectToAction("Index", "Dashboard");
    }

    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var bytes = Encoding.UTF8.GetBytes(password);
        var hash = sha256.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View(new ForgotPasswordViewModel());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        Console.WriteLine($"📥 Mail isteği geldi: {model.Email}");

        var user = await _userRepository.GetAsync(u => u.Email == model.Email && !u.IsDeleted);

        if (user == null)
        {
            Console.WriteLine("⚠️ Kullanıcı veritabanında bulunamadı.");
            ViewBag.Message = "Eğer e-posta sistemde kayıtlıysa, şifre sıfırlama bağlantısı gönderildi.";
            TempData["SuccessMessage"] = "Eğer e-posta sistemde kayıtlıysa, şifre sıfırlama bağlantısı gönderildi.";
            return View(); // PRG yapısını zorlamadım; akışı bozmadım
        }

        var token = Guid.NewGuid().ToString();
        var expireDate = DateTime.UtcNow.AddHours(1);

        var resetToken = new UserResetToken
        {
            UserId = user.Id,
            Token = token,
            ExpireDate = expireDate
        };
        await _userResetTokenRepository.AddAsync(resetToken);
        await _userResetTokenRepository.SaveAsync();

        var resetLink = Url.Action("ResetPassword", "Account", new { token }, Request.Scheme);

        await _emailService.SendEmailAsync(
            user.Email!,
            "Şifre Sıfırlama Talebi",
            $"<p>Merhaba {user.Name},</p>" +
            $"<p>Şifrenizi sıfırlamak için aşağıdaki bağlantıya tıklayabilirsiniz:</p>" +
            $"<p><a href='{resetLink}'>{resetLink}</a></p>" +
            "<p>Bağlantı 1 saat süreyle geçerlidir.</p>"
        );

        ViewBag.Message = "Eğer e-posta sistemde kayıtlıysa, şifre sıfırlama bağlantısı gönderildi.";
        TempData["SuccessMessage"] = "Şifre sıfırlama bağlantısı (varsa) e-posta adresine gönderildi.";
        return View();
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword(string token)
    {
        if (string.IsNullOrEmpty(token))
            return NotFound();

        var resetToken = await _userResetTokenRepository.GetValidTokenAsync(token);

        if (resetToken == null)
        {
            ViewBag.IsTokenValid = false;
            TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş bağlantı.";
            return View(new ResetPasswordViewModel());
        }

        ViewBag.IsTokenValid = true;
        return View(new ResetPasswordViewModel { Token = token });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var resetToken = await _userResetTokenRepository.GetValidTokenAsync(model.Token);
        if (resetToken == null)
        {
            ModelState.AddModelError(string.Empty, "Geçersiz veya süresi dolmuş bağlantı.");
            TempData["ErrorMessage"] = "Geçersiz veya süresi dolmuş bağlantı.";
            return View(model);
        }

        var user = resetToken.User!;
        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı.");
            TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
            return View(model);
        }

        if (resetToken.ExpireDate < DateTime.UtcNow)
        {
            ModelState.AddModelError(string.Empty, "Bu bağlantının süresi dolmuş. Lütfen tekrar şifre sıfırlama isteği gönderin.");
            TempData["ErrorMessage"] = "Bağlantının süresi dolmuş.";
            return View(model);
        }

        user.PasswordHash = HashPassword(model.NewPassword);
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveAsync();

        await _userResetTokenRepository.DeleteAsync(resetToken);
        await _userResetTokenRepository.SaveAsync();

        TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi.";
        return View("ResetPasswordSuccess");
    }

    [HttpGet]
    [Authorize]
    public IActionResult ChangePassword()
    {
        return View(new ChangePasswordViewModel());
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var email = User.Identity!.Name;
        var user = await _userRepository.GetAsync(u => u.Email == email && !u.IsDeleted);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Kullanıcı bulunamadı.");
            TempData["ErrorMessage"] = "Kullanıcı bulunamadı.";
            return View(model);
        }

        if (user.PasswordHash != HashPassword(model.CurrentPassword))
        {
            ModelState.AddModelError(string.Empty, "Mevcut şifreniz hatalı.");
            TempData["ErrorMessage"] = "Mevcut şifre hatalı.";
            return View(model);
        }

        user.PasswordHash = HashPassword(model.NewPassword);
        await _userRepository.UpdateAsync(user);
        await _userRepository.SaveAsync();

        // Token'ı sil → çıkış
        Response.Cookies.Delete("AbisShell.AuthToken");

        TempData["SuccessMessage"] = "Şifreniz güncellendi. Lütfen tekrar giriş yapın.";
        return RedirectToAction("Login", "Account");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register()
    {
        var model = new RegisterViewModel();
        LoadDropdowns(model);
        return View(model);
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            LoadDropdowns(model);
            return View(model);
        }

        var existingUser = await _userRepository.GetAsync(u => u.Email == model.Email && !u.IsDeleted);
        if (existingUser != null)
        {
            ModelState.AddModelError("Email", "Bu e-posta adresi zaten kayıtlı.");
            TempData["ErrorMessage"] = "Bu e-posta adresi zaten kayıtlı.";
            LoadDropdowns(model);
            return View(model);
        }

        var userRole = User.FindFirstValue(ClaimTypes.Role);
        bool isAdmin = userRole == "Admin";

        if (!isAdmin)
        {
            model.UserTypeId = 2; // Kullanıcı
            model.UserStateId = 1; // Aktif
            model.GenderId = 3;   // Belirtmek İstemiyorum
        }

        var hashedPassword = HashPassword(model.Password);

        var user = new User
        {
            Email = model.Email,
            Name = model.Name,
            Surname = model.Surname,
            UserName = model.Email,
            PasswordHash = hashedPassword,
            UserTypeId = model.UserTypeId,
            UserStateId = model.UserStateId,
            GenderId = model.GenderId,
            IsDeleted = false
        };

        await _userRepository.AddAsync(user);
        await _userRepository.SaveAsync();

        // Eski anahtar korunuyor ama yeni toast için SuccessMessage kullanıyoruz
        TempData["Message"] = "Kayıt başarılı!";
        TempData["SuccessMessage"] = "Kullanıcı kaydı başarılı.";
        return RedirectToAction("Login");
    }

    private void LoadDropdowns(RegisterViewModel model)
    {
        model.Genders = new List<SelectListItem>
        {
            new() { Value = "1", Text = "Erkek" },
            new() { Value = "2", Text = "Kadın" },
            new() { Value = "3", Text = "Belirtmek İstemiyorum" }
        };

        model.UserTypes = new List<SelectListItem>
        {
            new() { Value = "1", Text = "Admin" },
            new() { Value = "2", Text = "Kullanıcı" }
        };

        model.UserStates = new List<SelectListItem>
        {
            new() { Value = "1", Text = "Aktif" },
            new() { Value = "2", Text = "Pasif" }
        };
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("AbisShell.AuthToken");
        TempData["SuccessMessage"] = "Çıkış yapıldı.";
        return RedirectToAction("Login", "Account");
    }
}
