using Abis.Shell.Domain.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Abis.Shell.Web.Models;

public class UniversityJobViewModel
{
    public int? Id { get; set; }
    public int UniversityId { get; set; }

    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime? EndDate { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Active;

    // Görüntüleme için
    public string? UniversityName { get; set; }

    // Eğer Create ekranına "üniversite seçimi" de koymak istersen:
    public List<SelectListItem>? UniversityOptions { get; set; }
}
