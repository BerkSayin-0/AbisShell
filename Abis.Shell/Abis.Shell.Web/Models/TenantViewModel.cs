using Microsoft.AspNetCore.Mvc.Rendering;

namespace Abis.Shell.Web.Models;

public class TenantViewModel
{
    public string? Name { get; set; }

    public string? WebAddress { get; set; }

    public int? UniversityId { get; set; }

    public List<SelectListItem>? Universities { get; set; }
}