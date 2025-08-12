namespace Abis.Shell.Web.Models;

public class CountryViewModel
{
    public int Id { get; set; }

    public string NameTurkish { get; set; }

    public string NameEnglish { get; set; }

    public string IsoCountryCode { get; set; }

    public string Iso3CountryCode { get; set; }

    public string DialCode { get; set; }

    public string Currency { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public bool IsDeleted { get; set; } = false;
}
