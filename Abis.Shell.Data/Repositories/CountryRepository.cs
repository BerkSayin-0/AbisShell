using Abis.Shell.Data.Interfaces;
using Abis.Shell.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Abis.Shell.Data.Repositories;

public class CountryRepository : Repository<Country>, ICountryRepository
{
    public CountryRepository(AbisDbContext context) : base(context) { }

    public async Task<IEnumerable<Country>> GetActiveCountriesAsync()
    {
        return await _dbSet.Where(c => !c.IsDeleted).ToListAsync();
    }
}
