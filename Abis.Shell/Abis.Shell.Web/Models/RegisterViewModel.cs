using Microsoft.AspNetCore.Mvc.Rendering;

namespace Abis.Shell.Web.Models;

public class RegisterViewModel
{
    public string Email { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }

    public int UserTypeId { get; set; } = 2;
    public int UserStateId { get; set; } = 1;
    public int GenderId { get; set; } = 3;

    // Dropdown listeleri
    public List<SelectListItem> UserTypes { get; set; } = new();
    public List<SelectListItem> UserStates { get; set; } = new();
    public List<SelectListItem> Genders { get; set; } = new();
}
