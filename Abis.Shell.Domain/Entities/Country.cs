using System.ComponentModel.DataAnnotations.Schema;

namespace Abis.Shell.Domain.Entities;

public class Country
{
    public int Id { get; set; }

    public string? NameTurkish { get; set; }
    public string? NameEnglish { get; set; }

    public int? LegacyId { get; set; }
    public int? YoksisCountryId { get; set; }
    public int? RegionId { get; set; }

    public string? IsoCountryCode { get; set; }
    public string? Iso3CountryCode { get; set; }
    public string? DialCode { get; set; }
    public string? Currency { get; set; }

    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }

    public bool IsDeleted { get; set; }

    [NotMapped]
    public ICollection<University>? Universities { get; set; }
}
