using Abis.Shell.Data;
using Abis.Shell.Domain.Entities;

namespace Abis.Shell.DbSetup;

public static class DbSeeder
{
    public static void SeedCountriesAndUniversities(AbisDbContext context)
    {
        if (!context.Countries.Any())
        {
            var countries = new List<Country>
{
    new Country { NameTurkish = "Türkiye", NameEnglish = "Turkey", LegacyId = 1, IsoCountryCode = "TR", Iso3CountryCode = "TUR", DialCode = "+90", Currency = "TRY" },
    new Country { NameTurkish = "Almanya", NameEnglish = "Germany", LegacyId = 2, IsoCountryCode = "DE", Iso3CountryCode = "DEU", DialCode = "+49", Currency = "EUR" },
    new Country { NameTurkish = "Amerika", NameEnglish = "United States", LegacyId = 3, IsoCountryCode = "US", Iso3CountryCode = "USA", DialCode = "+1", Currency = "USD" }
};

            context.Countries.AddRange(countries);
            context.SaveChanges();
        }

        if (!context.Universities.Any())
        {
            var turkey = context.Countries.FirstOrDefault(c => c.IsoCountryCode == "TR");
            var germany = context.Countries.FirstOrDefault(c => c.IsoCountryCode == "DE");

            var universities = new List<University>
{
    new University {
        CountryId = turkey.Id,
        Name = "İstanbul Üniversitesi",
        NameSecondary = "Istanbul University",
        Telephone = "+90 212 123 4567",
        Fax = "+90 212 123 4568",
        WebAddress = "https://www.istanbul.edu.tr",
        WebAddress2 = "https://en.istanbul.edu.tr",
        IsActive = true,
        YoksisId = 12345
    },
    new University {
        CountryId = germany.Id,
        Name = "TU Berlin",
        NameSecondary = "Technical University of Berlin",
        Telephone = "+49 30 123456",
        Fax = "+49 30 654321",
        WebAddress = "https://www.tu-berlin.de",
        WebAddress2 = "https://en.tu-berlin.de",
        IsActive = true,
        YoksisId = 67890
    }
};

            context.Universities.AddRange(universities);
            context.SaveChanges();
        }
    }
    public static void SeedAdminUser(AbisDbContext context)
    {
        if (!context.Users.Any())
        {
            string email = "admin@abis.com";
            string password = "123456";

            using var sha256 = System.Security.Cryptography.SHA256.Create();
            var passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
            var passwordHash = sha256.ComputeHash(passwordBytes);
            var passwordBase64 = Convert.ToBase64String(passwordHash);

            var admin = new User
            {
                Email = email,
                PasswordHash = passwordBase64,
                UserName = "admin",
                Name = "Admin",
                Surname = "Kullanıcı",
                IdentityNumber = "11111111111",
                Phone = "05001234567",
                IsDeleted = false,
                UserStateId = 1, // Aktif
                CreateDate = DateTime.UtcNow
            };

            context.Users.Add(admin);
            context.SaveChanges();
        }
    }

}

