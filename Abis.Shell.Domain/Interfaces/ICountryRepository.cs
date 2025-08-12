using Abis.Shell.Domain.Entities;

namespace Abis.Shell.Data.Interfaces;

public interface ICountryRepository : IRepository<Country>
{
    Task<IEnumerable<Country>> GetActiveCountriesAsync();
}