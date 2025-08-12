namespace Abis.Shell.Domain.Entities;

public class University
{
    public int Id { get; set; }
    public int CountryId { get; set; }

    public string? Name { get; set; }
    public string? NameSecondary { get; set; }
    public string? Telephone { get; set; }
    public string? Fax { get; set; }
    public string? WebAddress { get; set; }
    public string? WebAddress2 { get; set; }

    public bool IsActive { get; set; }
    public int? YoksisId { get; set; }
    public bool IsDeleted { get; set; }

    public Country? Country { get; set; }
    public ICollection<Tenant>? Tenants { get; set; }
}
