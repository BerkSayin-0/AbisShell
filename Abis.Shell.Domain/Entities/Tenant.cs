namespace Abis.Shell.Domain.Entities;

public class Tenant
{
    public int Id { get; set; }

    public string? Name { get; set; }
    public int? UniversityId { get; set; }
    public string? WebAddress { get; set; }

    public bool IsEnabled { get; set; }
    public bool IsSuspended { get; set; }
    public bool IsSetupInProgress { get; set; }

    public string? IpAddress { get; set; }
    public string? IpAddress2 { get; set; }
    public string? RootService { get; set; }
    public string? BapsisAddress { get; set; }

    public bool IsReviewerSSOEnabled { get; set; }
    public string? ReviewerSSOAddress { get; set; }

    public bool HasNewAvesis { get; set; }
    public string? AbisisAddress { get; set; }
    public bool HasNewBapsis { get; set; }

    public bool IsDeleted { get; set; }

    public University? University { get; set; }
}
