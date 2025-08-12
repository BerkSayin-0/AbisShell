namespace Abis.Shell.Web.Models;

public class TenantDetailsViewModel
{
    public string Name { get; set; }
    public string WebAddress { get; set; }
    public string UniversityName { get; set; }

    public bool IsEnabled { get; set; }
    public bool IsSuspended { get; set; }
    public bool IsSetupInProgress { get; set; }

    public string IpAddress { get; set; }
    public string IpAddress2 { get; set; }
    public string RootService { get; set; }
    public string BapsisAddress { get; set; }

    public bool IsReviewerSSOEnabled { get; set; }
    public string ReviewerSSOAddress { get; set; }

    public bool HasNewAvesis { get; set; }
    public string AbisisAddress { get; set; }
    public bool HasNewBapsis { get; set; }
}