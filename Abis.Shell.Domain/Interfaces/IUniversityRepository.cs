using Abis.Shell.Domain.Entities;

namespace Abis.Shell.Data.Interfaces;

public interface IUniversityRepository : IRepository<University>
{
    Task<IEnumerable<University>> GetByCountryIdAsync(int countryId);
}