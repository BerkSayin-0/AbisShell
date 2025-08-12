namespace Abis.Shell.Web.Models;

public class TenantListViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string UniversityName { get; set; }
    public string WebAddress { get; set; }

    public bool IsEnabled { get; set; }
    public bool IsSuspended { get; set; }
    public bool IsSetupInProgress { get; set; }

}