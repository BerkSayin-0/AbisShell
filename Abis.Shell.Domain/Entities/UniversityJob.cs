using Abis.Shell.Domain.Entities.Common;
using Abis.Shell.Domain.Enums;

namespace Abis.Shell.Domain.Entities;

public class UniversityJob : BaseEntity, ISoftDelete
{
    public int Id { get; set; }

    // FK
    public int UniversityId { get; set; }
    public University University { get; set; } = null!;

    // Fields
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime? EndDate { get; set; }
    public JobStatus Status { get; set; } = JobStatus.Active;

    // Soft delete
    public bool IsDeleted { get; set; }
}
